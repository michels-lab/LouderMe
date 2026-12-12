namespace LouderMeAudioBridge;

// One wire contract shared by the standalone bridge and packaged desktop.
// The mask comes from the actual loaded native DSP, not guessed UI settings.
internal static class NativeRouteCapabilityWire
{
    private const string Prefix = "NATIVE_PCM_ROUTE_STARTED protocol=4 eqMask=";

    internal static bool IsValidMask(uint mask) => mask is 0x1f or 0x3f or 0x7f;
    internal static bool BandAvailable(uint mask, int band) =>
        IsValidMask(mask) && band is >= 0 and < 7 && (mask & (1u << band)) != 0;

    internal static string FormatReady(uint mask) =>
        IsValidMask(mask) ? Prefix + mask.ToString("X2", System.Globalization.CultureInfo.InvariantCulture)
            : throw new InvalidDataException("Invalid native EQ capability mask.");

    internal static bool TryParseReady(string? line, out uint mask)
    {
        mask = 0;
        if (line is null || !line.StartsWith(Prefix, StringComparison.Ordinal) ||
            line.Length != Prefix.Length + 2) return false;
        uint value = line[Prefix.Length..] switch { "1F" => 0x1fu, "3F" => 0x3fu, "7F" => 0x7fu, _ => 0u };
        if (!IsValidMask(value)) return false;
        mask = value;
        return true;
    }

    internal static bool Supports(uint mask, IReadOnlyList<float> gains)
    {
        if (!IsValidMask(mask) || gains.Count != 7) return false;
        for (int i = 0; i < gains.Count; i++)
            if (!float.IsFinite(gains[i]) || gains[i] is < -10 or > 10 ||
                (gains[i] != 0 && !BandAvailable(mask, i))) return false;
        return true;
    }

    internal static void RunSelfTests()
    {
        foreach (uint expected in new uint[] { 0x1f, 0x3f, 0x7f })
        {
            if (!TryParseReady(FormatReady(expected), out var actual) || actual != expected ||
                !Supports(actual, new float[7]))
                throw new InvalidOperationException("Native EQ capability handshake did not round-trip.");
            for (int band = 0; band < 7; band++)
            {
                var values = new float[7]; values[band] = 4;
                if (Supports(actual, values) != BandAvailable(expected, band))
                    throw new InvalidOperationException("GUI band admission disagrees with bridge handshake.");
            }
        }
        foreach (var invalid in new[] { "NATIVE_PCM_ROUTE_STARTED", "NATIVE_PCM_ROUTE_STARTED protocol=2",
            "NATIVE_PCM_ROUTE_STARTED protocol=3 eqMask=7F",
            Prefix, Prefix + "00", Prefix + "FF", Prefix + "1E", Prefix + "1f", Prefix + "7F extra" })
            if (TryParseReady(invalid, out _))
                throw new InvalidOperationException("Invalid/stale native bridge capability accepted.");
        if (Supports(0, new float[7]) || BandAvailable(0x7f, 7) ||
            Supports(0x7f, [0,0,0,0,0,0,float.NaN]))
            throw new InvalidOperationException("Untrusted native EQ capability enabled a control.");
        Console.WriteLine("PASS: shared native protocol-4 capability handshake, exact band admission and stale/invalid bridge rejection.");
    }
}
