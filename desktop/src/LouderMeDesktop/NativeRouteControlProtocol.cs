using System.Globalization;

namespace LouderMeDesktop;

// Local, opt-in bridge standard input/output protocol. Receipt acknowledgement
// means actual PCM carrying the selected native DSP command was submitted
// by the WASAPI render reader (not audible output or settled filter gain).
internal enum NativeControlReceiptKind { Queued, Submitted, Rejected }

internal readonly record struct NativeControlReceipt(long Id, NativeControlReceiptKind Kind);

internal static class NativeRouteControlProtocol
{
    // V4 requires actual render-reader payload; V3 queue receipts are rejected.
    internal static bool IsReady(string? line) =>
        LouderMeAudioBridge.NativeRouteCapabilityWire.TryParseReady(line, out _);
    internal static string Tag(long id, string action)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
        if (string.IsNullOrWhiteSpace(action) || action.Length > 180 ||
            action != action.Trim() || action.Contains('\n') || action.Contains('\r'))
            throw new ArgumentException("Unsafe native DSP command.");
        return "control " + id.ToString(CultureInfo.InvariantCulture) + " " + action;
    }

    internal static bool TryParseReceipt(string? line, out NativeControlReceipt receipt)
    {
        receipt = default;
        if (line is null || line.Length is < 22 or > 64) return false;

        const string queued = "NATIVE_CONTROL_QUEUED id=";
        const string applied = "NATIVE_CONTROL_SUBMITTED id=";
        const string rejected = "NATIVE_CONTROL_REJECTED id=";
        var kind = NativeControlReceiptKind.Queued;
        int offset;
        if (line.StartsWith(queued, StringComparison.Ordinal))
        {
            offset = queued.Length;
        }
        else if (line.StartsWith(applied, StringComparison.Ordinal))
        {
            offset = applied.Length;
            kind = NativeControlReceiptKind.Submitted;
        }
        else if (line.StartsWith(rejected, StringComparison.Ordinal))
        {
            offset = rejected.Length;
            kind = NativeControlReceiptKind.Rejected;
        }
        else return false;

        if (!long.TryParse(line[offset..], NumberStyles.None,
            CultureInfo.InvariantCulture, out long id) || id <= 0)
            return false;
        receipt = new NativeControlReceipt(id, kind);
        return true;
    }

    // Both queued command intent and its completion belong to one route epoch.
    internal static bool IsCurrentCommandSession(long requestedEpoch, long currentEpoch,
        bool sameProcess, bool canControl) =>
        sameProcess && canControl && requestedEpoch == currentEpoch;

    // The process and epoch are checked by the session before this pure
    // matching rule; QUEUED alone must never complete the UI operation.
    internal static bool IsCompletionForPending(
        NativeControlReceipt receipt, long pendingId, long receiptEpoch,
        long currentEpoch, bool sameProcess) =>
        sameProcess && receiptEpoch == currentEpoch && receipt.Id == pendingId &&
        receipt.Kind is NativeControlReceiptKind.Submitted or NativeControlReceiptKind.Rejected;

    internal static void RunContractSelfTests()
    {
        LouderMeAudioBridge.NativeRouteCapabilityWire.RunSelfTests();
        if (!IsReady("NATIVE_PCM_ROUTE_STARTED protocol=4 eqMask=7F") ||
            IsReady("NATIVE_PCM_ROUTE_STARTED") ||
            IsReady("NATIVE_PCM_ROUTE_STARTED protocol=2") ||
            IsReady("NATIVE_PCM_ROUTE_STARTED protocol=3 eqMask=7F") ||
            IsReady("NATIVE_PCM_ROUTE_STARTED protocol=4 eqMask=7F extra"))
            throw new InvalidOperationException("Incompatible bridge startup was accepted.");
        if (Tag(17, "boost 300") != "control 17 boost 300" ||
            !TryParseReceipt("NATIVE_CONTROL_QUEUED id=17", out var queued) ||
            queued.Kind != NativeControlReceiptKind.Queued || queued.Id != 17 ||
            !TryParseReceipt("NATIVE_CONTROL_SUBMITTED id=17", out var applied) ||
            applied.Kind != NativeControlReceiptKind.Submitted || applied.Id != 17 ||
            !TryParseReceipt("NATIVE_CONTROL_REJECTED id=17", out var rejected) ||
            rejected.Kind != NativeControlReceiptKind.Rejected || rejected.Id != 17)
            throw new InvalidOperationException("Tagged native command handshake protocol regressed.");

        if (!IsCurrentCommandSession(22, 22, true, true) ||
            IsCurrentCommandSession(21, 22, true, true) ||
            IsCurrentCommandSession(22, 22, false, true) ||
            IsCurrentCommandSession(22, 22, true, false))
            throw new InvalidOperationException("Queued control escaped its original route session.");

        if (!IsCompletionForPending(applied, 17, 22, 22, true) ||
            !IsCompletionForPending(rejected, 17, 22, 22, true) ||
            IsCompletionForPending(queued, 17, 22, 22, true) ||
            IsCompletionForPending(applied, 18, 22, 22, true) ||
            IsCompletionForPending(applied, 17, 21, 22, true) ||
            IsCompletionForPending(applied, 17, 22, 22, false))
            throw new InvalidOperationException("Queued, mismatched or stale DSP receipt completed the UI.");

        foreach (var invalid in new[] {
            "", "QUEUED for audio callback: Boost 300%",
            "NATIVE_CONTROL_SUBMITTED id=0", "NATIVE_CONTROL_SUBMITTED id=-1",
            "NATIVE_CONTROL_SUBMITTED id=+1",
            "NATIVE_CONTROL_SUBMITTED id=9999999999999999999999",
            "NATIVE_CONTROL_SUBMITTED id=1 more",
            "NATIVE_CONTROL_QUEUED id=abc",
            "NATIVE_PCM_ROUTE_STARTED",
            "NATIVE_CONTROL_SUBMITTED id=17\n",
            "NATIVE_CONTROL_SUPERSEDED id=17", "NATIVE_CONTROL_APPLIED id=17"
        })
            if (TryParseReceipt(invalid, out _))
                throw new InvalidOperationException("Forged or malformed native receipt accepted.");

        foreach (var action in new[] { "", " reset", "reset ", "reset\nstop" })
        {
            try { Tag(1, action); }
            catch (ArgumentException) { continue; }
            throw new InvalidOperationException("Unsafe tagged native control accepted.");
        }
        try { Tag(0, "reset"); }
        catch (ArgumentOutOfRangeException) { return; }
        throw new InvalidOperationException("Zero native receipt ID accepted.");
    }
}
