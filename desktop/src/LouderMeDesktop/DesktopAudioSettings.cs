using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace LouderMeDesktop;

internal sealed class DesktopAudioSettings
{
    // null means follow Windows default; explicit IDs remain local to the profile.
    public string? OutputDeviceId { get; set; }
    public bool BoostEnabled { get; set; }
    public int BoostPercent { get; set; } = 100;
    public bool EqualizerEnabled { get; set; } = true;
    public string Preset { get; set; } = "Flat";
    public float[] EqualizerGainsDb { get; set; } = new float[7];
    // Runtime-only notice; never persist recovery as an enabled effect.
    internal string? RecoveryNotice { get; set; }
    // Exact on-disk snapshot, not a portable field or an activation flag.
    internal string? PersistedRevision { get; set; }
    // Explicit import/repair previews bind ALL three generations, even
    // when the primary is healthy. Ordinary edits remain primary-based.
    internal string? RecoveryRevision { get; set; }
}

internal static class DesktopSettingsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private static string DirectoryPath => DeveloperMode.DataDirectory;
    internal static string SettingsPath => Path.Combine(DirectoryPath, "desktop-settings.json");

    private static DesktopAudioSettings Normalize(DesktopAudioSettings settings)
    {
        var eq = new float[7];
        float[] source = settings.EqualizerGainsDb ?? [];
        for (int i = 0; i < eq.Length; ++i)
        {
            float v = i < source.Length ? source[i] : 0;
            eq[i] = float.IsFinite(v) ? Math.Clamp(v, -10, 10) : 0;
        }
        // Corrupt/out-of-range persisted gain must never enable maximum amplification.
        bool validBoost = settings.BoostPercent is >= 100 and <= 300;
        return new DesktopAudioSettings
        {
            OutputDeviceId = settings.OutputDeviceId is { Length: > 0 and <= 2048 } id &&
                !string.IsNullOrWhiteSpace(id) ? id : null,
            BoostEnabled = validBoost && settings.BoostEnabled,
            BoostPercent = validBoost ? settings.BoostPercent : 100,
            EqualizerEnabled = settings.EqualizerEnabled,
            Preset = EqualizerPresets.Names.Contains(settings.Preset) ? settings.Preset : "Flat",
            EqualizerGainsDb = eq
        };
    }

    private const int MaxSettingsBytes = 64 * 1024;
    private static readonly object Gate = new();
    private enum ReadState { Missing, Valid, Invalid, Incompatible, Unavailable }
    private sealed record Candidate(ReadState State, byte[]? Bytes = null,
        DesktopAudioSettings? Settings = null);
    private static string RecoveryPath(string path, int generation) =>
        path + $".recovery-{generation}.json";
    private static readonly HashSet<string> KnownFields = new(StringComparer.Ordinal)
    {
        "OutputDeviceId", "BoostEnabled", "BoostPercent", "EqualizerEnabled",
        "Preset", "EqualizerGainsDb"
    };

    // v0.1.19 and earlier stable settings did not contain OutputDeviceId.
    // Accept only that exact historical shape; do not accept arbitrary partial JSON.
    private static readonly HashSet<string> LegacyFields = new(
        KnownFields.Where(field => field != "OutputDeviceId"), StringComparer.Ordinal);

    private static Candidate ReadCandidate(string path)
    {
        byte[]? bytes = null;
        try
        {
            // A completed rename is atomic; never trust a partial or unbounded file.
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read,
                FileShare.Read | FileShare.Delete);
            if (stream.Length > MaxSettingsBytes) return new(ReadState.Incompatible);
            bytes = new byte[checked((int)stream.Length)];
            stream.ReadExactly(bytes);
            if (stream.ReadByte() != -1) return new(ReadState.Unavailable);
            // File.WriteAllText may have produced a UTF-8 BOM in a legacy profile.
            ReadOnlyMemory<byte> json = bytes;
            if (bytes.AsSpan().StartsWith(new byte[] { 0xEF, 0xBB, 0xBF }))
                json = json[3..];
            // Reject malformed UTF-8 before any JSON string decoding can
            // replace damaged bytes with a different endpoint/preset.
            _ = new UTF8Encoding(false, true).GetCharCount(json.Span);
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return new(ReadState.Invalid, bytes);
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in doc.RootElement.EnumerateObject())
            {
                if (!KnownFields.Contains(property.Name))
                    return new(ReadState.Incompatible, bytes);
                if (!names.Add(property.Name)) return new(ReadState.Invalid, bytes);
            }
            // A partial or empty object is not a recovery generation.
            if (!KnownFields.SetEquals(names) && !LegacyFields.SetEquals(names))
                return new(ReadState.Invalid, bytes);
            var settings = doc.RootElement.Deserialize<DesktopAudioSettings>(JsonOptions);
            if (settings is null ||
                settings.BoostPercent is < 100 or > 300 ||
                settings.Preset is null || !EqualizerPresets.Names.Contains(settings.Preset) ||
                settings.EqualizerGainsDb is not { Length: 7 } ||
                settings.EqualizerGainsDb.Any(v => !float.IsFinite(v) || v < -10 || v > 10) ||
                (settings.OutputDeviceId is { } id &&
                    (id.Length is 0 or > 2048 || string.IsNullOrWhiteSpace(id))))
                return new(ReadState.Invalid, bytes);
            return new(ReadState.Valid, bytes, settings);
        }
        catch (FileNotFoundException) { return new(ReadState.Missing); }
        catch (DirectoryNotFoundException) { return new(ReadState.Missing); }
        catch (Exception ex) when (ex is JsonException or DecoderFallbackException)
        { return new(ReadState.Invalid, bytes); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
                                   or NotSupportedException)
        { return new(ReadState.Unavailable); }
    }

    // The revision binds the actual bytes (not normalized values). A valid
    // primary is authoritative; when absent/damaged the fallback generations
    // also participate so an older recovery preview cannot overwrite a newer one.
    private static string RevisionOf(Candidate candidate)
    {
        string hash = candidate.Bytes is null ? "-" :
            Convert.ToHexString(SHA256.HashData(candidate.Bytes));
        return candidate.State.ToString() + ":" + hash;
    }

    private static string AllGenerationsRevision(Candidate primary, Candidate latest, Candidate older) =>
        RevisionOf(primary) + "|" + RevisionOf(latest) + "|" + RevisionOf(older);

    private static string SnapshotRevision(Candidate primary, Candidate latest, Candidate older) =>
        primary.State == ReadState.Valid ? RevisionOf(primary) :
            AllGenerationsRevision(primary, latest, older);

    private static void RequireCurrent(DesktopAudioSettings settings, Candidate primary,
        Candidate latest, Candidate older)
    {
        if (settings.PersistedRevision is null ||
            !string.Equals(settings.PersistedRevision, SnapshotRevision(primary, latest, older),
                StringComparison.Ordinal) ||
            (settings.RecoveryRevision is { } repair &&
                !string.Equals(repair, AllGenerationsRevision(primary, latest, older), StringComparison.Ordinal)))
            throw new SettingsRevisionConflictException();
    }

    // Read-only validation for portable export/preview. No recovery writes or
    // endpoint changes. Save repeats the comparison inside its writer lock.
    internal static void VerifyCurrent(DesktopAudioSettings settings) =>
        VerifyCurrentAtPath(SettingsPath, settings);

    internal static void VerifyCurrentAtPath(string path, DesktopAudioSettings settings)
    {
        lock (Gate)
            RequireCurrent(settings, ReadCandidate(path), ReadCandidate(RecoveryPath(path, 1)),
                ReadCandidate(RecoveryPath(path, 2)));
    }

    private static DesktopAudioSettings SafeRecovery(DesktopAudioSettings? candidate, string notice)
    {
        var settings = candidate is null ? new DesktopAudioSettings() : Normalize(candidate);
        settings.BoostEnabled = false;
        settings.EqualizerEnabled = false;
        settings.RecoveryNotice = notice +
            " Boost/EQ start disabled in LouderMe; existing APO audio is not verified.";
        return settings;
    }

    public static DesktopAudioSettings Load() => LoadFromPath(SettingsPath);

    internal static DesktopAudioSettings LoadFromPath(string path)
    {
        lock (Gate)
        {
            var primary = ReadCandidate(path);
            if (primary.State == ReadState.Valid)
            {
                // Migration must preserve the exact old primary and create
                // recovery copies even if the owner never changes a slider.
                TrySeedMissingGenerations(path, primary);
                primary.Settings!.PersistedRevision = RevisionOf(primary);
                if (primary.Settings.RecoveryNotice is not null)
                    primary.Settings.RecoveryRevision = AllGenerationsRevision(primary,
                        ReadCandidate(RecoveryPath(path, 1)), ReadCandidate(RecoveryPath(path, 2)));
                return primary.Settings;
            }
            var latest = ReadCandidate(RecoveryPath(path, 1));
            var older = ReadCandidate(RecoveryPath(path, 2));
            if (primary.State == ReadState.Missing && latest.State == ReadState.Missing &&
                older.State == ReadState.Missing)
                return new DesktopAudioSettings { PersistedRevision = SnapshotRevision(primary, latest, older) };

            var recovered = latest.State == ReadState.Valid ? latest :
                older.State == ReadState.Valid ? older : null;
            var result = SafeRecovery(recovered?.Settings,
                primary.State is ReadState.Incompatible or ReadState.Unavailable
                ? "Preferences could not be read safely. Original preserved; saving is blocked until resolved."
                : recovered is null
                    ? "Preferences damaged or missing; no valid recovery copy. Original preserved."
                    : "Preferences recovered from a validated local copy; original preserved.");
            result.PersistedRevision = SnapshotRevision(primary, latest, older);
            result.RecoveryRevision = AllGenerationsRevision(primary, latest, older);
            return result;
        }
    }

    private static void TrySeedMissingGenerations(string path, Candidate loaded)
    {
        try
        {
            string target = Path.GetFullPath(path);
            string first = RecoveryPath(target, 1), second = RecoveryPath(target, 2);
            var existingFirst = ReadCandidate(first);
            var existingSecond = ReadCandidate(second);
            if (existingFirst.State == ReadState.Valid && existingSecond.State == ReadState.Valid)
                return;
            if (existingFirst.State != ReadState.Missing && existingSecond.State != ReadState.Missing)
            {
                loaded.Settings!.RecoveryNotice =
                    "Preferences loaded, but recovery copies are damaged or incompatible. Export a separate backup.";
                return;
            }
            using var writer = new FileStream(target + ".lock", FileMode.OpenOrCreate,
                FileAccess.ReadWrite, FileShare.None);
            var current = ReadCandidate(target);
            if (current.State != ReadState.Valid ||
                !current.Bytes!.AsSpan().SequenceEqual(loaded.Bytes!))
                return; // another writer published a newer primary; never seed stale state
            var latest = ReadCandidate(first);
            var older = ReadCandidate(second);
            if (latest.State == ReadState.Missing)
            {
                PublishBytes(first, current.Bytes!);
                latest = current;
            }
            if (older.State == ReadState.Missing && latest.State == ReadState.Valid)
                PublishBytes(second, latest.Bytes!);
            // A read never overwrites an invalid/incompatible existing backup.
            if (ReadCandidate(first).State != ReadState.Valid ||
                ReadCandidate(second).State != ReadState.Valid)
                loaded.Settings!.RecoveryNotice =
                    "Preferences loaded, but recovery copies are not both valid. Export a separate backup.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            loaded.Settings!.RecoveryNotice =
                "Preferences loaded, but recovery copies could not be initialized. Export a separate backup.";
        }
    }

    // Ordinary route and effect edits cannot silently repair a recovered
    // profile or overwrite damaged history. Only explicit recovery/import
    // can authorize that operation, with the existing neutral APO lease.
    internal static bool RequiresExplicitRecovery(DesktopAudioSettings settings) =>
        settings.RecoveryNotice is not null || settings.RecoveryRevision is not null;

    public static void Save(DesktopAudioSettings settings) =>
        SaveOrdinaryAtPath(SettingsPath, settings);

    internal static void SaveOrdinaryAtPath(string path, DesktopAudioSettings settings) =>
        SaveToPath(path, settings, requireRevision: true, ordinaryEdit: true);

    // Unlike normal startup migration, an explicit repair preview must not
    // seed a missing generation before the owner consents. Hold the same
    // cross-process writer lock for the three-file observation, then release
    // it before the dialog. Commit compares this complete snapshot again.
    internal static DesktopAudioSettings? InspectLocalRepair() =>
        InspectLocalRepairAtPath(SettingsPath);

    internal static DesktopAudioSettings? InspectLocalRepairAtPath(string path)
    {
        string target = Path.GetFullPath(path);
        lock (Gate)
        {
            if (!Directory.Exists(Path.GetDirectoryName(target)!)) return null;
            using var writer = new FileStream(target + ".lock", FileMode.OpenOrCreate,
                FileAccess.ReadWrite, FileShare.None);
            var primary = ReadCandidate(target);
            var latest = ReadCandidate(RecoveryPath(target, 1));
            var older = ReadCandidate(RecoveryPath(target, 2));
            var all = new[] { primary, latest, older };
            if (all.All(x => x.State == ReadState.Valid) ||
                all.All(x => x.State == ReadState.Missing))
                return null;
            // Never suggest a repair of incompatible or inaccessible data.
            // The normal export action can still preserve readable selections.
            foreach (var candidate in all) RequireWritableGeneration(candidate);
            var best = all.FirstOrDefault(x => x.State == ReadState.Valid);
            var observed = SafeRecovery(best?.Settings, primary.State == ReadState.Valid
                ? "Primary preferences are valid, but recovery generations need repair."
                : best is null
                    ? "No valid preference generation remains. Review safe defaults; damaged originals will be preserved."
                    : "Recovered selections from a validated local generation. Damaged originals will be preserved.");
            observed.PersistedRevision = SnapshotRevision(primary, latest, older);
            observed.RecoveryRevision = AllGenerationsRevision(primary, latest, older);
            return observed;
        }
    }

    // A local repair reuses the same revision-bound neutral commit as
    // portable import. Unlike importing, it only uses the inspected local
    // generations. Neither path grants permission to write live audio.
    internal static DesktopAudioSettings PrepareLocalRepair(DesktopAudioSettings observed)
    {
        ArgumentNullException.ThrowIfNull(observed);
        if (observed.RecoveryNotice is null || observed.PersistedRevision is null ||
            observed.RecoveryRevision is null)
            throw new InvalidOperationException("No inspected preference recovery requires repair.");
        var safe = Normalize(observed);
        safe.BoostEnabled = false;
        safe.EqualizerEnabled = false;
        safe.PersistedRevision = observed.PersistedRevision;
        safe.RecoveryRevision = observed.RecoveryRevision;
        safe.RecoveryNotice = observed.RecoveryNotice;
        return safe;
    }

    // Capture the exact rollback history at the time the import is
    // previewed. Ordinary edits intentionally use a primary-only revision;
    // that narrower token must never authorize explicit replacement of
    // recovery generations. No preference or recovery file is written here.
    internal static DesktopAudioSettings InspectImportBase(DesktopAudioSettings displayed) =>
        InspectImportBaseAtPath(SettingsPath, displayed);

    internal static DesktopAudioSettings InspectImportBaseAtPath(string path, DesktopAudioSettings displayed)
    {
        ArgumentNullException.ThrowIfNull(displayed);
        string target = Path.GetFullPath(path);
        lock (Gate)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            using var writer = new FileStream(target + ".lock", FileMode.OpenOrCreate,
                FileAccess.ReadWrite, FileShare.None);
            var primary = ReadCandidate(target);
            var latest = ReadCandidate(RecoveryPath(target, 1));
            var older = ReadCandidate(RecoveryPath(target, 2));
            RequireCurrent(displayed, primary, latest, older);
            foreach (var candidate in new[] { primary, latest, older })
                RequireWritableGeneration(candidate);
            // Clone all displayed selections so a modal message pump cannot
            // substitute a later UI object into the consented restore.
            var snapshot = Normalize(displayed);
            snapshot.PersistedRevision = SnapshotRevision(primary, latest, older);
            snapshot.RecoveryRevision = AllGenerationsRevision(primary, latest, older);
            return snapshot;
        }
    }

    // Import owns BOTH the preference writer lock and a read-only neutral
    // route lease through primary publication and verification. A boolean
    // precheck released APO handles before rotating the backup generations.
    // Never allow a nonneutral route to authorize a disabled restore.
    internal static void SaveImported(DesktopAudioSettings settings, Func<IDisposable?> acquireNeutral) =>
        SaveImportedAtPath(SettingsPath, settings, acquireNeutral);

    internal static void SaveImportedAtPath(string path, DesktopAudioSettings settings,
        Func<IDisposable?> acquireNeutral, Action? beforePrimaryRenameForTest = null)
    {
        ArgumentNullException.ThrowIfNull(acquireNeutral);
        ArgumentNullException.ThrowIfNull(settings);
        if (settings.BoostEnabled || settings.EqualizerEnabled)
            throw new InvalidDataException("Imported audio effects must remain disabled.");
        if (settings.RecoveryRevision is null)
            throw new SettingsRevisionConflictException();
        SaveToPath(path, settings, beforePrimaryRenameForTest: beforePrimaryRenameForTest,
            requireRevision: true, acquireCommitLease: () => acquireNeutral() ??
                throw new IOException("Disable Boost and EQ in LouderMe and resolve any APO mismatch first."));
    }

    // Revalidate under the same writer gate immediately before the ordinary
    // managed APO write. Cooperating copies cannot commit settings mid-apply.
    // This does not lock unrelated external APO tools or old app binaries.
    internal static void ApplyIfCurrent(DesktopAudioSettings settings, Action apply) =>
        ApplyIfCurrentAtPath(SettingsPath, settings, apply);

    internal static void ApplyIfCurrentAtPath(string path, DesktopAudioSettings settings, Action apply)
    {
        ArgumentNullException.ThrowIfNull(apply);
        string target = Path.GetFullPath(path);
        lock (Gate)
        {
            using var writer = new FileStream(target + ".lock", FileMode.OpenOrCreate,
                FileAccess.ReadWrite, FileShare.None);
            var current = ReadCandidate(target);
            var latest = ReadCandidate(RecoveryPath(target, 1));
            var older = ReadCandidate(RecoveryPath(target, 2));
            RequireCurrent(settings, current, latest, older);
            // A retry must use a committed primary, not a recovery/default
            // preview. Require a healthy history as well as the exact revision.
            // Compare validated values without rewriting legacy JSON formatting.
            if (current.State != ReadState.Valid || latest.State != ReadState.Valid ||
                older.State != ReadState.Valid || settings.RecoveryNotice is not null ||
                settings.RecoveryRevision is not null ||
                JsonSerializer.Serialize(current.Settings, JsonOptions) != JsonSerializer.Serialize(settings, JsonOptions))
                throw new SettingsRevisionConflictException();
            apply();
        }
    }

    private static string StageBytes(string path, byte[] bytes)
    {
        string directory = Path.GetDirectoryName(path)!;
        string stage = Path.Combine(directory, ".louderme-settings-" +
            Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            using (var stream = new FileStream(stage, FileMode.CreateNew,
                FileAccess.Write, FileShare.None))
            {
                stream.Write(bytes);
                stream.Flush(flushToDisk: true);
            }
            if (!File.ReadAllBytes(stage).AsSpan().SequenceEqual(bytes))
                throw new IOException("Settings stage verification failed.");
            return stage;
        }
        catch
        {
            CleanupStage(stage);
            throw;
        }
    }

    private static void CleanupStage(string stage)
    {
        try { if (File.Exists(stage)) File.Delete(stage); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private static void PublishBytes(string path, byte[] bytes)
    {
        string stage = StageBytes(path, bytes);
        try { File.Move(stage, path, overwrite: true); }
        finally { CleanupStage(stage); }
    }

    // Preserve every distinct damaged generation, not just the first
    // failure. Keep the legacy .unreadable artifact intact. New incidents
    // use immutable content-addressed names and a bounded local archive.
    // Never overwrite an unrelated file, even if another process creates
    // that name after inspection. No automatic deletion of owner data.
    private const int MaxAdditionalDamageArchives = 16;
    private enum ArchiveState { Missing, Exact, Different }

    private static ArchiveState InspectDamageArchive(string path, byte[] expected)
    {
        try
        {
            var attributes = File.GetAttributes(path);
            if ((attributes & (FileAttributes.ReparsePoint | FileAttributes.Directory)) != 0)
                throw new IOException("Damaged preference archive is redirected or not a file.");
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            if (stream.Length != expected.LongLength || stream.Length > MaxSettingsBytes)
                return ArchiveState.Different;
            var bytes = new byte[expected.Length];
            stream.ReadExactly(bytes);
            return stream.ReadByte() == -1 && bytes.AsSpan().SequenceEqual(expected)
                ? ArchiveState.Exact : ArchiveState.Different;
        }
        catch (FileNotFoundException) { return ArchiveState.Missing; }
        catch (DirectoryNotFoundException) { return ArchiveState.Missing; }
    }

    private static string DamageArchivePath(string path, byte[] bytes) =>
        path + ".unreadable." + Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() + ".bak";

    private static void PublishDamageArchive(string path, byte[] bytes)
    {
        string stage = StageBytes(path, bytes);
        try
        {
            try { File.Move(stage, path, overwrite: false); }
            catch (IOException)
            {
                // An existing *identical* artifact is the only harmless
                // collision. A different one must never be replaced.
                if (InspectDamageArchive(path, bytes) != ArchiveState.Exact) throw;
            }
            if (InspectDamageArchive(path, bytes) != ArchiveState.Exact)
                throw new IOException("Damaged preferences archive verification failed.");
        }
        finally { CleanupStage(stage); }
    }

    private static void PreserveDamagedGeneration(string path, Candidate candidate)
    {
        if (candidate.State != ReadState.Invalid) return;
        if (candidate.Bytes is null || candidate.Bytes.Length > MaxSettingsBytes)
            throw new IOException("Cannot preserve damaged preferences safely.");
        byte[] bytes = candidate.Bytes;
        string legacy = path + ".unreadable";
        var legacyState = InspectDamageArchive(legacy, bytes);
        if (legacyState == ArchiveState.Exact) return;
        if (legacyState == ArchiveState.Missing)
        {
            PublishDamageArchive(legacy, bytes);
            return;
        }

        string preserved = DamageArchivePath(path, bytes);
        var existing = InspectDamageArchive(preserved, bytes);
        if (existing == ArchiveState.Exact) return;
        if (existing != ArchiveState.Missing)
            throw new IOException("Damaged preferences archive checksum name conflicts with existing bytes.");
        int count = Directory.EnumerateFiles(Path.GetDirectoryName(path)!,
            Path.GetFileName(path) + ".unreadable.*.bak")
            .Take(MaxAdditionalDamageArchives).Count();
        if (count >= MaxAdditionalDamageArchives)
            throw new IOException("Damaged preferences archive limit reached. Export valid preferences and preserve the archived files before retrying.");
        PublishDamageArchive(preserved, bytes);
    }

    private static void RequireWritableGeneration(Candidate candidate)
    {
        if (candidate.State is ReadState.Incompatible or ReadState.Unavailable)
            throw new IOException("Unrecognized or inaccessible preferences preserved.");
    }

    internal static void SaveToPath(
        string path, DesktopAudioSettings settings, Action? beforePublishForTest = null,
        Action? beforePrimaryRenameForTest = null, bool requireRevision = false,
        Func<IDisposable>? acquireCommitLease = null, bool ordinaryEdit = false)
    {
        ArgumentNullException.ThrowIfNull(settings);
        string target = Path.GetFullPath(path);
        string directory = Path.GetDirectoryName(target)!;
        lock (Gate)
        {
            Directory.CreateDirectory(directory);
            // Cross-process writers cannot rotate or publish at the same time.
            // Keep this zero-byte lock file; unlinking a held lock creates a race.
            using var writer = new FileStream(target + ".lock", FileMode.OpenOrCreate,
                FileAccess.ReadWrite, FileShare.None);
            var current = ReadCandidate(target);
            var latest = ReadCandidate(RecoveryPath(target, 1));
            var older = ReadCandidate(RecoveryPath(target, 2));
            RequireWritableGeneration(current);
            RequireWritableGeneration(latest);
            RequireWritableGeneration(older);
            if (requireRevision) RequireCurrent(settings, current, latest, older);
            if (ordinaryEdit)
            {
                bool healthy = current.State == ReadState.Valid && latest.State == ReadState.Valid &&
                    older.State == ReadState.Valid;
                bool virgin = current.State == ReadState.Missing && latest.State == ReadState.Missing &&
                    older.State == ReadState.Missing;
                if (RequiresExplicitRecovery(settings) || (!healthy && !virgin))
                    throw new SettingsRecoveryRequiredException();
            }
            // Acquire before even a no-op acceptance or backup mutation;
            // retain through verified primary publication and cleanup.
            using var commitLease = acquireCommitLease?.Invoke();
            var normalized = Normalize(settings);
            byte[] bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(normalized, JsonOptions));
            if (bytes.Length > MaxSettingsBytes) throw new IOException("Preferences exceed size limit.");

            if (current.State == ReadState.Valid &&
                current.Bytes!.AsSpan().SequenceEqual(bytes) &&
                latest.State == ReadState.Valid && older.State == ReadState.Valid)
            {
                if (requireRevision) settings.PersistedRevision = RevisionOf(current);
                settings.RecoveryNotice = null; // all three live generations verified
                settings.RecoveryRevision = null;
                return;
            }

            // Stage and verify the candidate before touching either recovery generation.
            string primaryStage = StageBytes(target, bytes);
            try
            {
                beforePublishForTest?.Invoke();

                PreserveDamagedGeneration(target, current);
                PreserveDamagedGeneration(RecoveryPath(target, 1), latest);
                PreserveDamagedGeneration(RecoveryPath(target, 2), older);

                if (current.State == ReadState.Valid)
                {
                    // Keep two validated prior generations. Exact old-schema
                    // bytes remain recoverable, not a fabricated default profile.
                    if (latest.State != ReadState.Valid ||
                        !latest.Bytes!.AsSpan().SequenceEqual(current.Bytes!))
                    {
                        if (latest.State == ReadState.Valid)
                            PublishBytes(RecoveryPath(target, 2), latest.Bytes!);
                        else if (older.State != ReadState.Valid)
                            PublishBytes(RecoveryPath(target, 2), current.Bytes!);
                        PublishBytes(RecoveryPath(target, 1), current.Bytes!);
                    }
                    else if (older.State != ReadState.Valid)
                        PublishBytes(RecoveryPath(target, 2), current.Bytes!);
                }
                else
                {
                    // Retain any last good recovery copy. If none exists, the
                    // staged validated explicit selection seeds two copies;
                    // recovered values are always disabled if publication fails.
                    if (latest.State != ReadState.Valid)
                    {
                        if (older.State == ReadState.Valid)
                            PublishBytes(RecoveryPath(target, 1), older.Bytes!);
                        else
                            PublishBytes(RecoveryPath(target, 1), bytes);
                    }
                    if (older.State != ReadState.Valid)
                        PublishBytes(RecoveryPath(target, 2),
                            latest.State == ReadState.Valid ? latest.Bytes! : bytes);
                }

                // Primary is last: any prior exception leaves it untouched.
                beforePrimaryRenameForTest?.Invoke();
                File.Move(primaryStage, target, overwrite: true);
                var committed = ReadCandidate(target);
                if (committed.State != ReadState.Valid ||
                    !committed.Bytes!.AsSpan().SequenceEqual(bytes) ||
                    ReadCandidate(RecoveryPath(target, 1)).State != ReadState.Valid ||
                    ReadCandidate(RecoveryPath(target, 2)).State != ReadState.Valid)
                    throw new IOException("Preferences publication could not be verified.");
                if (requireRevision) settings.PersistedRevision = RevisionOf(committed);
                settings.RecoveryNotice = null; // do not display a stale recovery failure after repair
                settings.RecoveryRevision = null;
            }
            finally { CleanupStage(primaryStage); }
        }
    }

    internal static bool InstalledLegacyFixtureRequested =>
        !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("LOUDERME_QA_LEGACY_SHA256"));

    // Only the explicitly seeded GitHub-hosted runner profile is eligible.
    // Ordinary --check-settings-contract remains isolated in temporary fixtures.
    internal static void VerifyInstalledLegacyFixture()
    {
        if (!InstalledLegacyFixtureRequested) return;
        if (Environment.GetEnvironmentVariable("GITHUB_ACTIONS") != "true" ||
            Environment.GetEnvironmentVariable("RUNNER_ENVIRONMENT") != "github-hosted")
            throw new InvalidOperationException("Installed legacy profile test is restricted to hosted CI.");
        string expected = Environment.GetEnvironmentVariable("LOUDERME_QA_LEGACY_SHA256")!;
        string marker = Path.Combine(DirectoryPath, ".ci-legacy-preference-fixture");
        if (expected.Length != 64 || expected.Any(c => !"0123456789abcdef".Contains(c)) ||
            !File.Exists(marker) || File.ReadAllText(marker) != expected)
            throw new InvalidOperationException("Synthetic upgrade fixture marker mismatch.");
        byte[] original = File.ReadAllBytes(SettingsPath);
        string hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(original)).ToLowerInvariant();
        if (hash != expected) throw new InvalidOperationException("Legacy primary changed during setup.");
        var value = Load();
        if (value.BoostEnabled || value.EqualizerEnabled || value.BoostPercent != 275 ||
            value.OutputDeviceId is not null || value.Preset != "Custom" ||
            !value.EqualizerGainsDb.SequenceEqual(new float[] {-8, -4, 0, 1, 3, 5, 7}) ||
            !File.ReadAllBytes(SettingsPath).AsSpan().SequenceEqual(original) ||
            !File.ReadAllBytes(RecoveryPath(SettingsPath, 1)).AsSpan().SequenceEqual(original) ||
            !File.ReadAllBytes(RecoveryPath(SettingsPath, 2)).AsSpan().SequenceEqual(original))
            throw new InvalidOperationException("Installed legacy settings did not survive migration.");
    }

    // Device-free tests on unique test paths, never the actual user profile.
    private sealed class FixtureRestoreLease : IDisposable
    {
        public void Dispose() { }
    }

    internal static void RunContractSelfTests()
    {
        string root = Path.Combine(Path.GetTempPath(), "LouderMe-Prefs-" +
            Guid.NewGuid().ToString("N"));
        try
        {
            string stable = Path.Combine(root, "stable", "desktop-settings.json");
            string isolated = Path.Combine(root, "isolated-profile", "desktop-settings.json");
            if (LoadFromPath(stable).BoostPercent != 100)
                throw new InvalidOperationException("Missing preferences defaults failed.");
            var old = new DesktopAudioSettings
            {
                OutputDeviceId = "speaker-id", BoostEnabled = true,
                BoostPercent = 200, Preset = "Bass",
                EqualizerGainsDb = [1, 2, 3, 4, 5, 6, 7]
            };
            SaveToPath(stable, old);
            byte[] preserved = File.ReadAllBytes(stable);
            var loaded = LoadFromPath(stable);
            if (!loaded.BoostEnabled || loaded.BoostPercent != 200 ||
                loaded.Preset != "Bass" || loaded.EqualizerGainsDb[6] != 7 ||
                loaded.OutputDeviceId != "speaker-id")
                throw new InvalidOperationException("Boost/EQ roundtrip failed.");

            var next = new DesktopAudioSettings
            {
                OutputDeviceId = "bluetooth-id", BoostEnabled = true,
                BoostPercent = 300, Preset = "Custom",
                EqualizerGainsDb = [-9, -7, -4, 0, 4, 7, 9]
            };
            bool interrupted = false;
            try
            {
                SaveToPath(stable, next, () =>
                    throw new IOException("Injected failure after flush, before rename"));
            }
            catch (IOException) { interrupted = true; }
            if (!interrupted ||
                !File.ReadAllBytes(stable).AsSpan().SequenceEqual(preserved) ||
                Directory.EnumerateFiles(Path.GetDirectoryName(stable)!, "*.tmp").Any())
                throw new InvalidOperationException("Interrupted write damaged last-good JSON.");

            SaveToPath(isolated, next);
            if (LoadFromPath(isolated).BoostPercent != 300 ||
                LoadFromPath(isolated).OutputDeviceId != "bluetooth-id" ||
                !File.ReadAllBytes(stable).AsSpan().SequenceEqual(preserved))
                throw new InvalidOperationException("Isolated fixture overwrote stable settings.");

            SaveToPath(stable, new DesktopAudioSettings
            {
                OutputDeviceId = new string('X', 2500),
                BoostPercent = 999, Preset = "",
                EqualizerGainsDb = [float.NaN, float.PositiveInfinity, -20, 0, 3, 9, 20]
            });
            var safe = LoadFromPath(stable);
            if (safe.OutputDeviceId is not null ||
                safe.BoostEnabled || safe.BoostPercent != 100 || safe.Preset != "Flat" ||
                safe.EqualizerGainsDb[0] != 0 || safe.EqualizerGainsDb[1] != 0 ||
                safe.EqualizerGainsDb[2] != -10 || safe.EqualizerGainsDb[6] != 10)
                throw new InvalidOperationException("Nonfinite/invalid EQ values reached persistence.");

            // Exercise actual legacy JSON read, not only normalization on save.
            foreach (int invalid in new[] { -1, 99, 301, 999, int.MaxValue })
            {
                string corruptBoost = "{\"BoostEnabled\":true,\"BoostPercent\":" + invalid + "}";
                string invalidPath = Path.Combine(root, $"invalid-{invalid}.json");
                File.WriteAllText(invalidPath, corruptBoost);
                var recovered = LoadFromPath(invalidPath);
                if (recovered.BoostEnabled || recovered.BoostPercent != 100 ||
                    File.ReadAllText(invalidPath) != corruptBoost)
                    throw new InvalidOperationException("Malformed persisted Boost revived amplification.");
            }
            foreach (int valid in new[] { 275, 300 })
            {
                SaveToPath(stable, new DesktopAudioSettings { BoostEnabled = true, BoostPercent = valid });
                var recovered = LoadFromPath(stable);
                if (!recovered.BoostEnabled || recovered.BoostPercent != valid)
                    throw new InvalidOperationException("Valid high-gain selection did not survive.");
            }

            string corruptPath = Path.Combine(root, "corrupt-owner.json");
            File.WriteAllText(corruptPath, "{corrupt-owner-file");
            if (LoadFromPath(corruptPath).BoostPercent != 100 ||
                File.ReadAllText(corruptPath) != "{corrupt-owner-file")
                throw new InvalidOperationException("Corrupt legacy file was destroyed or read as valid.");

            // Three distinct committed states; newest valid primary must win.
            string durable = Path.Combine(root, "durable", "desktop-settings.json");
            SaveToPath(durable, old);
            SaveToPath(durable, next);
            var third = new DesktopAudioSettings { BoostEnabled = true, BoostPercent = 275,
                EqualizerEnabled = true, Preset = "Flat" };
            SaveToPath(durable, third);
            if (LoadFromPath(durable).BoostPercent != 275 ||
                ReadCandidate(RecoveryPath(durable, 1)).Settings?.BoostPercent != 300 ||
                ReadCandidate(RecoveryPath(durable, 2)).Settings?.BoostPercent != 200)
                throw new InvalidOperationException("Two committed generations not retained.");
            // Failure after rotating valid backups but before primary rename:
            // the current primary remains the last committed state.
            bool lateFailure = false;
            try { SaveToPath(durable, old, beforePrimaryRenameForTest:
                () => throw new IOException("Injected interruption immediately before primary rename")); }
            catch (IOException) { lateFailure = true; }
            if (!lateFailure || LoadFromPath(durable).BoostPercent != 275 ||
                ReadCandidate(RecoveryPath(durable, 1)).Settings?.BoostPercent != 275 ||
                ReadCandidate(RecoveryPath(durable, 2)).Settings?.BoostPercent != 300 ||
                Directory.EnumerateFiles(Path.GetDirectoryName(durable)!, "*.tmp").Any())
                throw new InvalidOperationException("Late interruption lost committed settings.");
            // Hold the cross-process file-share gate to inject a denied writer.
            using (var held = new FileStream(durable + ".lock", FileMode.Open,
                       FileAccess.ReadWrite, FileShare.None))
            {
                bool denied = false;
                try { SaveToPath(durable, next); }
                catch (IOException) { denied = true; }
                if (!denied || LoadFromPath(durable).BoostPercent != 275)
                    throw new InvalidOperationException("Conflicting writer modified settings.");
            }
            // Use a separate clean three-generation sequence for the recovery checks.
            durable = Path.Combine(root, "recovery", "desktop-settings.json");
            SaveToPath(durable, old);
            SaveToPath(durable, next);
            SaveToPath(durable, third);
            var cache = Path.Combine(root, "cache");
            Directory.CreateDirectory(cache);
            File.WriteAllText(Path.Combine(cache, "temporary"), "discardable");
            Directory.Delete(cache, recursive: true);
            if (LoadFromPath(durable).BoostPercent != 275)
                throw new InvalidOperationException("Cache cleanup changed durable preferences.");

            File.Delete(durable);
            var missing = LoadFromPath(durable);
            if (missing.BoostEnabled || missing.EqualizerEnabled || missing.BoostPercent != 300 ||
                missing.Preset != "Custom" || missing.RecoveryNotice is null ||
                File.Exists(durable))
                throw new InvalidOperationException("Missing primary recovery activated effects or wrote data.");
            File.WriteAllText(durable, "{broken");
            File.WriteAllText(RecoveryPath(durable, 1), "{broken-newest");
            var fallback = LoadFromPath(durable);
            if (fallback.BoostPercent != 200 || fallback.BoostEnabled || fallback.EqualizerEnabled ||
                fallback.OutputDeviceId != "speaker-id" || File.ReadAllText(durable) != "{broken")
                throw new InvalidOperationException("Older valid recovery failed.");
            SaveToPath(durable, fallback);
            if (File.ReadAllText(durable + ".unreadable") != "{broken" ||
                LoadFromPath(durable).BoostEnabled || LoadFromPath(durable).EqualizerEnabled ||
                ReadCandidate(RecoveryPath(durable, 2)).Settings?.BoostPercent != 200)
                throw new InvalidOperationException("Recovery save destroyed original or last good backup.");

            // Unknown fields are not a license to downgrade/erase newer schema.
            string unknown = Path.Combine(root, "unknown.json");
            File.WriteAllText(unknown, "{\"FutureSchema\":2}");
            bool rejected = false;
            try { SaveToPath(unknown, old); }
            catch (IOException) { rejected = true; }
            if (!rejected || File.ReadAllText(unknown) != "{\"FutureSchema\":2}" ||
                LoadFromPath(unknown).BoostEnabled)
                throw new InvalidOperationException("Unknown schema was overwritten or activated.");
            string duplicate = Path.Combine(root, "duplicate.json");
            File.WriteAllText(duplicate, "{\"BoostEnabled\":true,\"BoostEnabled\":false}");
            if (LoadFromPath(duplicate).BoostEnabled || LoadFromPath(duplicate).EqualizerEnabled)
                throw new InvalidOperationException("Duplicate JSON keys accepted.");
            if (File.ReadAllText(RecoveryPath(durable, 1) + ".unreadable") != "{broken-newest")
                throw new InvalidOperationException("Corrupt recovery original was not preserved.");
            File.WriteAllText(RecoveryPath(durable, 1), "{broken-again");
            File.WriteAllText(RecoveryPath(durable, 2), "{broken-older");
            File.Delete(durable);
            if (LoadFromPath(durable).BoostEnabled || LoadFromPath(durable).EqualizerEnabled ||
                LoadFromPath(durable).BoostPercent != 100 ||
                LoadFromPath(durable).RecoveryNotice is null)
                throw new InvalidOperationException("Both bad backups did not fail closed.");
            // Repeated distinct corruption is recoverable without deleting or
            // replacing the evidence from the first incident. The old
            // singleton .unreadable file blocked all subsequent writes.
            string repeated = Path.Combine(root, "repeated-damage", "desktop-settings.json");
            SaveToPath(repeated, old);
            SaveToPath(repeated, next);
            SaveToPath(repeated, third);
            byte[] firstDamage = Encoding.UTF8.GetBytes("{first damaged primary");
            byte[] secondDamage = Encoding.UTF8.GetBytes("{second damaged primary");
            byte[] firstBackupDamage = Encoding.UTF8.GetBytes("{first damaged backup");
            byte[] secondBackupDamage = Encoding.UTF8.GetBytes("{second damaged backup");
            string latestPath = RecoveryPath(repeated, 1);
            foreach (var (badPrimary, badBackup) in new[] {
                (firstDamage, firstBackupDamage), (secondDamage, secondBackupDamage)
            })
            {
                File.WriteAllBytes(repeated, badPrimary);
                File.WriteAllBytes(latestPath, badBackup);
                var restored = LoadFromPath(repeated);
                if (restored.BoostEnabled || restored.EqualizerEnabled ||
                    restored.RecoveryNotice is null || restored.BoostPercent != 200)
                    throw new InvalidOperationException("Repeated damage recovery lost last good selections or enabled effects.");
                var repair = PrepareLocalRepair(restored);
                if (repair.PersistedRevision != restored.PersistedRevision ||
                    repair.OutputDeviceId != restored.OutputDeviceId ||
                    !repair.EqualizerGainsDb.SequenceEqual(restored.EqualizerGainsDb))
                    throw new InvalidOperationException("Local repair lost inspected preferences.");
                bool neutralRejected = false;
                try { SaveImportedAtPath(repeated, repair, () => null); }
                catch (IOException) { neutralRejected = true; }
                if (!neutralRejected || !File.ReadAllBytes(repeated).AsSpan().SequenceEqual(badPrimary) ||
                    !File.ReadAllBytes(latestPath).AsSpan().SequenceEqual(badBackup))
                    throw new InvalidOperationException("Local repair mutated files while managed route was not neutral.");
                SaveImportedAtPath(repeated, repair, () => new FixtureRestoreLease());
                restored = repair;
                if (restored.RecoveryNotice is not null ||
                    LoadFromPath(repeated).BoostEnabled || LoadFromPath(repeated).EqualizerEnabled ||
                    ReadCandidate(latestPath).State != ReadState.Valid ||
                    ReadCandidate(RecoveryPath(repeated, 2)).State != ReadState.Valid)
                    throw new InvalidOperationException("Explicit repair did not restore all live generations.");
            }
            if (!File.ReadAllBytes(repeated + ".unreadable").AsSpan().SequenceEqual(firstDamage) ||
                !File.ReadAllBytes(latestPath + ".unreadable").AsSpan().SequenceEqual(firstBackupDamage) ||
                !File.ReadAllBytes(DamageArchivePath(repeated, secondDamage)).AsSpan().SequenceEqual(secondDamage) ||
                !File.ReadAllBytes(DamageArchivePath(latestPath, secondBackupDamage)).AsSpan().SequenceEqual(secondBackupDamage))
                throw new InvalidOperationException("Repeated repair destroyed damaged originals.");

            bool healthyRejected = false;
            try { _ = PrepareLocalRepair(LoadFromPath(repeated)); }
            catch (InvalidOperationException) { healthyRejected = true; }
            if (!healthyRejected)
                throw new InvalidOperationException("Healthy settings offered a destructive recovery.");
            // A consented repair must not follow a newer on-disk generation
            // after a modal preview. No archive or APO write is permitted.
            File.WriteAllBytes(repeated, secondDamage);
            var staleRepair = PrepareLocalRepair(LoadFromPath(repeated));
            File.WriteAllBytes(repeated, firstDamage);
            bool staleRejected = false;
            try { SaveImportedAtPath(repeated, staleRepair, () => new FixtureRestoreLease()); }
            catch (SettingsRevisionConflictException) { staleRejected = true; }
            if (!staleRejected || !File.ReadAllBytes(repeated).AsSpan().SequenceEqual(firstDamage))
                throw new InvalidOperationException("Stale local repair overwrote a newer disk snapshot.");

            // With a valid primary, normal revisions intentionally ignore
            // backup rotation. Repair consent must still bind the *damaged*
            // generations, or a newer backup could be overwritten.
            string backupOnly = Path.Combine(root, "backup-only-repair", "desktop-settings.json");
            SaveToPath(backupOnly, old);
            SaveToPath(backupOnly, next);
            SaveToPath(backupOnly, third);
            var backupPath = RecoveryPath(backupOnly, 1);
            File.WriteAllBytes(backupPath, firstBackupDamage);
            var backupPreview = InspectLocalRepairAtPath(backupOnly)
                ?? throw new InvalidOperationException("Damaged backup was not offered for explicit repair.");
            var backupRepair = PrepareLocalRepair(backupPreview);
            byte[] primaryBefore = File.ReadAllBytes(backupOnly);
            File.WriteAllBytes(backupPath, secondBackupDamage);
            bool staleBackupRejected = false;
            try { SaveImportedAtPath(backupOnly, backupRepair, () => new FixtureRestoreLease()); }
            catch (SettingsRevisionConflictException) { staleBackupRejected = true; }
            if (!staleBackupRejected ||
                !File.ReadAllBytes(backupOnly).AsSpan().SequenceEqual(primaryBefore) ||
                !File.ReadAllBytes(backupPath).AsSpan().SequenceEqual(secondBackupDamage) ||
                File.Exists(backupPath + ".unreadable"))
                throw new InvalidOperationException("Valid-primary repair consent ignored a changed backup.");
            backupRepair = PrepareLocalRepair(InspectLocalRepairAtPath(backupOnly)
                ?? throw new InvalidOperationException("Changed backup was not available for fresh inspection."));
            SaveImportedAtPath(backupOnly, backupRepair, () => new FixtureRestoreLease());
            if (backupRepair.RecoveryRevision is not null ||
                backupRepair.RecoveryNotice is not null ||
                LoadFromPath(backupOnly).BoostEnabled ||
                LoadFromPath(backupOnly).EqualizerEnabled ||
                !File.ReadAllBytes(backupPath + ".unreadable").AsSpan().SequenceEqual(secondBackupDamage))
                throw new InvalidOperationException("Fresh backup-only repair failed.");

            // Missing backups must not be seeded merely by opening or
            // cancelling the repair dialog. Ordinary startup migration is
            // deliberately separate from this explicit preview.
            string previewOnly = Path.Combine(root, "preview-only", "desktop-settings.json");
            SaveToPath(previewOnly, third);
            string previewLatest = RecoveryPath(previewOnly, 1);
            string previewOlder = RecoveryPath(previewOnly, 2);
            File.Delete(previewLatest);
            File.Delete(previewOlder);
            byte[] previewOriginal = File.ReadAllBytes(previewOnly);
            var noWritePreview = InspectLocalRepairAtPath(previewOnly)
                ?? throw new InvalidOperationException("Missing backups were not detected.");
            if (File.Exists(previewLatest) || File.Exists(previewOlder) ||
                !File.ReadAllBytes(previewOnly).AsSpan().SequenceEqual(previewOriginal) ||
                noWritePreview.BoostEnabled || noWritePreview.EqualizerEnabled ||
                noWritePreview.BoostPercent != third.BoostPercent)
                throw new InvalidOperationException("Repair preview changed disk or revived effects.");
            var consentedPreview = PrepareLocalRepair(noWritePreview);
            SaveImportedAtPath(previewOnly, consentedPreview, () => new FixtureRestoreLease());
            if (InspectLocalRepairAtPath(previewOnly) is not null ||
                ReadCandidate(previewLatest).State != ReadState.Valid ||
                ReadCandidate(previewOlder).State != ReadState.Valid ||
                LoadFromPath(previewOnly).BoostEnabled)
                throw new InvalidOperationException("Consented missing-generation repair failed.");

            // Repeated identical corruption is deduplicated, even when an
            // interruption occurs after archiving but before primary commit.
            File.WriteAllBytes(repeated, secondDamage);
            var retry = LoadFromPath(repeated);
            bool repairInterrupted = false;
            try
            {
                SaveToPath(repeated, retry, requireRevision: true,
                    beforePrimaryRenameForTest: () => throw new IOException("Injected repair interruption"));
            }
            catch (IOException) { repairInterrupted = true; }
            if (!repairInterrupted ||
                !File.ReadAllBytes(repeated).AsSpan().SequenceEqual(secondDamage) ||
                retry.RecoveryNotice is null ||
                Directory.EnumerateFiles(Path.GetDirectoryName(repeated)!, "desktop-settings.json.unreadable.*.bak").Count() != 1)
                throw new InvalidOperationException("Interrupted repeat repair changed the damaged primary or duplicated its archive.");
            retry = LoadFromPath(repeated);
            SaveToPath(repeated, retry, requireRevision: true);
            if (retry.RecoveryNotice is not null || LoadFromPath(repeated).BoostEnabled)
                throw new InvalidOperationException("Interrupted recovery could not be retried safely.");

            // A conflicting existing digest-name is not permission to
            // overwrite evidence. All current live bytes stay unchanged.
            byte[] conflictDamage = Encoding.UTF8.GetBytes("{digest collision fixture");
            string conflictArchive = DamageArchivePath(repeated, conflictDamage);
            File.WriteAllText(conflictArchive, "unrelated preserved bytes");
            File.WriteAllBytes(repeated, conflictDamage);
            byte[] latestBeforeConflict = File.ReadAllBytes(latestPath);
            byte[] olderBeforeConflict = File.ReadAllBytes(RecoveryPath(repeated, 2));
            bool archiveRejected = false;
            try { SaveToPath(repeated, LoadFromPath(repeated), requireRevision: true); }
            catch (IOException) { archiveRejected = true; }
            if (!archiveRejected || File.ReadAllText(conflictArchive) != "unrelated preserved bytes" ||
                !File.ReadAllBytes(repeated).AsSpan().SequenceEqual(conflictDamage) ||
                !File.ReadAllBytes(latestPath).AsSpan().SequenceEqual(latestBeforeConflict) ||
                !File.ReadAllBytes(RecoveryPath(repeated, 2)).AsSpan().SequenceEqual(olderBeforeConflict))
                throw new InvalidOperationException("Archive collision clobbered owner data.");

            // Bounded archive policy: no automatic eviction. Existing
            // identical damage remains repairable even at capacity.
            string capped = Path.Combine(root, "archive-cap", "desktop-settings.json");
            Directory.CreateDirectory(Path.GetDirectoryName(capped)!);
            byte[] legacyDamage = Encoding.UTF8.GetBytes("{legacy");
            PreserveDamagedGeneration(capped, new(ReadState.Invalid, legacyDamage));
            byte[] lastDamage = [];
            for (int i = 0; i < MaxAdditionalDamageArchives; ++i)
            {
                lastDamage = Encoding.UTF8.GetBytes("{incident-" + i);
                PreserveDamagedGeneration(capped, new(ReadState.Invalid, lastDamage));
            }
            PreserveDamagedGeneration(capped, new(ReadState.Invalid, lastDamage));
            bool capRejected = false;
            try { PreserveDamagedGeneration(capped, new(ReadState.Invalid, Encoding.UTF8.GetBytes("{over-cap"))); }
            catch (IOException) { capRejected = true; }
            if (!capRejected ||
                Directory.EnumerateFiles(Path.GetDirectoryName(capped)!, "*.bak").Count() != MaxAdditionalDamageArchives ||
                !File.ReadAllBytes(capped + ".unreadable").AsSpan().SequenceEqual(legacyDamage))
                throw new InvalidOperationException("Damage archive cap evicted evidence or allowed unbounded writes.");
            Console.WriteLine("PASS: repeated distinct preference corruption, immutable archives, retry/dedup, collision and bounded retention; repaired effects remain disabled.");
            // The exact v0.1.19 serializer has only five fields. #193
            // incorrectly rejected it because OutputDeviceId was added later.
            string legacy = Path.Combine(root, "legacy", "desktop-settings.json");
            Directory.CreateDirectory(Path.GetDirectoryName(legacy)!);
            const string legacyJson = "{\"BoostEnabled\":true,\"BoostPercent\":275,\"EqualizerEnabled\":true,\"Preset\":\"Custom\",\"EqualizerGainsDb\":[-8,-4,0,1,3,5,7]}";
            File.WriteAllText(legacy, legacyJson);
            byte[] legacyBytes = File.ReadAllBytes(legacy);
            var migrated = LoadFromPath(legacy);
            if (!migrated.BoostEnabled || !migrated.EqualizerEnabled || migrated.BoostPercent != 275 ||
                migrated.Preset != "Custom" || migrated.EqualizerGainsDb[6] != 7 ||
                migrated.OutputDeviceId is not null ||
                !File.ReadAllBytes(legacy).AsSpan().SequenceEqual(legacyBytes) ||
                !File.ReadAllBytes(RecoveryPath(legacy, 1)).AsSpan().SequenceEqual(legacyBytes) ||
                !File.ReadAllBytes(RecoveryPath(legacy, 2)).AsSpan().SequenceEqual(legacyBytes))
                throw new InvalidOperationException("Exact previous stable preferences did not migrate safely.");
            migrated.OutputDeviceId = "new-endpoint";
            SaveToPath(legacy, migrated);
            if (LoadFromPath(legacy).OutputDeviceId != "new-endpoint")
                throw new InvalidOperationException("Current-schema save failed after legacy load.");
            File.Delete(legacy);
            var legacyRecovered = LoadFromPath(legacy);
            if (legacyRecovered.BoostEnabled || legacyRecovered.EqualizerEnabled ||
                legacyRecovered.BoostPercent != 275 || legacyRecovered.EqualizerGainsDb[6] != 7 ||
                legacyRecovered.OutputDeviceId is not null)
                throw new InvalidOperationException("Legacy backup recovery activated effects or lost settings.");
            Console.WriteLine("PASS: exact v0.1.19 five-field migration and recovery.");
            // Reproduce sequential lost updates: the existing file-share
            // lock alone permits a stale writer after the newer one exits.
            string concurrent = Path.Combine(root, "revision", "desktop-settings.json");
            var firstRun = LoadFromPath(concurrent);
            firstRun.BoostPercent = 150;
            SaveToPath(concurrent, firstRun, requireRevision: true);
            var copyA = LoadFromPath(concurrent);
            var copyB = LoadFromPath(concurrent);
            copyB.BoostPercent = 250;
            SaveToPath(concurrent, copyB, requireRevision: true);
            byte[] committed = File.ReadAllBytes(concurrent);
            byte[] backup1 = File.ReadAllBytes(RecoveryPath(concurrent, 1));
            byte[] backup2 = File.ReadAllBytes(RecoveryPath(concurrent, 2));
            void ExpectConflict(Action action)
            {
                try { action(); }
                catch (SettingsRevisionConflictException) { return; }
                throw new InvalidOperationException("Stale settings snapshot accepted.");
            }
            copyA.BoostPercent = 175;
            ExpectConflict(() => SaveToPath(concurrent, copyA, requireRevision: true));
            ExpectConflict(() => VerifyCurrentAtPath(concurrent, copyA));
            var staleImport = PortableAudioPreferences.ForImport(old, copyA);
            ExpectConflict(() => SaveToPath(concurrent, staleImport, requireRevision: true));
            int applied = 0;
            ExpectConflict(() => ApplyIfCurrentAtPath(concurrent, copyA, () => applied++));
            if (applied != 0 || !File.ReadAllBytes(concurrent).AsSpan().SequenceEqual(committed) ||
                !File.ReadAllBytes(RecoveryPath(concurrent, 1)).AsSpan().SequenceEqual(backup1) ||
                !File.ReadAllBytes(RecoveryPath(concurrent, 2)).AsSpan().SequenceEqual(backup2))
                throw new InvalidOperationException("Stale write changed primary, backups or audio callback.");
            // Current token cannot authorize unsaved values or a stale import.
            ApplyIfCurrentAtPath(concurrent, copyB, () => applied++);
            copyB.BoostPercent = 225;
            ExpectConflict(() => ApplyIfCurrentAtPath(concurrent, copyB, () => applied++));
            SaveToPath(concurrent, copyB, requireRevision: true);
            SaveToPath(concurrent, copyB, requireRevision: true); // idempotent commit preserves token
            ApplyIfCurrentAtPath(concurrent, copyB, () => applied++);
            if (applied != 2 || LoadFromPath(concurrent).BoostPercent != 225)
                throw new InvalidOperationException("Current revision did not advance across writes.");
            ExpectConflict(() => SaveToPath(concurrent, new DesktopAudioSettings(), requireRevision: true));
            // A recovered preview binds all fallback generations if primary is absent.
            File.Delete(concurrent);
            var recoveredPreview = LoadFromPath(concurrent);
            File.WriteAllBytes(RecoveryPath(concurrent, 1), backup1);
            ExpectConflict(() => SaveToPath(concurrent, recoveredPreview, requireRevision: true));
            ExpectConflict(() => VerifyCurrentAtPath(concurrent, recoveredPreview));
            var freshRecovery = LoadFromPath(concurrent);
            SaveToPath(concurrent, freshRecovery, requireRevision: true);
            if (LoadFromPath(concurrent).BoostEnabled || LoadFromPath(concurrent).EqualizerEnabled)
                throw new InvalidOperationException("Revision-aware recovery enabled processing.");
            // Import with current consent still creates rollback generations.
            var fresh = LoadFromPath(concurrent);
            var accepted = PortableAudioPreferences.ForImport(next, InspectImportBaseAtPath(concurrent, fresh));
            byte[] beforeImport = File.ReadAllBytes(concurrent);
            byte[] beforeFirst = File.ReadAllBytes(RecoveryPath(concurrent, 1));
            byte[] beforeSecond = File.ReadAllBytes(RecoveryPath(concurrent, 2));
            bool checkedNeutral = false, importRejected = false;
            try
            {
                SaveImportedAtPath(concurrent, accepted, () =>
                {
                    checkedNeutral = true;
                    // This guard must run under the real exclusive file lock.
                    try
                    {
                        using var competing = new FileStream(concurrent + ".lock", FileMode.Open,
                            FileAccess.ReadWrite, FileShare.None);
                    }
                    catch (IOException) { return null; }
                    throw new InvalidOperationException("Import guard ran outside writer lock.");
                });
            }
            catch (IOException) { importRejected = true; }
            if (!checkedNeutral || !importRejected ||
                !File.ReadAllBytes(concurrent).AsSpan().SequenceEqual(beforeImport) ||
                !File.ReadAllBytes(RecoveryPath(concurrent, 1)).AsSpan().SequenceEqual(beforeFirst) ||
                !File.ReadAllBytes(RecoveryPath(concurrent, 2)).AsSpan().SequenceEqual(beforeSecond))
                throw new InvalidOperationException("Non-neutral import changed preferences or backups.");
            accepted.BoostEnabled = true;
            try
            {
                SaveImportedAtPath(concurrent, accepted, () => new FixtureRestoreLease());
                throw new Exception("Active imported effects accepted.");
            }
            catch (InvalidDataException) { }
            accepted.BoostEnabled = false;
            SaveImportedAtPath(concurrent, accepted, () => new FixtureRestoreLease());
            if (accepted.PersistedRevision is null || LoadFromPath(concurrent).BoostPercent != 300 ||
                LoadFromPath(concurrent).BoostEnabled || LoadFromPath(concurrent).EqualizerEnabled)
                throw new InvalidOperationException("Revision-aware import failed.");
            Console.WriteLine("PASS: stale sequential writers, import/export revision, committed-only APO callback and recovery generation fence.");
            // A valid primary does not authorize replacing a changed
            // rollback history. Reproduce an import preview, a different
            // writer's backup-only change, and the explicit confirmation.
            string importPath = Path.Combine(root, "import-generation-consent", "desktop-settings.json");
            SaveToPath(importPath, old);
            SaveToPath(importPath, next);
            SaveToPath(importPath, third);
            var displayedImport = LoadFromPath(importPath);
            var primaryOnly = PortableAudioPreferences.ForImport(old, displayedImport);
            ExpectConflict(() => SaveImportedAtPath(importPath, primaryOnly, () => new FixtureRestoreLease()));
            string imp1 = RecoveryPath(importPath, 1), imp2 = RecoveryPath(importPath, 2);
            byte[] importPrimary = File.ReadAllBytes(importPath);
            byte[] importFirst = File.ReadAllBytes(imp1);
            byte[] importOlder = File.ReadAllBytes(imp2);
            var inspected = InspectImportBaseAtPath(importPath, displayedImport);
            if (!File.ReadAllBytes(importPath).AsSpan().SequenceEqual(importPrimary) ||
                !File.ReadAllBytes(imp1).AsSpan().SequenceEqual(importFirst) ||
                !File.ReadAllBytes(imp2).AsSpan().SequenceEqual(importOlder))
                throw new InvalidOperationException("Import preview changed the preference history.");
            var consentedImport = PortableAudioPreferences.ForImport(old, inspected);
            if (consentedImport.RecoveryRevision is null || consentedImport.BoostEnabled ||
                consentedImport.EqualizerEnabled || consentedImport.OutputDeviceId != displayedImport.OutputDeviceId)
                throw new InvalidOperationException("Import lost its rollback consent or revived effects.");
            displayedImport.EqualizerGainsDb[0] = -9;
            if (inspected.EqualizerGainsDb[0] == -9)
                throw new InvalidOperationException("Import preview shares mutable EQ state.");
            File.WriteAllBytes(imp2, importFirst);
            int neutralChecks = 0;
            ExpectConflict(() => SaveImportedAtPath(importPath, consentedImport, () =>
            { neutralChecks++; return new FixtureRestoreLease(); }));
            if (neutralChecks != 0 || !File.ReadAllBytes(importPath).AsSpan().SequenceEqual(importPrimary) ||
                !File.ReadAllBytes(imp1).AsSpan().SequenceEqual(importFirst) ||
                !File.ReadAllBytes(imp2).AsSpan().SequenceEqual(importFirst))
                throw new InvalidOperationException("Stale backup-only import modified history or reached audio gate.");
            // Fresh preview binds current history; deletion after preview
            // also invalidates consent, without automatically seeding it.
            consentedImport = PortableAudioPreferences.ForImport(old,
                InspectImportBaseAtPath(importPath, LoadFromPath(importPath)));
            File.Delete(imp1);
            ExpectConflict(() => SaveImportedAtPath(importPath, consentedImport, () => new FixtureRestoreLease()));
            if (File.Exists(imp1))
                throw new InvalidOperationException("Stale import silently recreated a deleted backup.");
            var freshDisplayed = LoadFromPath(importPath);
            File.WriteAllText(imp2, "{\"FutureSchema\":2}");
            bool incompatibleRejected = false;
            try { _ = InspectImportBaseAtPath(importPath, freshDisplayed); }
            catch (IOException) { incompatibleRejected = true; }
            if (!incompatibleRejected || File.ReadAllText(imp2) != "{\"FutureSchema\":2}")
                throw new InvalidOperationException("Import preview accepted or rewrote an incompatible backup.");
            File.WriteAllBytes(imp2, importOlder);
            var finalImport = PortableAudioPreferences.ForImport(old,
                InspectImportBaseAtPath(importPath, LoadFromPath(importPath)));
            SaveImportedAtPath(importPath, finalImport, () => new FixtureRestoreLease());
            var finalState = LoadFromPath(importPath);
            if (finalState.BoostEnabled || finalState.EqualizerEnabled ||
                finalState.BoostPercent != old.BoostPercent || finalImport.RecoveryRevision is not null)
                throw new InvalidOperationException("Fresh full-history import failed.");

            // Invalid UTF-8 inside a known, otherwise valid JSON string is
            // corruption, not an alternate physical endpoint identity.
            string unicodePath = Path.Combine(root, "unicode", "desktop-settings.json");
            SaveToPath(unicodePath, old);
            byte[] validUtf8 = File.ReadAllBytes(unicodePath);
            int endpointOffset = Encoding.UTF8.GetString(validUtf8).IndexOf("speaker-id", StringComparison.Ordinal);
            if (endpointOffset < 0) throw new InvalidOperationException("UTF-8 fixture endpoint missing.");
            byte[] corruptUtf8 = (byte[])validUtf8.Clone();
            corruptUtf8[endpointOffset] = 0xff;
            File.WriteAllBytes(unicodePath, corruptUtf8);
            var unicodeRecovery = LoadFromPath(unicodePath);
            if (unicodeRecovery.BoostEnabled || unicodeRecovery.EqualizerEnabled ||
                unicodeRecovery.RecoveryNotice is null ||
                !File.ReadAllBytes(unicodePath).AsSpan().SequenceEqual(corruptUtf8))
                throw new InvalidOperationException("Damaged UTF-8 was accepted or altered.");
            SaveImportedAtPath(unicodePath, PrepareLocalRepair(unicodeRecovery), () => new FixtureRestoreLease());
            if (!File.ReadAllBytes(unicodePath + ".unreadable").AsSpan().SequenceEqual(corruptUtf8))
                throw new InvalidOperationException("UTF-8 repair lost damaged bytes.");
            // Actual cross-process-compatible file sharing on isolated APO
            // files: a separate writer cannot reactivate managed effects
            // while preference generations are being published. This would
            // succeed after the former boolean-only check released its files.
            string leasePath = Path.Combine(root, "restore-lease", "desktop-settings.json");
            var leaseEngine = new EqualizerApoEngine(Path.Combine(root, "restore-lease-apo"));
            Directory.CreateDirectory(leaseEngine.ConfigDirectory);
            File.WriteAllText(leaseEngine.MainConfigPath, EqualizerApoConfigBuilder.IncludeLine + Environment.NewLine);
            var neutralAudio = new DesktopAudioSettings { BoostEnabled = false, EqualizerEnabled = false };
            var activeAudio = new DesktopAudioSettings { BoostEnabled = true, BoostPercent = 300 };
            File.WriteAllText(leaseEngine.LouderMeConfigPath, EqualizerApoConfigBuilder.Build(neutralAudio));
            SaveToPath(leasePath, old);
            var pinnedImport = PortableAudioPreferences.ForImport(next,
                InspectImportBaseAtPath(leasePath, LoadFromPath(leasePath)));
            byte[] neutralBefore = File.ReadAllBytes(leaseEngine.LouderMeConfigPath);
            bool triedWriter = false;
            SaveImportedAtPath(leasePath, pinnedImport, leaseEngine.AcquirePreferenceRestoreLease, () =>
            {
                triedWriter = true;
                bool blocked = false;
                try { leaseEngine.Apply(activeAudio); }
                catch (IOException) { blocked = true; }
                if (!blocked || !File.ReadAllBytes(leaseEngine.LouderMeConfigPath).SequenceEqual(neutralBefore))
                    throw new InvalidOperationException("Neutral APO guard did not survive preference publication.");
                bool blockedMain = false;
                try { using var writer = new FileStream(leaseEngine.MainConfigPath,
                    FileMode.Open, FileAccess.Write, FileShare.Read); }
                catch (IOException) { blockedMain = true; }
                if (!blockedMain) throw new InvalidOperationException("Restore lease permitted a concurrent main-config writer.");
            });
            if (!triedWriter || LoadFromPath(leasePath).BoostEnabled || LoadFromPath(leasePath).EqualizerEnabled)
                throw new InvalidOperationException("Protected restore did not publish disabled selections.");
            // Once restore returns, no read lock may leak into normal apply.
            leaseEngine.Apply(activeAudio);
            var deniedImport = PortableAudioPreferences.ForImport(old,
                InspectImportBaseAtPath(leasePath, LoadFromPath(leasePath)));
            byte[] priorPrimary = File.ReadAllBytes(leasePath);
            byte[] priorBackup = File.ReadAllBytes(RecoveryPath(leasePath, 1));
            bool restoreLeaseDenied = false;
            try { SaveImportedAtPath(leasePath, deniedImport, leaseEngine.AcquirePreferenceRestoreLease); }
            catch (IOException) { restoreLeaseDenied = true; }
            if (!restoreLeaseDenied || !File.ReadAllBytes(leasePath).SequenceEqual(priorPrimary) ||
                !File.ReadAllBytes(RecoveryPath(leasePath, 1)).SequenceEqual(priorBackup))
                throw new InvalidOperationException("Active APO accepted restore or mutated preferences.");
            leaseEngine.Apply(neutralAudio);
            bool injected = false;
            try
            {
                SaveImportedAtPath(leasePath, deniedImport, leaseEngine.AcquirePreferenceRestoreLease,
                    () => throw new IOException("Synthetic restore publication failure."));
            }
            catch (IOException) { injected = true; }
            if (!injected || !File.ReadAllBytes(leasePath).SequenceEqual(priorPrimary))
                throw new InvalidOperationException("Failed restore replaced prior primary.");
            leaseEngine.Apply(activeAudio); // confirms failure also released both handles
            Console.WriteLine("PASS: neutral APO lease spans exact restore publication, excludes concurrent writers, releases on success/failure, and preserves primary on rejection.");
            Console.WriteLine("PASS: full-generation import consent, changed/deleted/incompatible rollback, immutable preview, neutral restore, exact malformed UTF-8 recovery.");
            // Explicit reapply writes only connected audio, never preferences.
            // Status inspection must leave both audio and all generations alone.
            string retryPath = Path.Combine(root, "explicit-reapply", "desktop-settings.json");
            SaveToPath(retryPath, activeAudio);
            var committedRetry = LoadFromPath(retryPath);
            string[] retryFiles = [retryPath, RecoveryPath(retryPath, 1), RecoveryPath(retryPath, 2)];
            byte[][] retryBefore = retryFiles.Select(File.ReadAllBytes).ToArray();
            leaseEngine.Apply(neutralAudio);
            byte[] audioBefore = File.ReadAllBytes(leaseEngine.LouderMeConfigPath);
            if (leaseEngine.GetStatus(committedRetry).MatchesSettings ||
                !File.ReadAllBytes(leaseEngine.LouderMeConfigPath).SequenceEqual(audioBefore) ||
                retryFiles.Where((f, i) => !File.ReadAllBytes(f).SequenceEqual(retryBefore[i])).Any())
                throw new InvalidOperationException("Audio status inspection wrote state.");
            ApplyIfCurrentAtPath(retryPath, committedRetry, () => leaseEngine.Apply(committedRetry));
            if (!leaseEngine.GetStatus(committedRetry).MatchesSettings ||
                retryFiles.Where((f, i) => !File.ReadAllBytes(f).SequenceEqual(retryBefore[i])).Any())
                throw new InvalidOperationException("Explicit audio retry rewrote preferences or failed to apply.");
            committedRetry.BoostPercent = 275;
            ExpectConflict(() => ApplyIfCurrentAtPath(retryPath, committedRetry, () => leaseEngine.Apply(committedRetry)));
            committedRetry.BoostPercent = 300;
            File.WriteAllText(retryFiles[1], "damaged");
            ExpectConflict(() => ApplyIfCurrentAtPath(retryPath, committedRetry, () => leaseEngine.Apply(committedRetry)));
            File.WriteAllBytes(retryFiles[1], retryBefore[1]);
            File.Delete(retryPath);
            var retryPreview = LoadFromPath(retryPath);
            ExpectConflict(() => ApplyIfCurrentAtPath(retryPath, retryPreview, () => leaseEngine.Apply(retryPreview)));
            if (!File.ReadAllBytes(leaseEngine.LouderMeConfigPath)
                .SequenceEqual(Encoding.UTF8.GetBytes(EqualizerApoConfigBuilder.Build(activeAudio))) ||
                File.Exists(retryPath))
                throw new InvalidOperationException("Rejected retry changed audio or published recovery.");
            Console.WriteLine("PASS: read-only audio status, explicit committed reapply, unsaved/damaged/recovered rejection, unchanged history.");
            // Reproduce the complete production recovery failure: corrupt
            // on-disk primary, saved 300%, and an actual still-active APO.
            // An ordinary endpoint/effect edit must not publish the preview.
            string recoveryPath = Path.Combine(root, "explicit-recovery", "desktop-settings.json");
            var recoveryOriginal = new DesktopAudioSettings { OutputDeviceId = "original-output",
                BoostEnabled = true, BoostPercent = 300, EqualizerEnabled = true,
                Preset = "Custom", EqualizerGainsDb = [3, -1, 0, 1, 2, 0, -3] };
            SaveToPath(recoveryPath, recoveryOriginal);
            var staleOrdinary = LoadFromPath(recoveryPath);
            leaseEngine.Apply(recoveryOriginal);
            byte[] corruptPrimary = Encoding.UTF8.GetBytes("{interrupted preference write");
            File.WriteAllBytes(recoveryPath, corruptPrimary);
            var recoveredOff = LoadFromPath(recoveryPath);
            string[] recoveryFiles = [recoveryPath, RecoveryPath(recoveryPath, 1), RecoveryPath(recoveryPath, 2)];
            byte[][] recoveryBefore = recoveryFiles.Select(File.ReadAllBytes).ToArray();
            byte[] liveBefore = File.ReadAllBytes(leaseEngine.LouderMeConfigPath);
            if (!RequiresExplicitRecovery(recoveredOff) || recoveredOff.BoostEnabled || recoveredOff.EqualizerEnabled ||
                !leaseEngine.GetStatus(recoveredOff).ManagedEffectsActive)
                throw new InvalidOperationException("Real recovered OFF/live ON fixture was not reproduced.");
            recoveredOff.OutputDeviceId = "temporary-output";
            bool ordinaryRejected = false;
            try { SaveOrdinaryAtPath(recoveryPath, recoveredOff); }
            catch (SettingsRecoveryRequiredException) { ordinaryRejected = true; }
            ExpectConflict(() => SaveOrdinaryAtPath(recoveryPath, staleOrdinary));
            if (!ordinaryRejected ||
                recoveryFiles.Where((f, i) => !File.ReadAllBytes(f).SequenceEqual(recoveryBefore[i])).Any() ||
                !File.ReadAllBytes(leaseEngine.LouderMeConfigPath).SequenceEqual(liveBefore))
                throw new InvalidOperationException("Ordinary route change implicitly repaired preferences or changed audio.");
            var observedRepair = InspectLocalRepairAtPath(recoveryPath)
                ?? throw new InvalidOperationException("Missing explicit recovery preview.");
            var explicitRepair = PrepareLocalRepair(observedRepair);
            bool liveDenied = false;
            try { SaveImportedAtPath(recoveryPath, explicitRepair, leaseEngine.AcquirePreferenceRestoreLease); }
            catch (IOException) { liveDenied = true; }
            if (!liveDenied || recoveryFiles.Where((f, i) => !File.ReadAllBytes(f).SequenceEqual(recoveryBefore[i])).Any())
                throw new InvalidOperationException("Repair before live neutralization changed a generation.");
            leaseEngine.NeutralizeManagedEffects(leaseEngine.CaptureNeutralizationFingerprint());
            if (recoveryFiles.Where((f, i) => !File.ReadAllBytes(f).SequenceEqual(recoveryBefore[i])).Any())
                throw new InvalidOperationException("Live neutralization published preferences.");
            SaveImportedAtPath(recoveryPath, explicitRepair, leaseEngine.AcquirePreferenceRestoreLease);
            var repaired = LoadFromPath(recoveryPath);
            if (RequiresExplicitRecovery(repaired) || repaired.OutputDeviceId != "original-output" ||
                repaired.BoostPercent != 300 || repaired.BoostEnabled || repaired.EqualizerEnabled ||
                !File.ReadAllBytes(recoveryPath + ".unreadable").SequenceEqual(corruptPrimary) ||
                !leaseEngine.ManagedRouteIsNeutralForRestore())
                throw new InvalidOperationException("Explicit repair failed to preserve selections, damaged bytes or neutral audio.");
            repaired.OutputDeviceId = "new-output";
            SaveOrdinaryAtPath(recoveryPath, repaired);
            if (LoadFromPath(recoveryPath).OutputDeviceId != "new-output")
                throw new InvalidOperationException("Normal route persistence did not resume after explicit repair.");
            // Damage after a healthy load must also be rejected under the
            // writer lock, even if the UI has not yet seen a recovery notice.
            var healthyBeforeDamage = LoadFromPath(recoveryPath);
            File.WriteAllText(RecoveryPath(recoveryPath, 1), "{damaged history");
            byte[][] damagedHistory = recoveryFiles.Select(File.ReadAllBytes).ToArray();
            healthyBeforeDamage.BoostPercent = 275;
            ordinaryRejected = false;
            try { SaveOrdinaryAtPath(recoveryPath, healthyBeforeDamage); }
            catch (SettingsRecoveryRequiredException) { ordinaryRejected = true; }
            if (!ordinaryRejected || recoveryFiles.Where((f, i) =>
                !File.ReadAllBytes(f).SequenceEqual(damagedHistory[i])).Any())
                throw new InvalidOperationException("A previously healthy UI silently repaired newly damaged history.");
            string virginPath = Path.Combine(root, "ordinary-first-run", "desktop-settings.json");
            var virgin = LoadFromPath(virginPath);
            virgin.BoostPercent = 150;
            SaveOrdinaryAtPath(virginPath, virgin);
            if (LoadFromPath(virginPath).BoostPercent != 150)
                throw new InvalidOperationException("Virgin ordinary save was blocked as recovery.");
            Console.WriteLine("PASS: real corrupt primary + active 300% APO, ordinary edit rejected, explicit neutralization preserves all generations, repair preserves damaged bytes and selections, normal saves resume.");
            PortableAudioPreferences.RunContractSelfTests();
            Console.WriteLine(
                "PASS: atomic Boost/EQ prefs, two recovery generations, cache isolation, " +
                "crash injection, safe recovery, schema/owner JSON preservation and finite clamping.");
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
        }
    }
}

// Dedicated conflict: UI must reload, not silently retry stale edits.
internal sealed class SettingsRevisionConflictException : IOException
{
    internal SettingsRevisionConflictException() : base(
        "Preferences changed on disk. Reloaded selections must be reviewed before retrying.") { }
}

// Distinct from a stale primary: the user must review and repair the
// local generations, not retry the same incidental route or effect write.
internal sealed class SettingsRecoveryRequiredException : IOException
{
    internal SettingsRecoveryRequiredException() : base(
        "Local preferences require explicit repair before saving audio selections.") { }
}
