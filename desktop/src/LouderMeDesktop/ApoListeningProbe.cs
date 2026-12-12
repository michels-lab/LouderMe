namespace LouderMeDesktop;

// One explicit, local listening operation. Only the owning UI thread starts
// and restores the lease. Closing cancels the delay and restores synchronously
// before the form is disposed. Failure keeps the lease pending for retry;
// no automatic new Boost or Equalizer APO configuration is written.
internal sealed class ApoListeningProbe : IDisposable
{
    private readonly EqualizerApoEngine _engine;
    private readonly DesktopAudioSettings _snapshot;
    private readonly string _fingerprint;
    private readonly CancellationTokenSource _cancel = new();
    private bool _started;
    private IDisposable? _protection;
    internal bool RestorationPending { get; private set; }
    internal CancellationToken Token => _cancel.Token;

    internal ApoListeningProbe(EqualizerApoEngine engine, DesktopAudioSettings settings, string fingerprint)
    {
        _engine = engine;
        _snapshot = new DesktopAudioSettings
        {
            BoostEnabled = settings.BoostEnabled,
            BoostPercent = settings.BoostPercent,
            EqualizerEnabled = settings.EqualizerEnabled,
            Preset = settings.Preset,
            EqualizerGainsDb = (float[])settings.EqualizerGainsDb.Clone()
        };
        _fingerprint = fingerprint;
    }

    internal void Start()
    {
        if (_started || _cancel.IsCancellationRequested)
            throw new InvalidOperationException("Listening probe already used or cancelled.");
        // Start succeeds only after append/readback. Failed append rolls back
        // inside EqualizerApoEngine; an ambiguous failure never yields proof.
        try { _engine.ApplyDiagnosticAttenuation(_snapshot, _fingerprint); }
        catch (ApoProbeRollbackException)
        {
            _started = true;
            RestorationPending = true;
            throw;
        }
        _started = true;
        RestorationPending = true;
        // The append succeeded, so retain restoration ownership even if
        // another writer wins the append-to-read-pin gap. Start returns only
        // after both files are verified and protected for the timed interval.
        _protection = _engine.AcquireDiagnosticProtection(_snapshot, _fingerprint);
    }

    private void ReleaseProtection()
    {
        var protection = _protection;
        _protection = null;
        protection?.Dispose();
    }

    // True only if our exact suffix was actually removed. An already
    // restored exact baseline is safe to unblock but cannot certify a test.
    internal bool Restore()
    {
        if (!RestorationPending) return false;
        // Release read-only protection before reopening the managed writer.
        // Exact live suffix and baseline hashes are checked again in the
        // owning recovery path: intervening external changes are preserved.
        ReleaseProtection();
        bool removed = _engine.RecoverInterruptedDiagnostic(_snapshot, _fingerprint.Split(':')[1]);
        if (!removed && _engine.CaptureListeningFingerprint(_snapshot) != _fingerprint)
            throw new InvalidOperationException(
                "Temporary attenuation was changed externally; original file was not overwritten.");
        RestorationPending = false;
        return removed;
    }

    internal void CancelAndRestore()
    {
        _cancel.Cancel();
        Restore();
    }

    public void Dispose()
    {
        // A failed recovery keeps the suffix for explicit retry/startup
        // recovery. Dispose must not leak handles or silently overwrite it.
        try { ReleaseProtection(); }
        finally { _cancel.Dispose(); }
    }

