using System.Diagnostics;
using System.Security.Principal;
using System.Security.Cryptography;
using System.Text;

namespace LouderMeDesktop;

// Linked files do NOT prove that the Windows sound endpoint has an APO attached.
internal sealed record ApoEngineStatus(
    bool Installed, bool Configured, bool MatchesSettings, string Message)
{
    // True only for a validated, directly linked LouderMe-generated
    // nonneutral profile. Unknown/temporary filters cannot be overwritten.
    internal bool ManagedEffectsActive { get; init; }
}

internal sealed class EqualizerApoEngine
{
    private readonly string _installDirectory;

    public EqualizerApoEngine(string? installDirectory = null)
    {
        _installDirectory = installDirectory ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            "EqualizerAPO");
    }

    public string InstallDirectory => _installDirectory;
    public string ConfigDirectory => Path.Combine(InstallDirectory, "config");
    public string MainConfigPath => Path.Combine(ConfigDirectory, "config.txt");
    public string LouderMeConfigPath => Path.Combine(ConfigDirectory, "LouderMe.txt");

    public ApoEngineStatus GetStatus(DesktopAudioSettings? settings = null)
    {
        if (!Directory.Exists(InstallDirectory))
            return new(false, false, false,
                "NOT ACTIVE: Equalizer APO is not installed. Boost and EQ cannot change playback.");

        try
        {
            if (!File.Exists(MainConfigPath))
                return new(true, false, false, "NOT ACTIVE: use Connect Boost/EQ to link the audio configuration.");
            using var main = new FileStream(MainConfigPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            var mainConfig = Text(ReadConfig(main, MaxProbeMainBytes));
            int includes = EqualizerApoConfigBuilder.CountActiveIncludes(mainConfig);
            if (includes > 1 || EqualizerApoConfigBuilder.HasAmbiguousManagedInclude(mainConfig))
                return new(true, false, false,
                    "NOT ACTIVE: duplicate or ambiguous LouderMe includes may apply gain more than once. Inspect APO configuration before reconnecting.");
            var linked = includes == 1 && File.Exists(LouderMeConfigPath);
            if (!linked)
                return new(true, false, false,
                    "NOT ACTIVE: LouderMe has no active Equalizer APO include. " +
                    "Use Connect Boost/EQ for one-time Windows permission setup.");

            using var managed = new FileStream(LouderMeConfigPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            var actual = Text(ReadBounded(managed, MaxProbeManagedBytes));
            if (!EqualizerApoConfigBuilder.IsGeneratedConfiguration(actual))
                return new(true, true, false, "NOT APPLIED: LouderMe.txt contains unknown, modified or temporary filters. Inspect it before applying.");
            bool active = NormalizeNewlines(actual) != NormalizeNewlines(NeutralConfiguration());
            if (settings is not null)
            {
                var expected = EqualizerApoConfigBuilder.Build(settings);
                if (!NormalizeNewlines(actual).Equals(
                    NormalizeNewlines(expected), StringComparison.Ordinal))
                    return new(true, true, false,
                        "NOT APPLIED: the configuration on disk does not match the displayed Boost/EQ settings.")
                        { ManagedEffectsActive = active };
            }

            return new(true, true, true,
                "Configuration written. Audible processing is NOT verified: " +
                "select the actual output in Equalizer APO Configurator and restart Windows if requested.")
                { ManagedEffectsActive = active };
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            return new(true, false, false,
                "NOT ACTIVE: cannot read Equalizer APO configuration: " + ex.Message);
        }
    }

    private static DesktopAudioSettings NeutralSettings() =>
        new() { BoostEnabled = false, EqualizerEnabled = false };

    private static string NeutralConfiguration() => EqualizerApoConfigBuilder.Build(NeutralSettings());

    // Read-only import guard. Never use the generic status's "not configured"
    // result when a read error could have hidden an active managed include.
    internal bool ManagedRouteIsNeutralForRestore()
    {
        bool neutral = TryOpenNeutralRoute(out var lease);
        using (lease) return neutral;
    }

    // Both explicit preference restoration and independent native playback
    // reuse the exact neutral inspection and retain the existing file
    // handles for their full owning operation. Store does not inspect APO.
    internal IDisposable AcquirePreferenceRestoreLease()
    {
        if (StorePackageContext.IsPackaged) return new ConfigReadLease(null, null);
        if (TryOpenNeutralRoute(out var lease) && lease is not null) return lease;
        throw new IOException("Disable Global Boost and EQ before restoring preferences.");
    }

    // The explicitly started native route owns this read lease. Keep
    // existing APO files pinned with FileShare.Read, so concurrent managed
    // writers (including another LouderMe copy) cannot turn on a second DSP.
    // Missing files have no handle to pin; the session checks again during
    // playback. This is not an attestation of unrelated third-party APOs.
    internal IDisposable AcquireNativeNeutralRouteLease()
    {
        try
        {
            if (TryOpenNeutralRoute(out var lease) && lease is not null)
                return lease;
            throw new LegacyApoRouteConflictException(
                "Turn off Global Boost and EQ before starting the independent native route.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            throw new LegacyApoRouteConflictException(
                "The existing managed APO route cannot be confirmed neutral. No native stream started.", ex);
        }
    }

    internal void RequireNativeNeutralRoute()
    {
        try
        {
            if (!ManagedRouteIsNeutralForRestore())
                throw new LegacyApoRouteConflictException(
                    "The managed Global Boost/EQ route is no longer neutral.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            throw new LegacyApoRouteConflictException(
                "The managed APO route can no longer be read safely.", ex);
        }
    }

    private bool TryOpenNeutralRoute(out IDisposable? lease)
    {
        lease = null;
        FileStream? main = null, managed = null;
        try
        {
            try { main = new FileStream(MainConfigPath, FileMode.Open, FileAccess.Read, FileShare.Read); }
            catch (FileNotFoundException) { lease = new ConfigReadLease(null, null); return true; }
            catch (DirectoryNotFoundException) { lease = new ConfigReadLease(null, null); return true; }

            // Exactly the same bounded inspection as the existing settings
            // restore contract. An unknown/ambiguous config is never neutral.
            string text = main.Length == 0 ? string.Empty : Text(ReadBounded(main, MaxProbeMainBytes));
            int includes = EqualizerApoConfigBuilder.CountActiveIncludes(text);
            if (includes > 1 || EqualizerApoConfigBuilder.HasAmbiguousManagedInclude(text))
                throw new InvalidDataException("Duplicate or ambiguous LouderMe includes; neutral route cannot be verified.");
            if (includes == 1)
            {
                managed = new FileStream(LouderMeConfigPath, FileMode.Open,
                    FileAccess.Read, FileShare.Read);
                string actual = Text(ReadBounded(managed, MaxProbeManagedBytes));
                var neutral = NeutralConfiguration();
                if (NormalizeNewlines(actual) != NormalizeNewlines(neutral)) return false;
            }
            lease = new ConfigReadLease(main, managed);
            main = managed = null; // transfer both exact read handles
            return true;
        }
        finally
        {
            try { managed?.Dispose(); }
            finally { main?.Dispose(); }
        }
    }

    private sealed class ConfigReadLease(FileStream? main, FileStream? managed) : IDisposable
    {
        public void Dispose()
        {
            try { managed?.Dispose(); }
            finally { main?.Dispose(); }
        }
    }

    private static void TestNativeNeutralRouteLease()
    {
        string root = Path.Combine(Path.GetTempPath(), "LouderMe-NativeNeutral-" + Guid.NewGuid().ToString("N"));
        var engine = new EqualizerApoEngine(root);
        try
        {
            using (engine.AcquireNativeNeutralRouteLease()) engine.RequireNativeNeutralRoute();
            Directory.CreateDirectory(engine.ConfigDirectory);
            File.WriteAllText(engine.MainConfigPath, EqualizerApoConfigBuilder.IncludeLine + Environment.NewLine);
            var neutral = new DesktopAudioSettings { BoostEnabled = false, EqualizerEnabled = false };
            var boosted = new DesktopAudioSettings { BoostEnabled = true, BoostPercent = 300 };
            File.WriteAllText(engine.LouderMeConfigPath, EqualizerApoConfigBuilder.Build(neutral));
            byte[] main = File.ReadAllBytes(engine.MainConfigPath);
            byte[] managed = File.ReadAllBytes(engine.LouderMeConfigPath);
            using (engine.AcquireNativeNeutralRouteLease())
            {
                engine.RequireNativeNeutralRoute();
                foreach (string path in new[] { engine.MainConfigPath, engine.LouderMeConfigPath })
                {
                    bool rejected = false;
                    try { using var write = new FileStream(path, FileMode.Open, FileAccess.Write, FileShare.Read); }
                    catch (IOException) { rejected = true; }
                    if (!rejected) throw new InvalidOperationException("Native route did not exclude a concurrent APO writer.");
                }
                bool applyRejected = false;
                try { engine.Apply(boosted); }
                catch (IOException) { applyRejected = true; }
                if (!applyRejected) throw new InvalidOperationException("Legacy Global Boost activated during native lease.");
                if (!File.ReadAllBytes(engine.MainConfigPath).SequenceEqual(main) ||
                    !File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(managed))
                    throw new InvalidOperationException("Native lease modified existing configuration.");
            }
            engine.Apply(boosted); // confirmed native lease released
            static void Reject(Action test)
            {
                try { test(); }
                catch (LegacyApoRouteConflictException) { return; }
                throw new InvalidOperationException("Nonneutral/ambiguous legacy APO accepted.");
            }
            Reject(() => { using var _ = engine.AcquireNativeNeutralRouteLease(); });
            Reject(engine.RequireNativeNeutralRoute);
            engine.Apply(neutral);
            using (engine.AcquireNativeNeutralRouteLease()) engine.RequireNativeNeutralRoute();
            File.AppendAllText(engine.MainConfigPath, EqualizerApoConfigBuilder.IncludeLine + Environment.NewLine);
            Reject(() => { using var _ = engine.AcquireNativeNeutralRouteLease(); });
            Console.WriteLine("PASS: native and managed Global Boost/EQ exclude simultaneous writes; neutral lease releases, unknown and active legacy routes rejected.");
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, recursive: true); }
    }

    private static void TestExplicitNeutralization()
    {
        string root = Path.Combine(Path.GetTempPath(), "LouderMe-NeutralRecovery-" + Guid.NewGuid().ToString("N"));
        var engine = new EqualizerApoEngine(root);
        try
        {
            Directory.CreateDirectory(engine.ConfigDirectory);
            File.WriteAllText(engine.MainConfigPath, "# Foreign filters preserved\n" + EqualizerApoConfigBuilder.IncludeLine + "\n");
            byte[] main = File.ReadAllBytes(engine.MainConfigPath);
            var active = new DesktopAudioSettings { BoostEnabled = true, BoostPercent = 300,
                EqualizerEnabled = true, EqualizerGainsDb = [3, -2, 0, 1, 0, 0, -4] };
            File.WriteAllText(engine.LouderMeConfigPath, EqualizerApoConfigBuilder.Build(active));
            byte[] boosted = File.ReadAllBytes(engine.LouderMeConfigPath);
            var preview = NeutralSettings(); // actual recovery displays OFF
            static void Check(bool ok, string error)
            { if (!ok) throw new InvalidOperationException(error); }
            static void Reject(Action action)
            {
                try { action(); }
                catch (Exception ex) when (ex is IOException or InvalidOperationException or InvalidDataException) { return; }
                throw new Exception("Unsafe neutralization accepted.");
            }
            Check(engine.GetStatus(preview).ManagedEffectsActive &&
                !engine.GetStatus(preview).MatchesSettings && !engine.ManagedRouteIsNeutralForRestore(),
                "Recovered OFF preferences hid active managed gain.");
            string consent = engine.CaptureNeutralizationFingerprint();
            Check(File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(boosted),
                "Neutralization preview changed audio.");
            var newer = new DesktopAudioSettings { BoostEnabled = true, BoostPercent = 150 };
            engine.Apply(newer);
            byte[] newerBytes = File.ReadAllBytes(engine.LouderMeConfigPath);
            Reject(() => engine.NeutralizeManagedEffects(consent));
            Check(File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(newerBytes), "Stale consent overwrote a newer profile.");
            consent = engine.CaptureNeutralizationFingerprint();
            File.AppendAllText(engine.MainConfigPath, "# new external edit\n");
            Reject(() => engine.NeutralizeManagedEffects(consent));
            Check(File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(newerBytes), "Changed main configuration was ignored.");
            File.WriteAllBytes(engine.MainConfigPath, main);
            consent = engine.CaptureNeutralizationFingerprint();
            Reject(() => engine.NeutralizeManagedEffects(consent, () => throw new IOException("Injected failure")));
            Check(File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(newerBytes), "Failed neutralization did not restore exact bytes.");
            engine.NeutralizeManagedEffects(consent);
            Check(!engine.GetStatus(preview).ManagedEffectsActive &&
                engine.GetStatus(preview).MatchesSettings && engine.ManagedRouteIsNeutralForRestore() &&
                File.ReadAllBytes(engine.MainConfigPath).SequenceEqual(main),
                "Explicit neutralization did not unlock safe preference recovery.");
            using (engine.AcquirePreferenceRestoreLease()) { }
            Reject(() => engine.NeutralizeManagedEffects(consent)); // replay
            Reject(() => { _ = engine.CaptureNeutralizationFingerprint(); }); // already neutral
            foreach (var invalid in new[] { "# foreign filter\nPreamp: +20 dB\n", DiagnosticContent(active) })
            {
                File.WriteAllText(engine.LouderMeConfigPath, invalid);
                byte[] original = File.ReadAllBytes(engine.LouderMeConfigPath);
                Check(!engine.GetStatus().ManagedEffectsActive, "Foreign or diagnostic filter exposed neutralize action.");
                Reject(() => { _ = engine.CaptureNeutralizationFingerprint(); });
                Reject(() => engine.NeutralizeManagedEffects(consent));
                Check(File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(original), "Unknown profile was overwritten.");
            }
            File.WriteAllBytes(engine.LouderMeConfigPath, boosted);
            File.AppendAllText(engine.MainConfigPath, EqualizerApoConfigBuilder.IncludeLine + "\n");
            Reject(() => { _ = engine.CaptureNeutralizationFingerprint(); });
            Check(File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(boosted), "Ambiguous include changed audio.");
            File.WriteAllText(engine.MainConfigPath, "# disconnected\n");
            Reject(() => { _ = engine.CaptureNeutralizationFingerprint(); });
            Check(File.ReadAllBytes(engine.LouderMeConfigPath).SequenceEqual(boosted), "Disconnected profile changed audio.");
            Console.WriteLine("PASS: explicit live neutralization from recovered OFF state, exact consent, stale/replay rejection, rollback, foreign/diagnostic/duplicate preservation and repair lease.");
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, recursive: true); }
    }

    private const string DiagnosticMarker =
        "# LouderMe temporary audio-path attenuation; restart recovery guard";
    private const string DiagnosticAttenuation = "Preamp: -18.0 dB";

    private static string DiagnosticContent(DesktopAudioSettings settings) =>
        EqualizerApoConfigBuilder.Build(settings) +
        DiagnosticMarker + Environment.NewLine +
        DiagnosticAttenuation + Environment.NewLine;

    private static string LegacyDiagnosticContent(DesktopAudioSettings settings) =>
        EqualizerApoConfigBuilder.Build(settings) +
        DiagnosticAttenuation + Environment.NewLine;

    private static string NormalizeNewlines(string value) =>
        value.Replace("\r\n", "\n", StringComparison.Ordinal)
            .TrimEnd('\r', '\n');

    private const int MaxProbeMainBytes = 1024 * 1024;
    private const int MaxProbeManagedBytes = 64 * 1024;
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);

    private static byte[] ReadBounded(FileStream stream, int limit)
    {
        if (stream.Length <= 0 || stream.Length > limit)
            throw new InvalidDataException("APO listening configuration is empty or exceeds its inspection limit.");
        stream.Position = 0;
        var data = new byte[checked((int)stream.Length)];
        stream.ReadExactly(data);
        if (stream.Length != data.Length)
            throw new IOException("APO configuration changed during inspection.");
        return data;
    }

    private static string Text(byte[] bytes)
    {
        try
        {
            string text = StrictUtf8.GetString(bytes);
            return text.StartsWith('\uFEFF') ? text[1..] : text;
        }
        catch (DecoderFallbackException ex)
        {
            throw new InvalidDataException("APO listening configuration is not valid UTF-8.", ex);
        }
    }

    private static string Fingerprint(byte[] main, byte[] managed) =>
        Convert.ToHexString(SHA256.HashData(main)) + ":" +
        Convert.ToHexString(SHA256.HashData(managed));

    private static void RequireProbeBaseline(byte[] main, byte[] managed,
        DesktopAudioSettings settings)
    {
        // Multiple direct includes could attenuate more than once. No repair
        // or third-party filter modification is permitted by a listening test.
        string mainText = Text(main);
        int includes = EqualizerApoConfigBuilder.CountActiveIncludes(mainText);
        if (includes != 1 || EqualizerApoConfigBuilder.HasAmbiguousManagedInclude(mainText) ||
            managed[^1] != (byte)'\n' ||
            NormalizeNewlines(Text(managed)) != NormalizeNewlines(EqualizerApoConfigBuilder.Build(settings)))
            throw new InvalidOperationException(
                "Listening test requires one active direct include and exact generated Boost/EQ configuration ending in a newline. No configuration was changed.");
    }

    // Local-only hash of the exact files, never raw configuration or device ID
    // in telemetry. Snapshot comparisons cannot certify nested foreign includes
    // or transient third-party changes between reads.
    internal string CaptureListeningFingerprint(DesktopAudioSettings settings)
    {
        using var protection = AcquireListeningBaselineProtection(settings, out string fingerprint);
        return fingerprint;
    }

    // Own the exact unchanged files throughout consent or the answer, not
    // merely two equal snapshots around a modal message pump. The caller
    // releases these read handles before the exclusive attenuation writer.
    // ApplyDiagnosticAttenuation and AcquireDiagnosticProtection independently
    // recheck the fingerprint at the unavoidable read/write transitions.
    internal IDisposable AcquireListeningBaselineProtection(DesktopAudioSettings settings,
        out string fingerprint, string? expectedFingerprint = null)
    {
        fingerprint = string.Empty;
        FileStream? main = null, managed = null;
        try
        {
            main = new FileStream(MainConfigPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            managed = new FileStream(LouderMeConfigPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            byte[] mainBytes = ReadBounded(main, MaxProbeMainBytes);
            byte[] managedBytes = ReadBounded(managed, MaxProbeManagedBytes);
            RequireProbeBaseline(mainBytes, managedBytes, settings);
            string observed = Fingerprint(mainBytes, managedBytes);
            if (expectedFingerprint is not null &&
                !string.Equals(observed, expectedFingerprint, StringComparison.Ordinal))
                throw new InvalidOperationException("APO configuration changed outside the protected listening interval.");
            fingerprint = observed;
            var protection = new ConfigReadLease(main, managed);
            main = managed = null;
            return protection;
        }
        finally
        {
            try { managed?.Dispose(); }
            finally { main?.Dispose(); }
        }
    }

    private static byte[] DiagnosticSuffix() =>
        StrictUtf8.GetBytes(DiagnosticMarker + Environment.NewLine +
            DiagnosticAttenuation + Environment.NewLine);

    // Acquire read-only handles AFTER the append writer closes. This permits
    // Equalizer APO to read/reload the attenuation, but prevents another
    // writer, replacement or deletion of these exact files throughout the
    // measured interval. No COM, recording, ACL or third-party filter write.
    // The gap between append and pin is NOT part of accepted listening time.
    internal IDisposable AcquireDiagnosticProtection(DesktopAudioSettings settings,
        string expectedFingerprint)
    {
        FileStream? main = null, managed = null;
        try
        {
            main = new FileStream(MainConfigPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            managed = new FileStream(LouderMeConfigPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            byte[] mainBytes = ReadBounded(main, MaxProbeMainBytes);
            byte[] actual = ReadBounded(managed, MaxProbeManagedBytes);
            byte[] suffix = DiagnosticSuffix();
            if (actual.Length <= suffix.Length || !actual.AsSpan().EndsWith(suffix))
                throw new InvalidOperationException("Exact temporary attenuation is no longer present; no listening evidence accepted.");
            byte[] original = actual[..^suffix.Length];
            RequireProbeBaseline(mainBytes, original, settings);
            if (!string.Equals(expectedFingerprint, Fingerprint(mainBytes, original), StringComparison.Ordinal))
                throw new InvalidOperationException("APO configuration changed before the listening interval; no evidence accepted.");
            var protection = new ConfigReadLease(main, managed);
            main = managed = null;
            return protection;
        }
        finally
        {
            try { managed?.Dispose(); }
            finally { main?.Dispose(); }
        }
    }

    // Recover ONLY the exact recognized generated prefix plus tagged/legacy
    // temporary suffix. Truncate just that suffix under a writer-exclusive
    // handle; preserve the original bytes, newline style and inherited ACL.
    // Never regenerate a gain file from changed preferences during recovery.
    public bool RecoverInterruptedDiagnostic(DesktopAudioSettings settings, string? expectedManagedHash = null)
    {
        byte[] before;
        try
        {
            using var read = new FileStream(LouderMeConfigPath, FileMode.Open,
                FileAccess.Read, FileShare.Read);
            if (read.Length == 0) return false;
            before = ReadBounded(read, MaxProbeManagedBytes);
        }
        catch (FileNotFoundException) { return false; }
        catch (DirectoryNotFoundException) { return false; }

        string current = Text(before);
        string normalized = NormalizeNewlines(current);
        bool tagged = normalized == NormalizeNewlines(DiagnosticContent(settings));
        bool legacy = normalized == NormalizeNewlines(LegacyDiagnosticContent(settings));
        if (!tagged && !legacy)
        {
            if (current.Contains(DiagnosticMarker, StringComparison.Ordinal))
                throw new InvalidOperationException(
                    "The temporary LouderMe audio test file changed outside the app. " +
                    "Automatic recovery stopped to preserve the modified APO configuration. " +
                    "Inspect LouderMe.txt manually; no sound path can be certified.");
            return false;
        }

        byte[] suffixStart = StrictUtf8.GetBytes(tagged ? DiagnosticMarker : DiagnosticAttenuation);
        int prefixLength = before.AsSpan().LastIndexOf(suffixStart);
        if (prefixLength <= 0 || before[prefixLength - 1] != (byte)'\n' ||
            NormalizeNewlines(Text(before[..prefixLength])) !=
                NormalizeNewlines(EqualizerApoConfigBuilder.Build(settings)))
            throw new InvalidDataException("Temporary audio-path suffix could not be isolated without changing original bytes.");

        if (expectedManagedHash is not null &&
            (!tagged || !before.AsSpan(prefixLength).SequenceEqual(DiagnosticSuffix()) ||
             !string.Equals(expectedManagedHash,
                Convert.ToHexString(SHA256.HashData(before.AsSpan(0, prefixLength))), StringComparison.Ordinal)))
            throw new InvalidOperationException("Managed audio configuration bytes changed during the listening test; external content preserved.");

        using var write = new FileStream(LouderMeConfigPath, FileMode.Open,
            FileAccess.ReadWrite, FileShare.Read);
        if (!ReadBounded(write, MaxProbeManagedBytes).AsSpan().SequenceEqual(before))
            throw new IOException("APO configuration changed before restoration; external content preserved.");
        write.SetLength(prefixLength);
        write.Flush(flushToDisk: true);
        if (!ReadBounded(write, MaxProbeManagedBytes).AsSpan().SequenceEqual(before.AsSpan(0, prefixLength)))
            throw new IOException("Audio-path restoration could not be verified.");
        return true;
    }

    // Read/modify/verify on the existing inode, retaining its ACL. The
    // caller holds a writer-exclusive handle. A catchable failure restores
    // exact prior bytes; sudden machine/process termination is not atomic.
    private static byte[] ReadConfig(FileStream stream, int limit) =>
        stream.Length == 0 ? Array.Empty<byte>() : ReadBounded(stream, limit);

    private static void ReplaceConfig(FileStream stream, byte[] original, byte[] desired,
        int limit, Action? afterWriteForTest = null)
    {
        if (desired.Length > limit) throw new InvalidDataException("APO configuration exceeds limit.");
        if (!ReadConfig(stream, limit).AsSpan().SequenceEqual(original))
            throw new IOException("APO configuration changed before write.");
        try
        {
            stream.Position = 0;
            stream.Write(desired);
            stream.SetLength(desired.Length);
            afterWriteForTest?.Invoke();
            stream.Flush(flushToDisk: true);
            if (!ReadConfig(stream, limit).AsSpan().SequenceEqual(desired))
                throw new IOException("APO configuration write could not be verified.");
        }
        catch (Exception error)
        {
            try
            {
                stream.Position = 0;
                stream.Write(original);
                stream.SetLength(original.Length);
                stream.Flush(flushToDisk: true);
                if (!ReadConfig(stream, limit).AsSpan().SequenceEqual(original))
                    throw new IOException("APO original bytes could not be verified.");
            }
            catch (Exception rollback)
            {
                throw new IOException("APO write and rollback failed. Inspect the existing configuration before applying again.",
                    new AggregateException(error, rollback));
            }
            throw;
        }
    }

    // Normal UI edits do not reconnect an intentionally removed include,
    // create a missing managed file, change permissions or touch config.txt.
    public void Apply(DesktopAudioSettings settings) => ApplyConnected(settings);

    // Recovery can display disabled selections while an older live file
    // still contains +9.54 dB. Capture the actual file, not the settings
    // preview, then authorize ONLY a neutral configuration for that snapshot.
    internal string CaptureNeutralizationFingerprint()
    {
        using var main = new FileStream(MainConfigPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        byte[] mainBytes = ReadConfig(main, MaxProbeMainBytes);
        RequireSingleManagedInclude(mainBytes);
        using var managed = new FileStream(LouderMeConfigPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        byte[] bytes = ReadBounded(managed, MaxProbeManagedBytes);
        string previous = RequireGeneratedManagedProfile(bytes);
        if (NormalizeNewlines(previous) == NormalizeNewlines(NeutralConfiguration()))
            throw new InvalidOperationException("Managed Boost/EQ is already neutral.");
        return Fingerprint(mainBytes, bytes);
    }

    internal void NeutralizeManagedEffects(string expectedFingerprint, Action? afterWriteForTest = null)
    {
        if (string.IsNullOrWhiteSpace(expectedFingerprint))
            throw new ArgumentException("A reviewed configuration is required.", nameof(expectedFingerprint));
        ApplyConnected(NeutralSettings(), afterWriteForTest, expectedFingerprint);
    }

    private static void RequireSingleManagedInclude(byte[] main)
    {
        string mainText = Text(main);
        if (EqualizerApoConfigBuilder.CountActiveIncludes(mainText) != 1 ||
            EqualizerApoConfigBuilder.HasAmbiguousManagedInclude(mainText))
            throw new InvalidOperationException("Exactly one unambiguous active LouderMe include is required. Inspect the configuration or use Connect Boost/EQ.");
    }

    private static string RequireGeneratedManagedProfile(byte[] original)
    {
        string previous = Text(original);
        if (previous.Contains(DiagnosticMarker, StringComparison.Ordinal))
            throw new InvalidOperationException("A temporary LouderMe audio-path test is still present. Recover it first.");
        if (!EqualizerApoConfigBuilder.IsGeneratedConfiguration(previous))
            throw new InvalidOperationException("LouderMe.txt contains unrecognized filters; no audio configuration was overwritten.");
        return previous;
    }

    private void ApplyConnected(DesktopAudioSettings settings, Action? afterWriteForTest = null,
        string? expectedFingerprint = null)
    {
        if (!Directory.Exists(InstallDirectory))
            throw new InvalidOperationException("Equalizer APO is not installed.");
        using var main = new FileStream(MainConfigPath, FileMode.Open,
            FileAccess.Read, FileShare.Read);
        byte[] mainBytes = ReadConfig(main, MaxProbeMainBytes);
        RequireSingleManagedInclude(mainBytes);
        using var managed = new FileStream(LouderMeConfigPath, FileMode.Open,
            FileAccess.ReadWrite, FileShare.Read);
        var original = ReadBounded(managed, MaxProbeManagedBytes);
        if (expectedFingerprint is not null &&
            !string.Equals(expectedFingerprint, Fingerprint(mainBytes, original), StringComparison.Ordinal))
            throw new InvalidOperationException("Managed audio configuration changed after consent. No effect was changed.");
        string previous = RequireGeneratedManagedProfile(original);
        string generated = EqualizerApoConfigBuilder.Build(settings);
        if (NormalizeNewlines(previous) == NormalizeNewlines(generated)) return;
        ReplaceConfig(managed, original, StrictUtf8.GetBytes(generated),
            MaxProbeManagedBytes, afterWriteForTest);
    }

    // Only explicit elevated setup may link config.txt. The grant callback
    // is injected solely by the isolated contract tests; no ACL operations
    // occur in those tests. Preserve the original byte prefix and BOM.
    private void ConnectConfig(Action grantManagedWrite, Action? afterMainWriteForTest = null)
    {
        Directory.CreateDirectory(ConfigDirectory);
        using var main = new FileStream(MainConfigPath, FileMode.OpenOrCreate,
            FileAccess.ReadWrite, FileShare.Read);
        byte[] original = ReadConfig(main, MaxProbeMainBytes);
        string existing = Text(original);
        int includes = EqualizerApoConfigBuilder.CountActiveIncludes(existing);
        if (includes > 1 || EqualizerApoConfigBuilder.HasAmbiguousManagedInclude(existing))
            throw new InvalidOperationException("Duplicate or ambiguous LouderMe includes must be resolved manually before connection.");
        var neutral = StrictUtf8.GetBytes(EqualizerApoConfigBuilder.Build(
            new DesktopAudioSettings { BoostEnabled = false, EqualizerEnabled = false }));
        if (!File.Exists(LouderMeConfigPath))
        {
            using var created = new FileStream(LouderMeConfigPath, FileMode.CreateNew,
                FileAccess.ReadWrite, FileShare.Read);
            created.Write(neutral);
            created.Flush(flushToDisk: true);
            if (!ReadBounded(created, MaxProbeManagedBytes).AsSpan().SequenceEqual(neutral))
                throw new IOException("Neutral APO configuration creation failed.");
        }
        byte[] baseline;
        bool neutralize = false;
        using (var read = new FileStream(LouderMeConfigPath, FileMode.Open,
                   FileAccess.Read, FileShare.Read))
        {
            baseline = ReadBounded(read, MaxProbeManagedBytes);
            string managed = Text(baseline);
            if (managed.Contains(DiagnosticMarker, StringComparison.Ordinal))
                throw new InvalidOperationException("Recover the pending LouderMe audio test before connecting.");
            neutralize = includes == 0 && NormalizeNewlines(managed) != NormalizeNewlines(Text(neutral));
            if (!EqualizerApoConfigBuilder.IsGeneratedConfiguration(managed))
                throw new InvalidOperationException("LouderMe.txt contains unrecognized filters. Inspect it manually; no existing audio file was overwritten.");
        }
        // Do not link a stale amplified file or link before permissions succeed.
        grantManagedWrite();
        using var verified = new FileStream(LouderMeConfigPath, FileMode.Open,
            neutralize ? FileAccess.ReadWrite : FileAccess.Read, FileShare.Read);
        if (!ReadBounded(verified, MaxProbeManagedBytes).AsSpan().SequenceEqual(baseline))
            throw new IOException("Managed APO configuration changed during connection.");
        if (includes == 1) return;
        if (neutralize)
        {
            // Archive only an exact generated profile after connection consent.
            string archive = LouderMeConfigPath + ".disconnected-" +
                Convert.ToHexString(SHA256.HashData(baseline)).ToLowerInvariant() + ".bak";
            if (!File.Exists(archive))
            {
                using var saved = new FileStream(archive, FileMode.CreateNew,
                    FileAccess.ReadWrite, FileShare.Read);
                saved.Write(baseline);
                saved.Flush(flushToDisk: true);
            }
            using var savedRead = new FileStream(archive, FileMode.Open, FileAccess.Read, FileShare.Read);
            if (!ReadBounded(savedRead, MaxProbeManagedBytes).AsSpan().SequenceEqual(baseline))
                throw new IOException("Previous disconnected profile backup did not verify.");
            ReplaceConfig(verified, baseline, neutral, MaxProbeManagedBytes);
            // If linking later fails, stay neutral/disconnected with the exact
            // old content archived; never reactivate it automatically.
        }

        string updated = EqualizerApoConfigBuilder.EnsureInclude(existing);
        if (!updated.StartsWith(existing, StringComparison.Ordinal))
            throw new InvalidOperationException("APO include operation would change original text.");
        byte[] suffix = StrictUtf8.GetBytes(updated[existing.Length..]);
        byte[] desired = new byte[checked(original.Length + suffix.Length)];
        original.CopyTo(desired, 0);
        suffix.CopyTo(desired, original.Length);
        if (desired.Length > MaxProbeMainBytes)
            throw new InvalidDataException("APO include would exceed the inspection limit.");
        string backup = MainConfigPath + ".louderme.bak";
        if (!File.Exists(backup))
        {
            using var saved = new FileStream(backup, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.Read);
            saved.Write(original);
            saved.Flush(flushToDisk: true);
            if (!ReadConfig(saved, MaxProbeMainBytes).AsSpan().SequenceEqual(original))
                throw new IOException("Original APO configuration backup could not be verified.");
        }
        ReplaceConfig(main, original, desired, MaxProbeMainBytes, afterMainWriteForTest);
        if (EqualizerApoConfigBuilder.CountActiveIncludes(Text(ReadConfig(main, MaxProbeMainBytes))) != 1)
            throw new IOException("APO connection did not verify.");
    }

    // Probe never calls Apply: a stale baseline could otherwise re-enable
    // a high gain or link an unconfigured APO before attenuating it.
    // Writer-exclusive open denies concurrent writers; keep the original
    // inode/ACL and roll back a failed append while the same handle is held.
    public void ApplyDiagnosticAttenuation(DesktopAudioSettings settings,
        string? expectedFingerprint = null, Action? afterAppendForTest = null)
    {
        using var main = new FileStream(MainConfigPath, FileMode.Open,
            FileAccess.Read, FileShare.Read);
        using var managed = new FileStream(LouderMeConfigPath, FileMode.Open,
            FileAccess.ReadWrite, FileShare.Read);
        var mainBytes = ReadBounded(main, MaxProbeMainBytes);
        var original = ReadBounded(managed, MaxProbeManagedBytes);
        RequireProbeBaseline(mainBytes, original, settings);
        if (expectedFingerprint is not null &&
            !string.Equals(expectedFingerprint, Fingerprint(mainBytes, original), StringComparison.Ordinal))
            throw new InvalidOperationException("APO configuration changed after listening-test consent. No audio setting was changed.");

        var suffix = DiagnosticSuffix();
        if (original.Length + suffix.Length > MaxProbeManagedBytes)
            throw new InvalidDataException("Temporary attenuation exceeds its bounded configuration size.");
        try
        {
            managed.Position = original.Length;
            managed.Write(suffix);
            afterAppendForTest?.Invoke();
            managed.Flush(flushToDisk: true);
            var actual = ReadBounded(managed, MaxProbeManagedBytes);
            if (actual.Length != original.Length + suffix.Length ||
                !actual.AsSpan(0, original.Length).SequenceEqual(original) ||
                !actual.AsSpan(original.Length).SequenceEqual(suffix))
                throw new IOException("Temporary attenuation append did not verify.");
        }
        catch (Exception error)
        {
            try
            {
                managed.SetLength(original.Length);
                managed.Flush(flushToDisk: true);
                if (!ReadBounded(managed, MaxProbeManagedBytes).AsSpan().SequenceEqual(original))
                    throw new IOException("Original APO file could not be verified after failed append.");
            }
            catch (Exception rollback)
            {
                throw new ApoProbeRollbackException("Temporary attenuation failed and rollback is unconfirmed; inspect LouderMe.txt.",
                    new AggregateException(error, rollback));
            }
            throw;
        }
    }

    // Run only after a user explicitly confirms a Windows UAC prompt.
    // The command accepts a user SID, NOT arbitrary file paths/commands.
    public void SetupForUser(string userSid)
    {
        if (!userSid.StartsWith("S-1-5-21-", StringComparison.Ordinal) &&
            !userSid.StartsWith("S-1-12-1-", StringComparison.Ordinal))
            throw new ArgumentException("Only individual Windows account SIDs are allowed.");
        _ = new SecurityIdentifier(userSid); // Validate the entire SID syntax.

        if (!Directory.Exists(InstallDirectory))
            throw new InvalidOperationException("Equalizer APO must be installed first.");

        ConnectConfig(() => GrantManagedWrite(userSid));
    }

    private void GrantManagedWrite(string userSid)
    {
        // Grant this account Write to our managed file ONLY, never the main
        // config, Equalizer APO executables, or the entire install directory.
        var start = new ProcessStartInfo
        {
            FileName = Path.Combine(Environment.SystemDirectory, "icacls.exe"),
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        start.ArgumentList.Add(LouderMeConfigPath);
        start.ArgumentList.Add("/grant");
        start.ArgumentList.Add("*" + userSid + ":(W)");
        using var process = Process.Start(start)
            ?? throw new InvalidOperationException("Could not launch Windows ACL setup.");
        process.WaitForExit();
        if (process.ExitCode != 0)
            throw new InvalidOperationException(
                "Windows could not grant limited write access to LouderMe.txt.");

    }

    internal static void RunContractSelfTests()
    {
        TestNativeNeutralRouteLease();
        TestExplicitNeutralization();
        var temp = Path.Combine(Path.GetTempPath(), "LouderMe-ApoContract-" +
            Guid.NewGuid().ToString("N"));
        try
        {
            var engine = new EqualizerApoEngine(temp);
            var settings = new DesktopAudioSettings
            {
                BoostEnabled = true, BoostPercent = 200,
            };
            if (engine.GetStatus(settings).Installed)
                throw new InvalidOperationException("Missing APO was reported installed.");
            Directory.CreateDirectory(engine.ConfigDirectory);
            File.WriteAllBytes(engine.MainConfigPath,
                new UTF8Encoding(true).GetPreamble().Concat(
                    StrictUtf8.GetBytes("# Existing third-party filters\n# Include: LouderMe.txt\n")).ToArray());
            var initial = engine.GetStatus(settings);
            if (!initial.Installed || initial.Configured ||
                EqualizerApoConfigBuilder.HasActiveInclude(
                    File.ReadAllText(engine.MainConfigPath)))
                throw new InvalidOperationException("A commented include was treated as live.");

            byte[] disconnected = File.ReadAllBytes(engine.MainConfigPath);
            try
            {
                engine.Apply(settings);
                throw new Exception("Normal apply silently reconnected APO.");
            }
            catch (InvalidOperationException) { }
            if (File.Exists(engine.LouderMeConfigPath) ||
                !File.ReadAllBytes(engine.MainConfigPath).AsSpan().SequenceEqual(disconnected))
                throw new InvalidOperationException("Disconnected apply changed APO files.");

            try
            {
                engine.ConnectConfig(() => throw new IOException("Injected ACL failure"));
                throw new Exception("Failed permission setup reported success.");
            }
            catch (IOException) { }
            if (!File.ReadAllBytes(engine.MainConfigPath).AsSpan().SequenceEqual(disconnected) ||
                EqualizerApoConfigBuilder.CountActiveIncludes(File.ReadAllText(engine.MainConfigPath)) != 0)
                throw new InvalidOperationException("Permission failure linked APO.");
            try
            {
                engine.ConnectConfig(() => { }, () => throw new IOException("Injected main write failure"));
                throw new Exception("Failed main write reported success.");
            }
            catch (IOException) { }
            if (!File.ReadAllBytes(engine.MainConfigPath).AsSpan().SequenceEqual(disconnected) ||
                !File.ReadAllBytes(engine.MainConfigPath + ".louderme.bak").AsSpan().SequenceEqual(disconnected))
                throw new InvalidOperationException("Main config rollback did not preserve original bytes.");
            engine.ConnectConfig(() => { });
            byte[] linked = File.ReadAllBytes(engine.MainConfigPath);
            if (!linked.AsSpan(0, disconnected.Length).SequenceEqual(disconnected))
                throw new InvalidOperationException("Connection changed original configuration bytes.");
            engine.ConnectConfig(() => { });
            if (!File.ReadAllBytes(engine.MainConfigPath).AsSpan().SequenceEqual(linked))
                throw new InvalidOperationException("Reconnect was not idempotent.");
            engine.Apply(settings);
            byte[] previous = File.ReadAllBytes(engine.LouderMeConfigPath);
            var changedGain = new DesktopAudioSettings { BoostEnabled = true, BoostPercent = 300 };
            try
            {
                engine.ApplyConnected(changedGain, () => throw new IOException("Injected managed write failure"));
                throw new Exception("Failed managed write reported success.");
            }
            catch (IOException) { }
            if (!File.ReadAllBytes(engine.LouderMeConfigPath).AsSpan().SequenceEqual(previous) ||
                !File.ReadAllBytes(engine.MainConfigPath).AsSpan().SequenceEqual(linked))
                throw new InvalidOperationException("Managed rollback changed original configuration.");
            // Prove that selecting 300% writes a real post-mix +9.54 dB
            // Equalizer APO configuration and is reported as matching.
            settings.BoostPercent = 300;
            engine.Apply(settings);
            var boostedConfig = File.ReadAllText(engine.LouderMeConfigPath);
            if (!boostedConfig.Contains("Preamp: +9.54 dB", StringComparison.Ordinal) ||
                !engine.GetStatus(settings).MatchesSettings)
                throw new InvalidOperationException("300% Boost did not reach the active APO config.");
            settings.BoostPercent = 200;
            engine.Apply(settings);
            var ready = engine.GetStatus(settings);
            if (!ready.Configured || !ready.MatchesSettings)
                throw new InvalidOperationException("Applied settings are not detected.");
            if (engine.ManagedRouteIsNeutralForRestore())
                throw new InvalidOperationException("Active boosted APO allowed preferences import.");
            var neutral = new DesktopAudioSettings { BoostEnabled = false, EqualizerEnabled = false };
            engine.Apply(neutral);
            if (!engine.ManagedRouteIsNeutralForRestore())
                throw new InvalidOperationException("Neutral managed route blocked preferences import.");
            var neutralBytes = File.ReadAllText(engine.LouderMeConfigPath);
            // A malformed or oversized config must not be interpreted as
            // "unconfigured" and must never be silently truncated.
            string mainBeforeRestore = File.ReadAllText(engine.MainConfigPath);
            foreach (var invalid in new[] { new byte[MaxProbeMainBytes + 1], new byte[] { 0xFF, 0xFE, 0x00 } })
            {
                File.WriteAllBytes(engine.MainConfigPath, invalid);
                try
                {
                    engine.ManagedRouteIsNeutralForRestore();
                    throw new Exception("Unsafe main config allowed import.");
                }
                catch (InvalidDataException) { }
                if (!File.ReadAllBytes(engine.MainConfigPath).AsSpan().SequenceEqual(invalid))
                    throw new InvalidOperationException("Restore guard modified main config.");
            }
            File.WriteAllText(engine.MainConfigPath, mainBeforeRestore);
            File.WriteAllBytes(engine.LouderMeConfigPath, new byte[MaxProbeManagedBytes + 1]);
            try
            {
                engine.ManagedRouteIsNeutralForRestore();
                throw new Exception("Oversized managed config allowed import.");
            }
            catch (InvalidDataException) { }
            File.WriteAllText(engine.LouderMeConfigPath, neutralBytes);
            File.AppendAllText(engine.LouderMeConfigPath, "# external change\n");
            if (engine.ManagedRouteIsNeutralForRestore())
                throw new InvalidOperationException("Changed APO route was treated as known neutral.");
            File.WriteAllText(engine.LouderMeConfigPath, neutralBytes);
            File.Delete(engine.LouderMeConfigPath);
            bool missingRejected = false;
            try { engine.ManagedRouteIsNeutralForRestore(); }
            catch (IOException) { missingRejected = true; }
            if (!missingRejected)
                throw new InvalidOperationException("Missing active include target allowed import.");
            // Missing target cannot be silently recreated by normal sliders.
            try
            {
                engine.Apply(settings);
                throw new Exception("Normal apply recreated a missing target.");
            }
            catch (IOException) { }
            if (File.Exists(engine.LouderMeConfigPath))
                throw new InvalidOperationException("Missing target was recreated without consent.");
            engine.ConnectConfig(() => { });
            engine.Apply(settings);
            var applied = File.ReadAllText(engine.MainConfigPath);
            if (!applied.Contains("# Existing third-party filters") ||
                !EqualizerApoConfigBuilder.HasActiveInclude(applied))
                throw new InvalidOperationException("User APO config not preserved.");
            if (!File.Exists(engine.MainConfigPath + ".louderme.bak"))
                throw new InvalidOperationException("Original APO config was not backed up.");

            // Reproduce the previous failure: process dies before finally,
            // leaving a -18 dB Preamp in Equalizer APO. Next startup must
            // restore ONLY an unmodified, exact LouderMe diagnostic suffix.
            engine.ApplyDiagnosticAttenuation(settings);
            var exactProbe = File.ReadAllText(engine.LouderMeConfigPath);
            if (!exactProbe.Contains(DiagnosticMarker, StringComparison.Ordinal) ||
                !exactProbe.Contains(DiagnosticAttenuation, StringComparison.Ordinal) ||
                engine.GetStatus(settings).MatchesSettings)
                throw new InvalidOperationException("Diagnostic attenuation was not applied.");
            if (!engine.RecoverInterruptedDiagnostic(settings) ||
                engine.GetStatus(settings).MatchesSettings is false)
                throw new InvalidOperationException("Interrupted attenuation was not recovered on startup.");
            if (engine.RecoverInterruptedDiagnostic(settings))
                throw new InvalidOperationException("A completed probe was recovered twice.");

            // A late UI change must never retarget recovery to different
            // settings. The app holds an immutable snapshot and disables its
            // Boost/EQ controls while the four-second effect is active.
            var captureSettings = new DesktopAudioSettings
            {
                BoostEnabled = settings.BoostEnabled,
                BoostPercent = settings.BoostPercent,
                EqualizerEnabled = settings.EqualizerEnabled,
                Preset = settings.Preset,
                EqualizerGainsDb = (float[])settings.EqualizerGainsDb.Clone(),
            };
            engine.ApplyDiagnosticAttenuation(captureSettings);
            settings.BoostPercent = 175;
            var oldProbe = File.ReadAllText(engine.LouderMeConfigPath);
            var changedSettingsRejected = false;
            try { engine.RecoverInterruptedDiagnostic(settings); }
            catch (InvalidOperationException) { changedSettingsRejected = true; }
            if (!changedSettingsRejected ||
                File.ReadAllText(engine.LouderMeConfigPath) != oldProbe)
                throw new InvalidOperationException(
                    "Changed live UI settings incorrectly overwrote the running test.");
            if (!engine.RecoverInterruptedDiagnostic(captureSettings))
                throw new InvalidOperationException(
                    "Captured settings did not restore their own pending audio test.");
            settings.BoostPercent = 200;
            engine.Apply(settings);

            // If another program/user edits the file during the test, never
            // silently clobber the edit at exit or on the next start.
            engine.ApplyDiagnosticAttenuation(settings);
            File.AppendAllText(engine.LouderMeConfigPath, "# legitimate external edit" + Environment.NewLine);
            var changed = File.ReadAllText(engine.LouderMeConfigPath);
            var blocked = false;
            try { engine.RecoverInterruptedDiagnostic(settings); }
            catch (InvalidOperationException) { blocked = true; }
            if (!blocked || File.ReadAllText(engine.LouderMeConfigPath) != changed)
                throw new InvalidOperationException("Modified diagnostic file was silently overwritten.");
            blocked = false;
            try { engine.Apply(settings); }
            catch (InvalidOperationException) { blocked = true; }
            if (!blocked || File.ReadAllText(engine.LouderMeConfigPath) != changed)
                throw new InvalidOperationException("Normal apply overwrote modified probe content.");

            // Explicit test-only repair to resume ordinary product contract.
            File.WriteAllText(engine.LouderMeConfigPath, exactProbe);
            if (!engine.RecoverInterruptedDiagnostic(settings))
                throw new InvalidOperationException("Exact marked diagnostic could not be repaired.");

            // v0.1.13 used an unmarked -18 dB suffix; only byte-equivalent
            // legacy generated content is eligible for safe recovery.
            File.WriteAllText(engine.LouderMeConfigPath, LegacyDiagnosticContent(settings));
            if (!engine.RecoverInterruptedDiagnostic(settings) ||
                !engine.GetStatus(settings).MatchesSettings)
                throw new InvalidOperationException("Original v0.1.13 diagnostic was not recovered.");
            File.WriteAllText(engine.LouderMeConfigPath,
                LegacyDiagnosticContent(settings) + "# external legacy edit" + Environment.NewLine);
            var legacyEdited = File.ReadAllText(engine.LouderMeConfigPath);
            if (engine.RecoverInterruptedDiagnostic(settings) ||
                File.ReadAllText(engine.LouderMeConfigPath) != legacyEdited)
                throw new InvalidOperationException("Legacy foreign edit was overwritten.");
            File.WriteAllText(engine.LouderMeConfigPath, EqualizerApoConfigBuilder.Build(settings));

            // No out-of-process endpoint or hardware proof is implied.
            if (engine.RecoverInterruptedDiagnostic(settings))
                throw new InvalidOperationException("Ordinary APO config was misidentified as a probe.");

            settings.BoostPercent = 175;
            var stale = engine.GetStatus(settings);
            if (!stale.Configured || stale.MatchesSettings)
                throw new InvalidOperationException("Stale processing was reported applied.");
            engine.Apply(settings);
            if (!engine.GetStatus(settings).MatchesSettings)
                throw new InvalidOperationException("Updated settings did not persist.");
            var count = File.ReadAllLines(engine.MainConfigPath).Count(line =>
                line.Trim() == EqualizerApoConfigBuilder.IncludeLine);
            if (count != 1)
                throw new InvalidOperationException("Duplicate APO include was written.");

            // Existing direct duplicates must never be certified, imported
            // over, applied, or silently repaired (foreign file preserved).
            string duplicate = applied + Environment.NewLine + EqualizerApoConfigBuilder.IncludeLine;
            File.WriteAllText(engine.MainConfigPath, duplicate);
            byte[] lastManaged = File.ReadAllBytes(engine.LouderMeConfigPath);
            if (engine.GetStatus(settings).Configured)
                throw new InvalidOperationException("Duplicate direct include was reported configured.");
            foreach (Action attempt in new Action[] {
                () => engine.Apply(settings), () => engine.ConnectConfig(() => { }),
                () => { _ = engine.ManagedRouteIsNeutralForRestore(); } })
            {
                try { attempt(); throw new Exception("Duplicate direct include accepted."); }
                catch (Exception ex) when (ex is InvalidOperationException or InvalidDataException) { }
            }
            if (File.ReadAllText(engine.MainConfigPath) != duplicate ||
                !File.ReadAllBytes(engine.LouderMeConfigPath).AsSpan().SequenceEqual(lastManaged))
                throw new InvalidOperationException("Duplicate rejection modified files.");
            // Alternative spellings may refer to the same target. Never
            // classify them as disconnected and append a second include.
            foreach (string alias in new[] {
                "Include:   LouderMe.txt", "Include: .\\LouderMe.txt",
                "Include: \"LouderMe.txt\"", "Include : LouderMe.txt",
                "include: C:\\EqualizerAPO\\config\\LouderMe.txt" })
            foreach (string prefix in new[] { "# foreign config\n", applied + "\n" })
            {
                string ambiguous = prefix + alias + "\n";
                File.WriteAllText(engine.MainConfigPath, ambiguous);
                if (engine.GetStatus(settings).Configured)
                    throw new InvalidOperationException("Ambiguous direct include was reported configured.");
                foreach (Action attempt in new Action[] {
                    () => engine.Apply(settings),
                    () => engine.ConnectConfig(() => throw new Exception("Grant called for ambiguous include")),
                    () => { _ = engine.ManagedRouteIsNeutralForRestore(); },
                    () => { _ = engine.CaptureListeningFingerprint(settings); } })
                {
                    try { attempt(); throw new Exception("Ambiguous direct include accepted."); }
                    catch (Exception ex) when (ex is InvalidOperationException or InvalidDataException) { }
                }
                if (File.ReadAllText(engine.MainConfigPath) != ambiguous ||
                    !File.ReadAllBytes(engine.LouderMeConfigPath).AsSpan().SequenceEqual(lastManaged))
                    throw new InvalidOperationException("Ambiguous include rejection modified files.");
            }

            // Connected foreign and malformed managed bytes cannot be
            // silently accepted by status, normal sliders or consented setup.
            File.WriteAllText(engine.MainConfigPath, applied);
            File.WriteAllBytes(engine.LouderMeConfigPath, lastManaged);
            File.AppendAllText(engine.LouderMeConfigPath, "# foreign filter\n");
            byte[] changedManaged = File.ReadAllBytes(engine.LouderMeConfigPath);
            if (engine.GetStatus().MatchesSettings)
                throw new InvalidOperationException("Foreign managed content reported applied.");
            foreach (Action attempt in new Action[] {
                () => engine.Apply(settings), () => engine.ConnectConfig(() => { }) })
            {
                try { attempt(); throw new Exception("Foreign connected filter accepted."); }
                catch (InvalidOperationException) { }
            }
            if (!File.ReadAllBytes(engine.LouderMeConfigPath).AsSpan().SequenceEqual(changedManaged))
                throw new InvalidOperationException("Connected foreign filters were overwritten.");
            File.WriteAllBytes(engine.MainConfigPath, [0xC3, 0x28, 0x0A]);
            if (engine.GetStatus().Configured)
                throw new InvalidOperationException("Invalid UTF-8 main reported connected.");
            File.WriteAllBytes(engine.LouderMeConfigPath, lastManaged);

            // Permission failure preserves disconnected gain; foreign filters
            // remain untouched. Exact generated gain can be archived and reset.
            File.WriteAllBytes(engine.MainConfigPath, disconnected);
            try
            {
                engine.ConnectConfig(() => throw new IOException("Denied reconnect"));
                throw new Exception("Denied reconnect reported success.");
            }
            catch (IOException) { }
            if (!File.ReadAllBytes(engine.MainConfigPath).AsSpan().SequenceEqual(disconnected) ||
                !File.ReadAllBytes(engine.LouderMeConfigPath).AsSpan().SequenceEqual(lastManaged))
                throw new InvalidOperationException("Denied reconnect changed prior files.");
            File.AppendAllText(engine.LouderMeConfigPath, "# foreign filter\n");
            byte[] foreign = File.ReadAllBytes(engine.LouderMeConfigPath);
            try
            {
                engine.ConnectConfig(() => throw new Exception("Grant called for foreign config"));
                throw new Exception("Foreign disconnected file was linked.");
            }
            catch (InvalidOperationException) { }
            if (!File.ReadAllBytes(engine.LouderMeConfigPath).AsSpan().SequenceEqual(foreign))
                throw new InvalidOperationException("Foreign filter was overwritten.");
            File.WriteAllBytes(engine.LouderMeConfigPath, lastManaged);
            engine.ConnectConfig(() => { });
            string archive = engine.LouderMeConfigPath + ".disconnected-" +
                Convert.ToHexString(SHA256.HashData(lastManaged)).ToLowerInvariant() + ".bak";
            if (!File.ReadAllBytes(archive).AsSpan().SequenceEqual(lastManaged) ||
                !engine.ManagedRouteIsNeutralForRestore() ||
                !engine.GetStatus(neutral).MatchesSettings)
                throw new InvalidOperationException("Explicit reconnect did not preserve and neutralize the old gain.");

            Console.WriteLine("PASS: consent-only APO linking, ACL failure, byte-preserving rollback, duplicate refusal and disconnected gain safety.");
        }
        finally
        {
            if (Directory.Exists(temp)) Directory.Delete(temp, recursive: true);
        }
    }
}

internal sealed class LegacyApoRouteConflictException(string message, Exception? inner = null)
    : InvalidOperationException(message, inner) { }
