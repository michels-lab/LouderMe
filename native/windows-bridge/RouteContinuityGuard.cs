using NAudio.CoreAudioApi;

namespace LouderMeAudioBridge;

// One notification epoch across all attempts. Callbacks only latch an
// integer; they never call COM, block, switch routes or stop audio clients.
internal sealed class RouteContinuityGuard : IDisposable
{
    internal enum Fault { None, DefaultRenderChanged, SelectedDeviceChanged, SelectedFormatChanged }
    private static readonly Guid DeviceFormat = new("f19f064d-082c-4e27-bc73-6882a1bb8e4c");
    private static readonly Guid OemFormat = new("e4870e26-3cc5-4cd2-ba46-ca0a9a70ed04");
    private static readonly Guid EndpointProperties = new("1da5d803-d492-4edd-8c23-e0c0ffee7f0e");
    private readonly string _source, _sink;
    private int _fault;
    private MMDeviceEnumerator? _enumerator;
    private MMDeviceNotificationClient? _notifications;

    internal RouteContinuityGuard(string source, string sink)
    {
        if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(sink) ||
            string.Equals(source, sink, StringComparison.Ordinal))
            throw new ArgumentException("Distinct exact endpoint IDs required.");
        _source = source;
        _sink = sink;
    }
    internal Fault Reason => (Fault)Volatile.Read(ref _fault);
    internal bool IsSafe => Reason == Fault.None;
    private bool Selected(string? id) => string.Equals(id, _source, StringComparison.Ordinal) ||
        string.Equals(id, _sink, StringComparison.Ordinal);
    private void Invalidate(Fault reason) =>
        Interlocked.CompareExchange(ref _fault, (int)reason, (int)Fault.None);

    internal void OnDefaultChanged(DataFlow flow)
    {
        // Even a return to the original ID might be the end of A->B->A.
        if (flow != DataFlow.Capture) Invalidate(Fault.DefaultRenderChanged);
    }
    internal void OnDeviceChanged(string? id)
    {
        if (Selected(id)) Invalidate(Fault.SelectedDeviceChanged);
    }
    internal void OnDeviceState(string? id, DeviceState state)
    {
        if (state != DeviceState.Active) OnDeviceChanged(id);
    }
    internal void OnProperty(string? id, Guid formatId, int propertyId)
    {
        if (!Selected(id)) return;
        // Windows SDK shared mix/OEM format and physical speaker map.
        // Volume/name changes do not invalidate the route.
        if (IsFormatProperty(formatId, propertyId))
            Invalidate(Fault.SelectedFormatChanged);
    }

    // The same Windows SDK property contract protects direct and global
    // route owners; a friendly-name change is not a format change.
    internal static bool IsFormatProperty(Guid formatId, int propertyId) =>
        (formatId == DeviceFormat && propertyId == 0) ||
        (formatId == OemFormat && propertyId == 3) ||
        (formatId == EndpointProperties && propertyId == 3);

    internal void Attach()
    {
        RequireSafe();
        if (_notifications is not null) return;
        var enumerator = new MMDeviceEnumerator();
        try
        {
            var client = enumerator.CreateNotificationClient(useSynchronizationContext: false);
            client.DefaultDeviceChanged += (_, e) => OnDefaultChanged(e.Flow);
            client.DeviceStateChanged += (_, e) => OnDeviceState(e.DeviceId, e.NewState);
            client.DeviceAdded += (_, e) => OnDeviceChanged(e.DeviceId);
            client.DeviceRemoved += (_, e) => OnDeviceChanged(e.DeviceId);
            client.PropertyValueChanged += (_, e) =>
                OnProperty(e.DeviceId, e.PropertyKey.formatId, e.PropertyKey.propertyId);
            _enumerator = enumerator;
            _notifications = client;
        }
        catch { enumerator.Dispose(); throw; }
    }

    // Polling remains an independent safety fence, even if a Windows
    // notification was delayed or missed. Never retry an observed change.
    internal void RejectObservedDeviceChange()
    {
        Invalidate(Fault.SelectedDeviceChanged);
        RequireSafe();
    }
    internal void CheckFormat(RouteFormatEpoch epoch, NAudio.Wave.WaveFormat source,
        NAudio.Wave.WaveFormat sink)
    {
        try { epoch.EnsureUnchanged(source, sink); }
        catch (AudioRouteRecoverableException)
        {
            Invalidate(Fault.SelectedFormatChanged);
            RequireSafe();
        }
        RequireSafe();
    }

    internal void RequireSafe()
    {
        if (!IsSafe)
            throw new DefaultRenderRouteChangedException(
                "Windows route continuity invalidated (" + Reason + "). New explicit consent required.");
    }

    public void Dispose()
    {
        try { _notifications?.Dispose(); }
        finally { _enumerator?.Dispose(); }
        _notifications = null;
        _enumerator = null;
    }

    internal static void RunSelfTests()
    {
        static void Check(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }
        using var guard = new RouteContinuityGuard("virtual", "physical");
        guard.OnDefaultChanged(DataFlow.Capture);
        guard.OnDeviceChanged("unrelated");
        guard.OnDeviceState("physical", DeviceState.Active);
        guard.OnProperty("virtual", EndpointProperties, 5);
        guard.OnProperty("unrelated", DeviceFormat, 0);
        Check(guard.IsSafe, "Unrelated/volume/capture event invalidated route.");
        // Reproduce the original polling-only blind spot.
        var polling = new DefaultRenderRouteFence();
        var original = new DefaultRenderRouteFence.Snapshot("virtual", "virtual", "physical");
        polling.VerifyOrPin(original);
        guard.OnDefaultChanged(DataFlow.Render);
        guard.OnDefaultChanged(DataFlow.Render);
        polling.VerifyOrPin(original);
        Check(!guard.IsSafe && guard.Reason == Fault.DefaultRenderChanged,
            "Transient A-B-A escaped guard.");
        try { guard.RequireSafe(); throw new Exception("Unsafe retry allowed."); }
        catch (DefaultRenderRouteChangedException) { }
        using var hotplug = new RouteContinuityGuard("virtual", "physical");
        hotplug.OnDeviceState("physical", DeviceState.Unplugged);
        hotplug.OnDeviceState("physical", DeviceState.Active);
        Check(hotplug.Reason == Fault.SelectedDeviceChanged, "Hotplug escaped latch.");
        using var removed = new RouteContinuityGuard("virtual", "physical");
        removed.OnDeviceChanged("virtual");
        Check(!removed.IsSafe, "Selected removal accepted.");
        foreach (var (key, pid) in new[] { (DeviceFormat, 0), (OemFormat, 3), (EndpointProperties, 3) })
        {
            using var format = new RouteContinuityGuard("virtual", "physical");
            format.OnProperty("physical", key, pid);
            Check(format.Reason == Fault.SelectedFormatChanged, "Format event escaped latch.");
        }
        using var missedNotification = new RouteContinuityGuard("virtual", "physical");
        var stereo = NAudio.Wave.WaveFormat.CreateIeeeFloatWaveFormat(48000, 2);
        var epoch = new RouteFormatEpoch(stereo, stereo);
        missedNotification.CheckFormat(epoch, stereo, stereo);
        try
        {
            missedNotification.CheckFormat(epoch, stereo,
                NAudio.Wave.WaveFormat.CreateIeeeFloatWaveFormat(44100, 2));
            throw new Exception("Polled format drift allowed reconnect.");
        }
        catch (DefaultRenderRouteChangedException) { }
        Check(missedNotification.Reason == Fault.SelectedFormatChanged,
            "Polled format drift did not invalidate continuity.");
        using var racing = new RouteContinuityGuard("virtual", "physical");
        Parallel.Invoke(() => racing.OnDefaultChanged(DataFlow.Render),
            () => racing.OnDeviceChanged("virtual"),
            () => racing.OnProperty("physical", DeviceFormat, 0));
        var first = racing.Reason;
        racing.OnDeviceState("physical", DeviceState.Active);
        Check(first != Fault.None && racing.Reason == first, "Concurrent first-fault latch lost.");
        using var valid = new RouteContinuityGuard("virtual", "physical");
        var gate = new RoutePcmGate(valid);
        Check(gate.IsOpen, "New attempt not open.");
        gate.Close();
        Check(!gate.IsOpen && valid.IsSafe, "Local stop incorrectly altered route epoch.");
        var next = new RoutePcmGate(valid);
        valid.OnDefaultChanged(DataFlow.Render);
        Check(!next.IsOpen, "Route invalidation did not close next attempt.");
        Console.WriteLine("PASS: event-driven route continuity, transient A-B-A, hotplug/format and concurrent first-fault latch.");
    }
}

// Already handed-off hardware buffers cannot be recalled.
internal sealed class RoutePcmGate(RouteContinuityGuard continuity)
{
    private int _closed;
    internal bool IsOpen => Volatile.Read(ref _closed) == 0 && continuity.IsSafe;
    internal void Close() => Interlocked.Exchange(ref _closed, 1);
}