    internal static void RunSelfTests()
    {
        var directory = Path.Combine(Path.GetTempPath(), "LouderMe-ListeningProbe-" + Guid.NewGuid().ToString("N"));
        try
        {
            var engine = new EqualizerApoEngine(directory);
            Directory.CreateDirectory(engine.ConfigDirectory);
            var settings = new DesktopAudioSettings { BoostEnabled = true, BoostPercent = 275 };
            // Fixture explicitly starts connected; Apply must not link.
            File.WriteAllText(engine.MainConfigPath, EqualizerApoConfigBuilder.IncludeLine + Environment.NewLine);
            File.WriteAllText(engine.LouderMeConfigPath,
                EqualizerApoConfigBuilder.Build(new DesktopAudioSettings()));
            engine.Apply(settings);
            byte[] original = File.ReadAllBytes(engine.LouderMeConfigPath);
            string context = engine.CaptureListeningFingerprint(settings);

            // A snapshot-only comparison around consent/answer previously
            // allowed another writer to change and restore both files (ABA).
            // Exercise the production read-lease factory, not a mock lock.
            void VerifyBaselineProtection(string? expected)
            {
                using var baseline = engine.AcquireListeningBaselineProtection(settings,
                    out string pinned, expected);
                if (pinned != context)
                    throw new InvalidOperationException("Baseline protection lost the consent fingerprint.");
                foreach (string path in new[] { engine.MainConfigPath, engine.LouderMeConfigPath })
                {
                    using (var reader = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                        if (reader.Length == 0) throw new InvalidOperationException("APO baseline cannot be read.");
                    if (!OperatingSystem.IsWindows()) continue;
                    bool blocked = false;
                    try { using var writer = new FileStream(path, FileMode.Open, FileAccess.Write, FileShare.Read); }
                    catch (IOException) { blocked = true; }
                    if (!blocked) throw new InvalidOperationException("Consent/answer baseline allowed a competing writer.");
                    blocked = false;
                    try { File.Move(path, path + ".foreign"); }
                    catch (IOException) { blocked = true; }
                    if (!blocked)
                    {
                        File.Move(path + ".foreign", path);
                        throw new InvalidOperationException("Consent/answer baseline allowed file replacement.");
                    }
                }
            }
            VerifyBaselineProtection(null); // consent
            VerifyBaselineProtection(context); // restored answer
            // Denial/cancellation releases both handles; mismatch fails closed
            // and also releases both, so normal writes remain possible.
            byte[] mainBefore = File.ReadAllBytes(engine.MainConfigPath);
            File.AppendAllText(engine.MainConfigPath, "# external edit between phases\n");
            bool baselineRejected = false;
            try { using var rejectedProtection = engine.AcquireListeningBaselineProtection(settings, out _, context); }
            catch (InvalidOperationException) { baselineRejected = true; }
            if (!baselineRejected)
                throw new InvalidOperationException("Changed restored baseline accepted old consent.");
            File.WriteAllBytes(engine.MainConfigPath, mainBefore);
            File.WriteAllBytes(engine.LouderMeConfigPath, original);
            VerifyBaselineProtection(context);
            Console.WriteLine("PASS: exact baseline protection rejects consent/answer concurrent writes, replacement and stale fingerprints; handles released.");

            // Exercise the owning write path with a failure AFTER bytes
            // were appended. Original bytes must survive, not just a status.
            try
            {
                engine.ApplyDiagnosticAttenuation(settings, context,
                    () => throw new IOException("Synthetic append interruption"));
                throw new Exception("Failed append reported success.");
            }
            catch (IOException) { }
            if (!File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(original))
                throw new InvalidOperationException("Failed append did not restore original bytes.");

            // Consent must not reapply stale gain or alter a foreign main file.
            File.AppendAllText(engine.MainConfigPath, "# externally changed\n");
            using (var stale = new ApoListeningProbe(engine, settings, context))
            {
                try { stale.Start(); throw new Exception("Stale consent accepted."); }
                catch (InvalidOperationException) { }
                if (stale.RestorationPending || !File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(original))
                    throw new InvalidOperationException("Stale probe modified managed audio.");
            }
            context = engine.CaptureListeningFingerprint(settings);
            using (var probe = new ApoListeningProbe(engine, settings, context))
            {
                probe.Start();
                if (!probe.RestorationPending ||
                    File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(original))
                    throw new InvalidOperationException("Probe never appended attenuation.");
                // The real file sharing contract is exercised in Windows.
                // APO-style concurrent readers remain permitted. Foreign
                // writers/replacements cannot create an invisible ABA while
                // the four-second listening interval is being measured.
                foreach (string path in new[] { engine.MainConfigPath, engine.LouderMeConfigPath })
                {
                    using (var read = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                        if (read.Length == 0) throw new InvalidOperationException("Pinned file cannot be read.");
                    if (OperatingSystem.IsWindows())
                    {
                        bool denied = false;
                        try { using var write = new FileStream(path, FileMode.Open, FileAccess.Write, FileShare.Read); }
                        catch (IOException) { denied = true; }
                        if (!denied) throw new InvalidOperationException("Listening pin allowed a concurrent writer.");
                        denied = false;
                        try { File.Move(path, path + ".foreign"); }
                        catch (IOException) { denied = true; }
                        if (!denied)
                        {
                            File.Move(path + ".foreign", path);
                            throw new InvalidOperationException("Listening pin allowed a concurrent replacement.");
                        }
                    }
                }
                settings.BoostPercent = 100; // live preference is not its restoration authority
                probe.CancelAndRestore(); // same synchronous path as FormClosing
                if (probe.RestorationPending || !probe.Token.IsCancellationRequested ||
                    !File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(original))
                    throw new InvalidOperationException("Close failed exact probe restoration.");
                probe.Restore(); // idempotent after close
            }
            settings.BoostPercent = 275;

            // A post-append race is not allowed to start the protected
            // interval. Simulate an external main change in that exact gap.
            context = engine.CaptureListeningFingerprint(settings);
            engine.ApplyDiagnosticAttenuation(settings, context);
            byte[] exactAppend = File.ReadAllBytes(engine.LouderMeConfigPath);
            byte[] beforeGap = File.ReadAllBytes(engine.MainConfigPath);
            File.AppendAllText(engine.MainConfigPath, "# changed during append-to-pin gap\n");
            bool gapRejected = false;
            try { using var _ = engine.AcquireDiagnosticProtection(settings, context); }
            catch (InvalidOperationException) { gapRejected = true; }
            if (!gapRejected || !File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(exactAppend))
                throw new InvalidOperationException("Changed main config was accepted or overwritten at pin.");
            // A failed pin must close its handles so exact owned restoration
            // can proceed without reverting the unrelated main file.
            if (!engine.RecoverInterruptedDiagnostic(settings, context.Split(':')[1]) ||
                !File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(original))
                throw new InvalidOperationException("Failed pin prevented exact owned rollback.");
            File.WriteAllBytes(engine.MainConfigPath, beforeGap);

            // Wrong gain must not be applied by the listening command.
            settings.BoostPercent = 300;
            try { engine.ApplyDiagnosticAttenuation(settings); throw new Exception("Stale gain reapplied."); }
            catch (InvalidOperationException) { }
            if (!File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(original))
                throw new InvalidOperationException("Listening command silently reapplied gain.");
            settings.BoostPercent = 275;

            // A duplicate direct include must not receive a second attenuation.
            var main = File.ReadAllBytes(engine.MainConfigPath);
            File.AppendAllText(engine.MainConfigPath, "\nInclude: LouderMe.txt\n");
            try { engine.CaptureListeningFingerprint(settings); throw new Exception("Duplicate include accepted."); }
            catch (InvalidOperationException) { }
            File.WriteAllBytes(engine.MainConfigPath, main);
            File.WriteAllBytes(engine.LouderMeConfigPath, new byte[] { 0xC3, 0x28, 0x0A });
            try { engine.CaptureListeningFingerprint(settings); throw new Exception("Invalid UTF-8 accepted."); }
            catch (InvalidDataException) { }
            byte[] noNewline = original.Take(original.Length - 1).ToArray();
            if (noNewline[^1] == (byte)'\r') noNewline = noNewline[..^1];
            File.WriteAllBytes(engine.LouderMeConfigPath, noNewline);
            try { engine.ApplyDiagnosticAttenuation(settings); throw new Exception("Missing line delimiter accepted."); }
            catch (InvalidOperationException) { }
            if (!File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(noNewline))
                throw new InvalidOperationException("Rejected config was modified.");

            // Preserve newline style and BOM bytes exactly, including after
            // interrupted-process recovery. No stale UI values are rewritten.
            byte[] alternate = new System.Text.UTF8Encoding(true).GetPreamble()
                .Concat(System.Text.Encoding.UTF8.GetBytes(
                    EqualizerApoConfigBuilder.Build(settings).Replace("\r\n", "\n"))).ToArray();
            File.WriteAllBytes(engine.LouderMeConfigPath, alternate);
            context = engine.CaptureListeningFingerprint(settings);
            using (var pending = new ApoListeningProbe(engine, settings, context))
            {
                pending.Start();
                byte[] owned = File.ReadAllBytes(engine.LouderMeConfigPath);
                // Simulate the restore boundary AFTER read pins are released.
                // Existing rejection tests must still preserve external bytes
                // in this unavoidable transition from read to write handle.
                pending.ReleaseProtection();
                // An equivalent but not byte-identical suffix must not be
                // treated as the live operation's own appended bytes.
                byte[] changedSuffix = alternate.Concat(System.Text.Encoding.UTF8.GetBytes(
                    System.Text.Encoding.UTF8.GetString(owned[alternate.Length..])
                        .Replace("\r\n", "\n").Replace("\n", Environment.NewLine == "\n" ? "\r\n" : "\n"))).ToArray();
                File.WriteAllBytes(engine.LouderMeConfigPath, changedSuffix);
                bool suffixRejected = false;
                try { pending.Restore(); }
                catch (InvalidOperationException) { suffixRejected = true; }
                if (!suffixRejected || !pending.RestorationPending ||
                    !File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(changedSuffix))
                    throw new InvalidOperationException("Foreign byte-equivalent suffix was removed.");
                // A newline-only external edit is equivalent for APO but
                // does not belong to this exact consented byte snapshot.
                var changedFormatting = System.Text.Encoding.UTF8.GetBytes(
                    System.Text.Encoding.UTF8.GetString(owned).Replace("\r\n", "\n").Replace("\n", "\r\n"));
                File.WriteAllBytes(engine.LouderMeConfigPath, changedFormatting);
                try { pending.Restore(); throw new Exception("Changed formatting accepted as owned bytes."); }
                catch (InvalidOperationException) { }
                if (!pending.RestorationPending || !File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(changedFormatting))
                    throw new InvalidOperationException("Byte-equivalent audio edit was overwritten.");
                File.WriteAllBytes(engine.LouderMeConfigPath, owned);
                File.AppendAllText(engine.LouderMeConfigPath, "# external edit\n");
                byte[] edited = File.ReadAllBytes(engine.LouderMeConfigPath);
                try { pending.CancelAndRestore(); throw new Exception("Edited probe overwritten."); }
                catch (InvalidOperationException) { }
                if (!pending.RestorationPending || !File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(edited))
                    throw new InvalidOperationException("Failed restoration forgot ownership or overwrote external edits.");
                File.WriteAllBytes(engine.LouderMeConfigPath, owned); // synthetic owner repair
                pending.Restore();
                if (pending.RestorationPending || !File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(alternate))
                    throw new InvalidOperationException("Retry failed exact BOM/newline restoration.");
            }
            var receipt = new ApoListeningEvidence("A", 42, context, true);
            if (!receipt.Matches("A", 42, context) ||
                receipt.Matches("A", 43, context) ||
                receipt.Matches("B", 42, context) ||
                receipt.Matches("A", 42, "changed"))
                throw new InvalidOperationException("Listening receipt escaped route/configuration binding.");
            Console.WriteLine("PASS: listening consent fingerprint, protected read interval, append-to-pin race rejection, no stale gain reapply, duplicate include rejection, synchronous close, exact byte-preserving restoration/retry and evidence binding.");
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
    }
}

internal sealed class ApoProbeRollbackException(string message, Exception inner) : IOException(message, inner) { }

internal sealed record ApoListeningEvidence(string OutputId, long RouteRevision,
    string ConfigFingerprint, bool Heard)
{
    internal bool Matches(string? outputId, long revision, string fingerprint) =>
        string.Equals(OutputId, outputId, StringComparison.Ordinal) &&
        RouteRevision == revision &&
        string.Equals(ConfigFingerprint, fingerprint, StringComparison.Ordinal);
}
