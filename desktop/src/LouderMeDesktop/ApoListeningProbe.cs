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
    }

    // True only if our exact suffix was actually removed. An already
    // restored exact baseline is safe to unblock but cannot certify a test.
    internal bool Restore()
    {
        if (!RestorationPending) return false;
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

    public void Dispose() => _cancel.Dispose();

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
                settings.BoostPercent = 100; // live preference is not its restoration authority
                probe.CancelAndRestore(); // same synchronous path as FormClosing
                if (probe.RestorationPending || !probe.Token.IsCancellationRequested ||
                    !File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(original))
                    throw new InvalidOperationException("Close failed exact probe restoration.");
                probe.Restore(); // idempotent after close
            }
            settings.BoostPercent = 275;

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
            Console.WriteLine("PASS: listening consent fingerprint, no stale gain reapply, duplicate include rejection, synchronous close, exact byte-preserving restoration/retry and evidence binding.");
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
