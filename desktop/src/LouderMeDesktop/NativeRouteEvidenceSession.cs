namespace LouderMeDesktop;

// One ordered stdout evidence epoch for one owned child. Per-message parsing
// is not sufficient: a valid-looking terminal receipt can contradict earlier
// observations, and duplicate ready/terminal messages are never new evidence.
// Called only by the owned stdout reader, not the audio callback or UI.
internal sealed class NativeRouteEvidenceSession
{
    internal enum Kind { Diagnostic, Ready, Telemetry, Control, Terminal }
    internal readonly record struct Message(Kind Kind,
        NativeRouteTelemetry? Telemetry = null,
        NativeControlReceipt Control = default,
        NativeRouteTransportReceipt? Terminal = null);

    private bool _ready, _finished, _invalid;
    internal uint SupportedEqMask { get; private set; }
    private NativeRouteTelemetry? _last;

    internal Message Observe(string line)
    {
        if (_invalid) throw new InvalidDataException("Native route evidence epoch already invalidated.");
        try { return Read(line); }
        catch (InvalidDataException) { _invalid = true; throw; }
    }

    private Message Read(string line)
    {
        if (line.StartsWith("NATIVE_PCM_ROUTE_STARTED", StringComparison.Ordinal))
        {
            if (_ready || _finished ||
                !LouderMeAudioBridge.NativeRouteCapabilityWire.TryParseReady(line, out uint mask))
                throw new InvalidDataException("Duplicate or incompatible native readiness.");
            SupportedEqMask = mask;
            _ready = true;
            return new(Kind.Ready);
        }
        if (line.StartsWith("sourceFrames=", StringComparison.Ordinal))
        {
            RequireLive();
            if (!NativeRouteTelemetry.TryParse(line, out var next) || next is null ||
                (_last is not null && !IsMonotonic(_last, next)))
                throw new InvalidDataException("Malformed or regressing native PCM telemetry.");
            _last = next;
            return new(Kind.Telemetry, Telemetry: next);
        }
        if (line.StartsWith("NATIVE_CONTROL_", StringComparison.Ordinal))
        {
            RequireLive();
            if (!NativeRouteControlProtocol.TryParseReceipt(line, out var receipt))
                throw new InvalidDataException("Malformed native DSP control receipt.");
            // QUEUED can race APPLIED on different child threads. The
            // existing pending-ID and owner epoch contract remains the
            // authority for completion; do not require a wire ordering
            // the native publisher does not guarantee.
            return new(Kind.Control, Control: receipt);
        }
        if (line.StartsWith("NATIVE_PCM_TRANSPORT_RECEIPT", StringComparison.Ordinal))
        {
            RequireLive();
            if (!NativeRouteTransportReceipt.TryParse(line, out var terminal) || terminal is null ||
                (_last is not null && (terminal.Queued < _last.QueuedPhysicalFrames ||
                 terminal.Submitted < _last.RenderConsumedFrames ||
                 terminal.Flushed < _last.FlushedOutputFrames)))
                throw new InvalidDataException("Terminal native accounting contradicts live evidence.");
            _finished = true;
            return new(Kind.Terminal, Terminal: terminal);
        }
        // Human-readable diagnostics are not evidence and may follow the
        // final queue receipt. Unknown text cannot certify a state change.
        return new(Kind.Diagnostic);
    }

    private void RequireLive()
    {
        if (!_ready || _finished)
            throw new InvalidDataException("Native evidence outside the active protocol epoch.");
    }

    private static bool IsMonotonic(NativeRouteTelemetry a, NativeRouteTelemetry b) =>
        b.SourceFrames >= a.SourceFrames &&
        b.QueuedPhysicalFrames >= a.QueuedPhysicalFrames &&
        b.RenderConsumedFrames >= a.RenderConsumedFrames &&
        b.DroppedSourceFrames >= a.DroppedSourceFrames &&
        b.Overflows >= a.Overflows && b.QueueResets >= a.QueueResets &&
        b.FlushedOutputFrames >= a.FlushedOutputFrames &&
        b.StarvedRenderReads >= a.StarvedRenderReads &&
        b.CommandsPublished >= a.CommandsPublished &&
        b.CommandsApplied >= a.CommandsApplied &&
        b.CommandsSuperseded >= a.CommandsSuperseded;

