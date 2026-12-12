using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace LouderMeDesktop;

// Same intentionally small wire contract as Android. Only selections cross
// platforms; active effects, endpoint IDs and startup consent never do.
internal static class PortableAudioPreferences
{
    internal const int MaxBytes = 4096;
    private const string Magic = "LOUDERME-AUDIO-PREFERENCES/1/PORTABLE";
    private static readonly Regex Number = new(
        @"^-?(?:0|[1-9][0-9]*)(?:\.[0-9]+)?(?:[eE][+-]?[0-9]+)?$",
        RegexOptions.CultureInvariant);
    private static readonly Dictionary<string, string> Presets = new(StringComparer.Ordinal)
    {
        ["FLAT"] = "Flat", ["BASS"] = "Bass", ["DEEP_BASS"] = "Deep Bass",
        ["DIALOGUE"] = "Dialogue", ["TREBLE"] = "Treble", ["SPEAKER"] = "Speaker",
        ["HEADPHONES"] = "Headphones", ["CUSTOM"] = "Custom"
    };

    private static byte[] SignBody(string body)
    {
        byte[] bytes = Encoding.ASCII.GetBytes(body);
        return Encoding.ASCII.GetBytes(body + "sha256=" +
            Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() + "\n");
    }

    public static byte[] Encode(DesktopAudioSettings settings)
    {
        if (settings.BoostPercent is < 100 or > 300 ||
            settings.EqualizerGainsDb is not { Length: 7 } ||
            settings.EqualizerGainsDb.Any(v => !float.IsFinite(v) || v is < -10 or > 10))
            throw new InvalidDataException("Invalid audio selection.");
        var preset = Presets.FirstOrDefault(p => string.Equals(p.Value, settings.Preset,
            StringComparison.Ordinal)).Key;
        if (preset is null) throw new InvalidDataException("Unknown EQ preset.");
        return SignBody(Magic + "\n" + settings.BoostPercent.ToString(CultureInfo.InvariantCulture) +
            "\n" + preset + "\n" + string.Join(",", settings.EqualizerGainsDb.Select(
                x => x.ToString("R", CultureInfo.InvariantCulture))) + "\n");
    }

    public static DesktopAudioSettings Decode(byte[] bytes)
    {
        if (bytes.Length is < 1 or > MaxBytes ||
            bytes.Any(b => b != 10 && (b < 32 || b > 126)))
            throw new InvalidDataException("Invalid or oversized audio preferences.");
        var lines = Encoding.ASCII.GetString(bytes).Split('\n');
        if (lines.Length != 6 || lines[0] != Magic || lines[5] != "")
            throw new InvalidDataException("Wrong product, version or preference fields.");
        string body = string.Join("\n", lines.Take(4)) + "\n";
        if (!SignBody(body).AsSpan().SequenceEqual(bytes))
            throw new InvalidDataException("Preference checksum mismatch.");
        if (!Regex.IsMatch(lines[1], "^[1-3][0-9]{2}$") ||
            !int.TryParse(lines[1], NumberStyles.None, CultureInfo.InvariantCulture, out int level) ||
            level is < 100 or > 300 || !Presets.TryGetValue(lines[2], out string? preset))
            throw new InvalidDataException("Invalid boost or preset.");
        var tokens = lines[3].Split(',');
        if (tokens.Length != 7) throw new InvalidDataException("Seven EQ gains required.");
        float[] gains = new float[7];
        for (int i = 0; i < gains.Length; i++)
        {
            if (!Number.IsMatch(tokens[i]) ||
                !float.TryParse(tokens[i], NumberStyles.Float, CultureInfo.InvariantCulture, out float gain) ||
                !float.IsFinite(gain) || gain is < -10 or > 10)
                throw new InvalidDataException("Invalid EQ gain.");
            gains[i] = gain;
        }
        return new DesktopAudioSettings
        {
            BoostEnabled = false, BoostPercent = level, EqualizerEnabled = false,
            Preset = preset, EqualizerGainsDb = gains
        };
    }

    public static byte[] ReadBounded(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (stream.Length is < 1 or > MaxBytes) throw new InvalidDataException("Invalid preference file size.");
        byte[] bytes = new byte[checked((int)stream.Length)];
        stream.ReadExactly(bytes);
        if (stream.ReadByte() != -1) throw new InvalidDataException("Preference file changed.");
        return bytes;
    }

