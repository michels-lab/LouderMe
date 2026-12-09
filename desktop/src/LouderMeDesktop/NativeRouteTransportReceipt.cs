using System.Globalization;

namespace LouderMeDesktop;

// Strict wire boundary for the final stopped queue. These are submitted
// buffers, not measurements of the loudspeaker or acoustic sound.
internal sealed record NativeRouteTransportReceipt(long Queued, long Submitted,
    long Suppressed, long Retained, long Flushed)
{
    internal string DisplayText =>
        $"Final PCM transport: queued {Queued:N0}; submitted {Submitted:N0}; " +
        $"suppressed {Suppressed:N0}; retained {Retained:N0}; flushed {Flushed:N0}. " +
        "Historical queue accounting, not acoustic evidence.";

    internal static bool TryParse(string? line, out NativeRouteTransportReceipt? receipt)
    {
        receipt = null;
        if (line is null || line.Length > 240) return false;
        string[] parts = line.Split(' ');
        if (parts.Length != 6 || parts[0] != "NATIVE_PCM_TRANSPORT_RECEIPT") return false;
        string[] keys = ["queued=", "submitted=", "suppressed=", "retained=", "flushed="];
        long[] values = new long[5];
        for (int i = 0; i < keys.Length; i++)
        {
            string token = parts[i + 1];
            if (!token.StartsWith(keys[i], StringComparison.Ordinal) ||
                !long.TryParse(token.AsSpan(keys[i].Length), NumberStyles.None,
                    CultureInfo.InvariantCulture, out values[i]) || values[i] < 0)
                return false;
        }
        long remaining = values[0];
        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] > remaining) return false;
            remaining -= values[i];
        }
        if (remaining != 0) return false;
        receipt = new(values[0], values[1], values[2], values[3], values[4]);
        return true;
    }

    internal static void RunSelfTests()
    {
        const string valid = "NATIVE_PCM_TRANSPORT_RECEIPT queued=100 submitted=70 suppressed=5 retained=15 flushed=10";
        if (!TryParse(valid, out var r) || r is null || r.Submitted != 70 || r.Flushed != 10)
            throw new InvalidOperationException("Valid terminal PCM receipt rejected.");
        foreach (string bad in new[] { valid + " extra=0",
            valid.Replace("queued=100", "queued=99"), valid.Replace("flushed=10", "flushed=0"),
            valid.Replace("retained=15", "retained=-15"), valid.Replace("queued=100", "queued=9223372036854775808"),
            valid.Replace("suppressed=5", "submitted=5"), "NATIVE_PCM_TRANSPORT_RECEIPT" })
            if (TryParse(bad, out _)) throw new InvalidOperationException("Invalid PCM receipt accepted.");
        Console.WriteLine("PASS: terminal PCM receipt strict wire parsing, counter conservation and overflow rejection.");
    }
}
