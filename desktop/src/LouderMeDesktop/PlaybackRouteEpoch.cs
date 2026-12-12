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
    // A notification, selection, observed identity and their generations
    // are one transaction. Previously Notify/Advance were separate atomic
    // operations: a refresh could sample half of a callback, or publish a
    // failed enumeration's endpoint as the observed device.
    // Never hold this lock during COM, UI, file I/O or a user callback.
    private readonly object _gate = new();
    private string? _selection;
    private string? _observed;
    private long _revision;
    private long _notificationRevision;
    private bool _monitorUnavailable;
    internal long Revision { get { lock (_gate) return _revision; } }
    internal bool MonitoringAvailable { get { lock (_gate) return !_monitorUnavailable; } }
    internal string? Selection { get { lock (_gate) return _selection; } }

    internal void Select(string? id)
    {
        lock (_gate)
        {
            if (string.Equals(_selection, id, StringComparison.Ordinal)) return;
            _selection = id;
            _revision++;
        }
    }
    internal bool Observe(string? id)
    {
        lock (_gate) return ObserveLocked(id);
    }
    private bool ObserveLocked(string? id)
    {
        if (string.Equals(_observed, id, StringComparison.Ordinal)) return false;
        _observed = id;
        _revision++;
        return true;
    }

    internal readonly record struct RefreshEpoch(long Route, long Notifications);

    // Track relevant notification classes globally during discovery, without
    // invalidating stable consent for unrelated endpoint events. Both
    // counters are captured under the same lock as their mutations.
    internal RefreshEpoch BeginRefresh()
    {
        lock (_gate) return new(_revision, _notificationRevision);
    }

    internal bool TryCompleteRefresh(RefreshEpoch starting, string id, out long snapshotRevision)
    {
        lock (_gate)
        {
            snapshotRevision = -1;
            if (string.IsNullOrWhiteSpace(id) || starting.Route != _revision ||
                starting.Notifications != _notificationRevision ||
                (_selection is not null && !string.Equals(_selection, id, StringComparison.Ordinal)))
                return false;
            ObserveLocked(id);
            snapshotRevision = _revision;
            return true;
        }
    }

    internal void MarkUnavailable()
    {
        lock (_gate)
        {
            if (_monitorUnavailable) return;
            _monitorUnavailable = true;
            _revision++;
        }
    }
    private bool RelevantLocked(string id) =>
        string.Equals(id, _selection, StringComparison.Ordinal) ||
        string.Equals(id, _observed, StringComparison.Ordinal);

    internal void DefaultChanged(DataFlow flow)
    {
        // Conservative even with manual selection: another app can follow
        // a new Windows default. Do not reroute the selected endpoint.
        if (flow == DataFlow.Capture) return;
        lock (_gate) { _notificationRevision++; _revision++; }
    }
    internal void EndpointChanged(string? id)
    {
        if (string.IsNullOrWhiteSpace(id)) return;
        lock (_gate)
        {
            _notificationRevision++;
            if (RelevantLocked(id)) _revision++;
        }
    }
    internal void PropertyChanged(string? id, Guid format, int property)
    {
        if (string.IsNullOrWhiteSpace(id) ||
            !((format == DeviceFormat && property == 0) ||
              (format == OemFormat && property == 3) ||
              (format == EndpointProperties && property == 3)))
            return;
        lock (_gate)
        {
            _notificationRevision++;
            if (RelevantLocked(id)) _revision++;
        }
    }

    private bool CurrentLocked(string? expectedId, long expectedRevision, string? actualId) =>
        expectedRevision == _revision &&
        OutputRouteEvidencePolicy.SafeToWrite(expectedId, actualId) &&
        string.Equals(_observed, actualId, StringComparison.Ordinal) &&
        (_selection is null || string.Equals(_selection, actualId, StringComparison.Ordinal));

    // A read-only snapshot can be displayed when monitoring is unavailable,
    // but it cannot authorize volume writes or listening evidence.
    internal bool IsCurrent(string? expectedId, long expectedRevision, string? actualId)
    {
        lock (_gate) return CurrentLocked(expectedId, expectedRevision, actualId);
    }
    internal bool Matches(string? expectedId, long expectedRevision, string? actualId)
    {
        lock (_gate) return !_monitorUnavailable && CurrentLocked(expectedId, expectedRevision, actualId);
    }

    internal static void RunSelfTests()
    {
        static void Require(bool value, string message)
        {
            if (!value) throw new InvalidOperationException(message);
        }
        var guard = new PlaybackRouteEpoch();
        guard.Observe("A");
        var first = guard.Revision;
        Require(guard.TryCompleteRefresh(guard.BeginRefresh(), "A", out var stable) && stable == first,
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
        var beforeRefresh = guard.BeginRefresh();
        guard.DefaultChanged(DataFlow.Render);
        Require(!guard.TryCompleteRefresh(beforeRefresh, "manual", out _),
            "Event during endpoint enumeration was assigned a fresh snapshot revision.");
        guard.Select(null);
        beforeRefresh = guard.BeginRefresh();
        Require(guard.TryCompleteRefresh(beforeRefresh, "other", out long observed) &&
            observed == beforeRefresh.Route + 1 && guard.Matches("other", observed, "other"),
            "Ordinary observed device change did not produce a coherent snapshot.");

        // Reproduce the gap: default notification happened BEFORE refresh,
        // then the as-yet-unobserved endpoint B changes while COM enumeration
        // is in progress. The old route-only epoch missed this event.
        var switching = new PlaybackRouteEpoch();
        switching.Observe("A");
        switching.DefaultChanged(DataFlow.Render);
        var pending = switching.BeginRefresh();
        switching.EndpointChanged("B");
        Require(switching.Revision == pending.Route,
            "Unselected endpoint should not invalidate an established route.");
        Require(!switching.TryCompleteRefresh(pending, "B", out _),
            "New default endpoint hotplug during discovery was accepted.");
        Require(switching.Revision == pending.Route &&
            switching.Matches("A", pending.Route, "A") &&
            !switching.Matches("B", pending.Route, "B"),
            "Failed discovery published the rejected endpoint.");
        pending = switching.BeginRefresh();
        Require(switching.TryCompleteRefresh(pending, "B", out long retry) &&
            switching.Matches("B", retry, "B"), "Clean retry did not restore controls.");
        switching.DefaultChanged(DataFlow.Render);
        pending = switching.BeginRefresh();
        switching.PropertyChanged("C", DeviceFormat, 0);
        Require(!switching.TryCompleteRefresh(pending, "C", out _),
            "New endpoint format change during discovery was accepted.");
        pending = switching.BeginRefresh();
        switching.DefaultChanged(DataFlow.Capture);
        switching.PropertyChanged("C", EndpointProperties, 5);
        Require(switching.TryCompleteRefresh(pending, "C", out _),
            "Unrelated non-format/default-capture event blocked refresh.");
        var pinned = new PlaybackRouteEpoch();
        pinned.Select("manual");
        var pinEpoch = pinned.BeginRefresh();
        Require(!pinned.TryCompleteRefresh(pinEpoch, "wrong", out long failedRevision) &&
            failedRevision == -1 && pinned.Revision == pinEpoch.Route,
            "Manual selection accepted another output or mutated on rejection.");
        Require(pinned.TryCompleteRefresh(pinEpoch, "manual", out long pinRevision) &&
            pinned.Matches("manual", pinRevision, "manual") &&
            !pinned.Matches("wrong", pinRevision, "wrong"),
            "Manual endpoint snapshot identity was not enforced.");
        var atomic = new PlaybackRouteEpoch();
        atomic.Observe("A");
        long initial = atomic.Revision;
        Parallel.For(0, 512, n =>
        {
            atomic.DefaultChanged(DataFlow.Render);
            var sample = atomic.BeginRefresh();
            Require(sample.Route - initial == sample.Notifications,
                "Refresh sampled a half-published route notification.");
        });
        Require(atomic.Revision == initial + 512, "Atomic route notifications lost updates.");
        pinned.MarkUnavailable();
        Require(pinned.IsCurrent("manual", pinned.Revision, "manual") &&
            !pinned.Matches("manual", pinned.Revision, "manual"),
            "Read-only snapshot authorized a write without notification monitoring.");
        guard.MarkUnavailable();
        Require(!guard.Matches("manual", guard.Revision, "manual"),
            "Unavailable notification monitor allowed stale route evidence.");
        Console.WriteLine("PASS: normal Windows route epochs reject transient defaults, same-ID hotplug, new-endpoint discovery races, format/selection drift and concurrent events.");
    }
}