    // A new export cannot clobber an existing file, including a selected
    // profile or an older backup. Stage/flush/verify in the chosen directory.
    public static void ExportNew(string path, DesktopAudioSettings settings,
        Action? beforePublishForTest = null)
    {
        path = Path.GetFullPath(path);
        if (!string.Equals(Path.GetExtension(path), ".lmprefs", StringComparison.OrdinalIgnoreCase))
            throw new IOException("Use a new .lmprefs filename.");
        string directory = Path.GetDirectoryName(path)!;
        string stage = Path.Combine(directory, ".louderme-export-" + Guid.NewGuid().ToString("N") + ".tmp");
        byte[] bytes = Encode(settings);
        try
        {
            using (var stream = new FileStream(stage, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                stream.Write(bytes);
                stream.Flush(flushToDisk: true);
            }
            if (!ReadBounded(stage).AsSpan().SequenceEqual(bytes))
                throw new IOException("Export staging mismatch.");
            beforePublishForTest?.Invoke();
            File.Move(stage, path, overwrite: false);
            if (!ReadBounded(path).AsSpan().SequenceEqual(bytes))
                throw new IOException("Could not verify exported preferences.");
        }
        finally
        {
            try { if (File.Exists(stage)) File.Delete(stage); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    public static DesktopAudioSettings ForImport(DesktopAudioSettings incoming, DesktopAudioSettings current)
    {
        // Validate and clone via the wire contract, never import an endpoint,
        // effect flag or startup action even if a caller supplied them.
        var safe = Decode(Encode(incoming));
        safe.OutputDeviceId = current.OutputDeviceId;
        safe.PersistedRevision = current.PersistedRevision;
        safe.RecoveryRevision = current.RecoveryRevision;
        return safe;
    }

    public static string Describe(DesktopAudioSettings settings) =>
        $"Boost {settings.BoostPercent}% · {settings.Preset}\n" +
        "60 / 150 / 400 / 1k / 2.5k / 6k / 12k Hz: " +
        string.Join(", ", settings.EqualizerGainsDb.Select(v => v.ToString("R", CultureInfo.InvariantCulture))) + " dB";

    internal static void RunContractSelfTests()
    {
        var current = new DesktopAudioSettings
        {
            BoostEnabled = true, EqualizerEnabled = true, BoostPercent = 275, Preset = "Custom",
            EqualizerGainsDb = [-10, -4.5f, 0, 0.5f, 3, 5, 10], OutputDeviceId = "local-endpoint"
        };
        byte[] bytes = Encode(current);
        if (Encoding.ASCII.GetString(bytes).Contains("local-endpoint"))
            throw new InvalidOperationException("Export leaked endpoint ID.");
        var parsed = Decode(bytes);
        if (parsed.BoostPercent != 275 || parsed.Preset != "Custom" ||
            !parsed.EqualizerGainsDb.SequenceEqual(current.EqualizerGainsDb) ||
            parsed.BoostEnabled || parsed.EqualizerEnabled || parsed.OutputDeviceId is not null)
            throw new InvalidOperationException("Portable preferences roundtrip failed.");
        // Android float formatting fixture; hash independently over wire bytes.
        var cross = Decode(SignBody(Magic + "\n300\nDEEP_BASS\n-10.0,-4.5,0.0,0.5,3.0,5.0,10.0\n"));
        if (cross.BoostPercent != 300 || cross.Preset != "Deep Bass" ||
            !cross.EqualizerGainsDb.SequenceEqual(current.EqualizerGainsDb))
            throw new InvalidOperationException("Android wire fixture failed.");
        var safe = ForImport(cross, current);
        if (safe.BoostEnabled || safe.EqualizerEnabled || safe.OutputDeviceId != "local-endpoint")
            throw new InvalidOperationException("Import crossed local/activation boundary.");

        void Reject(byte[] invalid)
        {
            try { Decode(invalid); }
            catch (InvalidDataException) { return; }
            throw new InvalidOperationException("Invalid portable preferences accepted.");
        }
        foreach (string body in new[]
        {
            "FOAMLENS-AUDIO-PREFERENCES/1/PORTABLE\n300\nFLAT\n0,0,0,0,0,0,0\n",
            "LOUDERME-AUDIO-PREFERENCES/2/PORTABLE\n300\nFLAT\n0,0,0,0,0,0,0\n",
            Magic + "\n301\nFLAT\n0,0,0,0,0,0,0\n",
            Magic + "\n300\nUNKNOWN\n0,0,0,0,0,0,0\n",
            Magic + "\n300\nCUSTOM\n0,0,0,0,0,0\n",
            Magic + "\n300\nCUSTOM\n0,NaN,0,0,0,0,0\n",
            Magic + "\n300\nCUSTOM\n0,Infinity,0,0,0,0,0\n",
            Magic + "\n300\nCUSTOM\n0,11,0,0,0,0,0\n",
            Magic + "\n300\nCUSTOM\n0,0,0,0,0,0,0\nstatus=ATTACHED\n",
            Magic + "\n300\nCUSTOM\n0,0,0,0,0,0,0\n../file\n",
        }) Reject(SignBody(body));
        var changed = (byte[])bytes.Clone();
        changed[32] ^= 1;
        Reject(changed);
        Reject(new byte[MaxBytes + 1]);

        string directory = Path.Combine(Path.GetTempPath(), "LouderMe-Portable-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            string output = Path.Combine(directory, "owner.lmprefs");
            ExportNew(output, current);
            if (!ReadBounded(output).AsSpan().SequenceEqual(bytes))
                throw new InvalidOperationException("Independent export bytes differ.");
            bool blocked = false;
            try { ExportNew(output, cross); } catch (IOException) { blocked = true; }
            if (!blocked || !ReadBounded(output).AsSpan().SequenceEqual(bytes))
                throw new InvalidOperationException("Existing export was clobbered.");
            string interrupted = Path.Combine(directory, "interrupted.lmprefs");
            blocked = false;
            try { ExportNew(interrupted, cross, () => throw new IOException("injected")); }
            catch (IOException) { blocked = true; }
            if (!blocked || File.Exists(interrupted) || Directory.EnumerateFiles(directory, "*.tmp").Any())
                throw new InvalidOperationException("Interrupted export left partial output.");

            string profile = Path.Combine(directory, "profile", "desktop-settings.json");
            DesktopSettingsStore.SaveToPath(profile, current);
            DesktopSettingsStore.SaveToPath(profile, safe);
            var stored = DesktopSettingsStore.LoadFromPath(profile);
            if (stored.BoostEnabled || stored.EqualizerEnabled || stored.BoostPercent != 300 ||
                stored.OutputDeviceId != "local-endpoint")
                throw new InvalidOperationException("Imported settings did not persist safely.");
        }
        finally { Directory.Delete(directory, recursive: true); }
        Console.WriteLine("PASS: portable audio preferences, cross-platform wire, strict schema/hash, " +
            "non-clobbering export and disabled restore.");
    }
}