    internal static void RunSelfTests()
    {
        const string ready = "NATIVE_PCM_ROUTE_STARTED protocol=4 eqMask=7F";
        const string live = "sourceFrames=100 queuedPhysicalFrames=100 renderConsumedFrames=70 " +
            "droppedSourceFrames=10 overflows=2 queueResets=1 flushedOutputFrames=10 " +
            "starvedRenderReads=3 liveCommandsPublished=3 liveCommandsApplied=2 liveCommandsSuperseded=1";
        const string terminal = "NATIVE_PCM_TRANSPORT_RECEIPT queued=120 submitted=80 suppressed=5 retained=20 flushed=15";
        static void Check(bool ok, string reason)
        { if (!ok) throw new InvalidOperationException(reason); }
        static void Reject(NativeRouteEvidenceSession route, string line)
        {
            try { route.Observe(line); }
            catch (InvalidDataException) { return; }
            throw new InvalidOperationException("Invalid native evidence sequence accepted: " + line);
        }
        var good = new NativeRouteEvidenceSession();
        Check(good.Observe("Formats: virtual").Kind == Kind.Diagnostic &&
            good.Observe(ready).Kind == Kind.Ready && good.SupportedEqMask == 0x7f &&
            good.Observe(live).Kind == Kind.Telemetry &&
            good.Observe(live).Kind == Kind.Telemetry &&
            good.Observe("NATIVE_CONTROL_SUBMITTED id=7").Kind == Kind.Control &&
            good.Observe("NATIVE_CONTROL_QUEUED id=7").Kind == Kind.Control &&
            good.Observe(terminal).Terminal?.Submitted == 80 &&
            good.Observe("Capture stopped.").Kind == Kind.Diagnostic,
            "Valid owned protocol or legitimate APPLIED/QUEUED race rejected.");
        Reject(good, terminal); // duplicate even if identical is not new evidence
        var early = new NativeRouteEvidenceSession();
        Reject(early, terminal);
        Reject(early, ready); // never recover the invalidated epoch
        Reject(new NativeRouteEvidenceSession(), live);
        Reject(new NativeRouteEvidenceSession(), "NATIVE_PCM_ROUTE_STARTED protocol=1");
        foreach (var bad in new[] { ready, "sourceFrames=oops",
            "NATIVE_CONTROL_SUBMITTED id=0",
            live.Replace("sourceFrames=100", "sourceFrames=99"),
            live.Replace("queuedPhysicalFrames=100", "queuedPhysicalFrames=99"),
            live.Replace("renderConsumedFrames=70", "renderConsumedFrames=69"),
            live.Replace("droppedSourceFrames=10", "droppedSourceFrames=9"),
            live.Replace("overflows=2", "overflows=1"),
            live.Replace("queueResets=1", "queueResets=0").Replace("flushedOutputFrames=10", "flushedOutputFrames=0"),
            live.Replace("flushedOutputFrames=10", "flushedOutputFrames=9"),
            live.Replace("starvedRenderReads=3", "starvedRenderReads=2"),
            live.Replace("liveCommandsPublished=3", "liveCommandsPublished=2"),
            live.Replace("liveCommandsApplied=2", "liveCommandsApplied=1"),
            live.Replace("liveCommandsSuperseded=1", "liveCommandsSuperseded=0"),
            "NATIVE_PCM_TRANSPORT_RECEIPT queued=99 submitted=70 suppressed=0 retained=19 flushed=10",
            "NATIVE_PCM_TRANSPORT_RECEIPT queued=120 submitted=69 suppressed=5 retained=31 flushed=15",
            "NATIVE_PCM_TRANSPORT_RECEIPT queued=120 submitted=80 suppressed=5 retained=26 flushed=9" })
        {
            var route = new NativeRouteEvidenceSession();
            route.Observe(ready);
            route.Observe(live);
            Reject(route, bad);
            Reject(route, terminal);
        }
        var after = new NativeRouteEvidenceSession();
        after.Observe(ready); after.Observe(terminal); Reject(after, live);
        var shortRun = new NativeRouteEvidenceSession();
        shortRun.Observe("NATIVE_PCM_ROUTE_STARTED protocol=4 eqMask=1F");
        Check(shortRun.SupportedEqMask == 0x1f, "Low-rate capability did not bind to session.");
        Check(shortRun.Observe("NATIVE_PCM_TRANSPORT_RECEIPT queued=0 submitted=0 suppressed=0 retained=0 flushed=0").Terminal is not null,
            "Valid short zero-PCM session rejected.");
        Console.WriteLine("PASS: native owned evidence epoch, monotonic PCM/control counters, terminal consistency, duplicate/late/invalid receipt rejection.");
    }
}
