using NAudio.CoreAudioApi;

namespace LouderMeDesktop;

// Notification callbacks only update an epoch. No UI, endpoint writes or COM
// calls on the Windows callback thread. Unlike polling, A->B->A cannot reuse
// a previous consent/gesture even if the final endpoint ID is the same.
internal sealed class PlaybackRouteEpoch
{
    private static readonly Guid DeviceFormat = new("f19f064d-082c-4e27-bc73-6882a1bb8e4c");
    private static readonly Guid OemFormat = new("e4870e26-3cc5-4cd2-ba46-ca0a9a70ed04");
    private static readonly Guid EndpointProperties = new("1da5d803-d492-4edd-8c23-e0c0ffee7f0e");
    private string? _selection;
    private string? _observed;
    private long _revision;
    private int _monitorUnavailable;
    internal long Revision => Interlocked.Read(ref _revision);
    internal bool MonitoringAvailable => Volatile.Read(ref _monitorUnavailable) == 0;
    internal string? Selection => Volatile.Read(ref _selection);
    private void Advance() => Interlocked.Increment(ref _revision);

    internal void Select(string? id)
    {
        if (!string.Equals(Interlocked.Exchange(ref _selection, id), id, StringComparison.Ordinal))
            Advance();
    }
    internal bool Observe(string? id)
    {
        bool changed = !string.Equals(Interlocked.Exchange(ref _observed, id), id, StringComparison.Ordinal);
        if (changed) Advance();
        return changed;
    }

    // Permit exactly the internal observed-ID increment, never a concurrent
    // notification. The returned revision remains old if an event arrives
    // after this check, so a later write still rejects the stale snapshot.
    internal bool TryCompleteRefresh(long startingRevision, string id, out long snapshotRevision)
    {
        snapshotRevision = startingRevision + (Observe(id) ? 1 : 0);
        return snapshotRevision == Revision;
    }
    internal void MarkUnavailable()
    {
        Interlocked.Exchange(ref _monitorUnavailable, 1);
        Advance();
    }
    private bool Relevant(string? id) => !string.IsNullOrWhiteSpace(id) &&
        (string.Equals(id, Selection, StringComparison.Ordinal) ||
         string.Equals(id, Volatile.Read(ref _observed), StringComparison.Ordinal));

    internal void DefaultChanged(DataFlow flow)
    {
        // Conservative for listening evidence, even with manual selection:
        // another app can follow Windows' new render default. Do not reroute.
        if (flow != DataFlow.Capture) Advance();
    }
    internal void EndpointChanged(string? id)
    {
        if (Relevant(id)) Advance();
    }
    internal void PropertyChanged(string? id, Guid format, int property)
    {
        if (Relevant(id) && ((format == DeviceFormat && property == 0) ||
            (format == OemFormat && property == 3) ||
            (format == EndpointProperties && property == 3)))
            Advance();
    }

    internal bool Matches(string? expectedId, long expectedRevision, string? actualId) =>
        MonitoringAvailable && expectedRevision == Revision &&
        OutputRouteEvidencePolicy.SafeToWrite(expectedId, actualId);

    internal static void RunSelfTests()
    {
        static void Require(bool value, string message)
        {
            if (!value) throw new InvalidOperationException(message);
        }
        var guard = new PlaybackRouteEpoch();
        guard.Observe("A");
        var first = guard.Revision;
        Require(guard.TryCompleteRefresh(first, "A", out var stable) && stable == first,
            "Stable snapshot rejected.");
        Require(guard.Matches("A", first, "A"), "Current route not writable.");
        guard.DefaultChanged(DataFlow.Capture);
        guard.EndpointChanged("unrelated");
        guard.PropertyChanged("A", EndpointProperties, 5);
        Require(guard.Matches("A", first, "A"), "Unrelated event invalidated output.");
        guard.DefaultChanged(DataFlow.Render);
        guard.DefaultChanged(DataFlow.Render); // A->B->A with no poll of B
        Require(!guard.Matches("A", first, "A"), "Transient default route reused stale gesture.");
        var second = guard.Revision;
        guard.EndpointChanged("A");
        guard.EndpointChanged("A"); // disconnect/reconnect exact ID
        Require(!guard.Matches("A", second, "A"), "Same-ID hotplug reused stale evidence.");
        guard.Select("manual");
        guard.Observe("manual");
        var selected = guard.Revision;
        guard.PropertyChanged("manual", DeviceFormat, 0);
        Require(!guard.Matches("manual", selected, "manual"), "Format change reused listening proof.");
        selected = guard.Revision;
        guard.Select(null);
        guard.Select("manual");
        Require(!guard.Matches("manual", selected, "manual"), "Selection ABA reused consent.");
        selected = guard.Revision;
        Parallel.For(0, 64, _ => guard.EndpointChanged("manual"));
        Require(guard.Revision == selected + 64, "Concurrent notifications lost revisions.");
        long beforeRefresh = guard.Revision;
        guard.DefaultChanged(DataFlow.Render);
        Require(!guard.TryCompleteRefresh(beforeRefresh, "manual", out _),
            "Event during endpoint enumeration was assigned a fresh snapshot revision.");
        beforeRefresh = guard.Revision;
        Require(guard.TryCompleteRefresh(beforeRefresh, "other", out long observed) &&
            observed == beforeRefresh + 1 && guard.Matches("other", observed, "other"),
            "Ordinary observed device change did not produce a coherent snapshot.");
        guard.MarkUnavailable();
        Require(!guard.Matches("manual", guard.Revision, "manual"),
            "Unavailable notification monitor allowed stale route evidence.");
        Console.WriteLine("PASS: normal Windows route epochs reject transient defaults, same-ID hotplug, format/selection drift and concurrent events.");
    }
}
