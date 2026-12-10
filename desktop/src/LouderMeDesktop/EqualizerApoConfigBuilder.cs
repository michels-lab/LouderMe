using System.Globalization;
using System.Text;

namespace LouderMeDesktop;

internal static class EqualizerApoConfigBuilder
{
    public const string IncludeMarker = "# LouderMe managed include";
    public const string IncludeLine = "Include: LouderMe.txt";

    public static string Build(DesktopAudioSettings settings)
    {
        var sb = new StringBuilder();
        sb.AppendLine("# LouderMe managed configuration");
        sb.AppendLine("# Generated automatically. Manual changes may be overwritten.");
        sb.AppendLine("Device: all");
        sb.AppendLine("Stage: post-mix");
        sb.AppendLine("Channel: all");

        var gainDb = settings.BoostEnabled
            ? BoostMath.PercentToDb(settings.BoostPercent)
            : 0d;

        sb.AppendLine(
            $"Preamp: {gainDb.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture)} dB");

        var gains = settings.EqualizerEnabled && settings.EqualizerGainsDb.Length == 7
            ? settings.EqualizerGainsDb
            : new float[7];

        sb.Append("GraphicEQ: ");
        for (var i = 0; i < EqualizerPresets.FrequenciesHz.Length; i++)
        {
            if (i > 0) sb.Append("; ");
            sb.Append(EqualizerPresets.FrequenciesHz[i]);
            sb.Append(' ');
            sb.Append(Math.Clamp(gains[i], -10f, 10f)
                .ToString("0.0", CultureInfo.InvariantCulture));
        }
        sb.AppendLine();

        return sb.ToString();
    }

    // A familiar header alone is not authority to replace foreign filters.
    internal static bool IsGeneratedConfiguration(string value)
    {
        static string Canonical(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal);
        string normalized = Canonical(value);
        string[] lines = normalized.Split('\n');
        if (lines.Length != 8 || lines[7].Length != 0 ||
            !lines[5].StartsWith("Preamp: ", StringComparison.Ordinal) ||
            !lines[5].EndsWith(" dB", StringComparison.Ordinal) ||
            !lines[6].StartsWith("GraphicEQ: ", StringComparison.Ordinal)) return false;
        string db = lines[5][8..^3];
        string[] fields = lines[6][11..].Split("; ", StringSplitOptions.None);
        if (fields.Length != 7) return false;
        var gains = new float[7];
        for (int i = 0; i < gains.Length; i++)
        {
            string prefix = EqualizerPresets.FrequenciesHz[i].ToString(CultureInfo.InvariantCulture) + " ";
            if (!fields[i].StartsWith(prefix, StringComparison.Ordinal) ||
                !float.TryParse(fields[i][prefix.Length..], NumberStyles.Float,
                    CultureInfo.InvariantCulture, out gains[i]) ||
                !float.IsFinite(gains[i]) || gains[i] < -10 || gains[i] > 10) return false;
        }
        // Restrict gain to the actually generated 100..300% values.
        for (int percent = 100; percent <= 300; ++percent)
        {
            if (BoostMath.PercentToDb(percent).ToString("+0.00;-0.00;0.00",
                    CultureInfo.InvariantCulture) != db) continue;
            return normalized == Canonical(Build(new DesktopAudioSettings {
                BoostEnabled = true, BoostPercent = percent,
                EqualizerEnabled = true, EqualizerGainsDb = gains }));
        }
        return false;
    }

    // Equalizer APO ignores commented lines. A commented sample include must
    // never be mistaken for a working LouderMe connection.
    public static int CountActiveIncludes(string existingConfig) =>
        existingConfig.Split('\n').Count(line =>
            line.Trim().Equals(IncludeLine, StringComparison.OrdinalIgnoreCase));

    public static bool HasActiveInclude(string existingConfig) =>
        CountActiveIncludes(existingConfig) > 0;

    // Do not guess Equalizer APO's resolution of alternative quoting,
    // whitespace, relative or absolute paths. A noncanonical direct
    // Include directive mentioning our filename is ambiguous and must
    // block writes, linking and certification. Nested foreign includes
    // are explicitly outside this local text inspection.
    internal static bool HasAmbiguousManagedInclude(string existingConfig) =>
        existingConfig.Split('\n').Any(line =>
        {
            string value = line.Trim();
            if (value.StartsWith("#", StringComparison.Ordinal) ||
                value.Equals(IncludeLine, StringComparison.OrdinalIgnoreCase)) return false;
            int colon = value.IndexOf(':');
            return colon > 0 &&
                value[..colon].Trim().Equals("Include", StringComparison.OrdinalIgnoreCase) &&
                value[(colon + 1)..].Contains("LouderMe.txt", StringComparison.OrdinalIgnoreCase);
        });

    public static string EnsureInclude(string existingConfig)
    {
        if (HasAmbiguousManagedInclude(existingConfig) || CountActiveIncludes(existingConfig) > 1)
            throw new InvalidOperationException("Ambiguous or duplicate LouderMe include; inspect the original configuration.");
        if (HasActiveInclude(existingConfig))
            return existingConfig;

        var prefix = existingConfig.EndsWith(Environment.NewLine, StringComparison.Ordinal)
            ? existingConfig
            : existingConfig + Environment.NewLine;

        return prefix
            + Environment.NewLine
            + IncludeMarker
            + Environment.NewLine
            + IncludeLine
            + Environment.NewLine;
    }
}
