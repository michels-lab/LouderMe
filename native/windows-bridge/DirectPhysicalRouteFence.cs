using NAudio.CoreAudioApi;

namespace LouderMeAudioBridge;

/// <summary>
/// Shared event + sampled identity fence for explicitly selected direct lab
/// output. Never changes a device, volume, mute or Windows defaults.
/// A notification latches until this test is disposed; the independent
/// snapshot check covers missed notifications. Neither proves acoustic SPL.
/// </summary>
internal sealed class DirectPhysicalRouteFence : IDisposable
{
    internal sealed class EventLatch(string id)
    {
        internal enum Fault { None, EndpointChanged, DefaultRenderChanged, FormatChanged, VolumeChanged }
        private int _fault;
        internal Fault Reason => (Fault)Volatile.Read(ref _fault);
        private void Mark(Fault value) => Interlocked.CompareExchange(ref _fault, (int)value, 0);
        private bool Selected(string? candidate) => string.Equals(candidate, id, StringComparison.Ordinal);
        internal void EndpointChanged(string? candidate)
        { if (Selected(candidate)) Mark(Fault.EndpointChanged); }
        internal void DefaultChanged(DataFlow flow)
        { if (flow != DataFlow.Capture) Mark(Fault.DefaultRenderChanged); }
        internal void PropertyChanged(string? candidate, Guid formatId, int propertyId)
        {
            if (Selected(candidate) && RouteContinuityGuard.IsFormatProperty(formatId, propertyId))
                Mark(Fault.FormatChanged);
        }
        // Even a volume round trip or per-channel volume change invalidates
        // comparability. This test never generates its own volume writes.
        internal void VolumeChanged() => Mark(Fault.VolumeChanged);
        internal void RequireSafe()
        {
            if (Reason != Fault.None)
                throw new IOException("Direct audio route changed (" + Reason + "); start a fresh test.");
        }
    }

    private readonly EventLatch _events;
    private readonly MMDeviceEnumerator _enumerator;
    private readonly MMDeviceNotificationClient _notifications;
    private readonly AudioEndpointVolume _endpointVolume;
    private int _disposed;
    private readonly MMDevice _output;
    private readonly string _id;
    private readonly float _volume;
    private readonly RouteFormatEpoch _epoch;
    private readonly OwnedVirtualEndpoint.Identity _identity;

    internal DirectPhysicalRouteFence(MMDevice output)
    {
        ArgumentNullException.ThrowIfNull(output);
        _output = output;
        _id = output.ID;
        _events = new EventLatch(_id);
        _endpointVolume = output.AudioEndpointVolume; // owned by MMDevice
        _enumerator = new MMDeviceEnumerator();
        MMDeviceNotificationClient? notifications = null;
        bool volumeAttached = false;
        try
        {
            // Subscribe BEFORE taking baseline identity/volume/format.
            // Callbacks only latch an integer, never call COM or stop playback.
            notifications = _enumerator.CreateNotificationClient(useSynchronizationContext: false);
            notifications.DeviceAdded += (_, e) => _events.EndpointChanged(e.DeviceId);
            notifications.DeviceRemoved += (_, e) => _events.EndpointChanged(e.DeviceId);
            notifications.DeviceStateChanged += (_, e) => _events.EndpointChanged(e.DeviceId);
            notifications.DefaultDeviceChanged += (_, e) => _events.DefaultChanged(e.Flow);
            notifications.PropertyValueChanged += (_, e) =>
                _events.PropertyChanged(e.DeviceId, e.PropertyKey.formatId, e.PropertyKey.propertyId);
            _endpointVolume.OnVolumeNotification += OnVolumeNotification;
            volumeAttached = true;
            _notifications = notifications;
            _identity = OwnedVirtualEndpoint.RequireOutput(output);
            _volume = _endpointVolume.MasterVolumeLevelScalar;
            var mix = EndpointMixFormat.Read(output);
            _epoch = new RouteFormatEpoch(mix, mix);
            Verify();
        }
        catch
        {
            try { if (volumeAttached) _endpointVolume.OnVolumeNotification -= OnVolumeNotification; }
            finally
            {
                try { notifications?.Dispose(); }
                finally { _enumerator.Dispose(); }
            }
            throw;
        }
    }

    internal static void RequireSnapshot(string expectedId, float expectedVolume,
        string actualId, float actualVolume, bool muted, bool active, bool virtualOutput)
    {
        if (string.IsNullOrWhiteSpace(expectedId) ||
            !string.Equals(expectedId, actualId, StringComparison.Ordinal) ||
            !active || virtualOutput)
            throw new IOException("Selected physical endpoint changed or is unavailable.");
        if (muted || !float.IsFinite(expectedVolume) || expectedVolume <= 0 || expectedVolume > 1 ||
            !float.IsFinite(actualVolume) || actualVolume <= 0 || actualVolume > 1 ||
            Math.Abs(actualVolume - expectedVolume) > 0.00001f)
            throw new IOException("Selected physical endpoint volume/mute changed or is invalid.");
    }

    private void OnVolumeNotification(AudioVolumeNotificationData _) => _events.VolumeChanged();

    internal void Verify()
    {
        if (Volatile.Read(ref _disposed) != 0)
            throw new ObjectDisposedException(nameof(DirectPhysicalRouteFence));
        _events.RequireSafe();
        OwnedVirtualEndpoint.RequireSameOutput(_output, _identity);
        RequireSnapshot(_id, _volume, _output.ID,
            _endpointVolume.MasterVolumeLevelScalar,
            _endpointVolume.Mute, _output.State == DeviceState.Active,
            _output.FriendlyName.Contains("LouderMe Virtual", StringComparison.OrdinalIgnoreCase));
        var mix = EndpointMixFormat.Read(_output);
        _epoch.EnsureUnchanged(mix, mix);
        _events.RequireSafe(); // catch notifications during the snapshot
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0) return;
        try { _endpointVolume.OnVolumeNotification -= OnVolumeNotification; }
        finally
        {
            try { _notifications.Dispose(); }
            finally { _enumerator.Dispose(); }
        }
    }

    internal static void BetweenPhases(CancellationToken token, Action verifyRoute,
        int milliseconds = 500)
    {
        token.ThrowIfCancellationRequested();
        if (token.WaitHandle.WaitOne(milliseconds))
            token.ThrowIfCancellationRequested();
        verifyRoute();
        token.ThrowIfCancellationRequested();
    }

    internal static void RunSelfTests()
    {
        RequireSnapshot("selected", 0.25f, "selected", 0.25f, false, true, false);
        foreach (var (id, volume, muted, active, virtualOutput) in new[] {
            ("other", 0.25f, false, true, false),
            ("SELECTED", 0.25f, false, true, false),
            ("selected", 0.4f, false, true, false),
            ("selected", 0.25f, true, true, false),
            ("selected", 0.25f, false, false, false),
            ("selected", 0.25f, false, true, true),
            ("selected", float.NaN, false, true, false),
            ("selected", 0f, false, true, false),
            ("selected", 1.1f, false, true, false)
        })
        {
            try { RequireSnapshot("selected", 0.25f, id, volume, muted, active, virtualOutput); }
            catch (IOException) { continue; }
            throw new InvalidOperationException("Unsafe or changed route snapshot accepted.");
        }
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        bool called = false;
        try
        {
            BetweenPhases(cancelled.Token, () => called = true, 0);
            throw new InvalidOperationException("Cancelled comparison advanced to next phase.");
        }
        catch (OperationCanceledException) { }
        if (called) throw new InvalidOperationException("Cancelled phase accessed route.");
        using var duringCheck = new CancellationTokenSource();
        try
        {
            BetweenPhases(duringCheck.Token, () => duringCheck.Cancel(), 0);
            throw new InvalidOperationException("Cancellation at route check was lost.");
        }
        catch (OperationCanceledException) { }
        BetweenPhases(CancellationToken.None, () => called = true, 0);
        if (!called) throw new InvalidOperationException("Normal pause omitted route verification.");
        var benign = new EventLatch("selected");
        var deviceFormat = new Guid("f19f064d-082c-4e27-bc73-6882a1bb8e4c");
        benign.DefaultChanged(DataFlow.Capture);
        benign.EndpointChanged("different");
        benign.PropertyChanged("different", deviceFormat, 0);
        benign.PropertyChanged("selected", deviceFormat, 9);
        benign.RequireSafe();
        // A->B->A can have identical before/after snapshots, yet the
        // notification epoch must reject it even after the return to A.
        RequireSnapshot("selected", .25f, "selected", .25f, false, true, false);
        foreach (var (notify, expected) in new (Action<EventLatch>, EventLatch.Fault)[] {
            (x => { x.VolumeChanged(); x.VolumeChanged(); }, EventLatch.Fault.VolumeChanged),
            (x => { x.EndpointChanged("selected"); x.EndpointChanged("selected"); }, EventLatch.Fault.EndpointChanged),
            (x => { x.DefaultChanged(DataFlow.Render); x.DefaultChanged(DataFlow.Render); }, EventLatch.Fault.DefaultRenderChanged),
            (x => x.PropertyChanged("selected", deviceFormat, 0), EventLatch.Fault.FormatChanged)
        })
        {
            var latch = new EventLatch("selected");
            notify(latch);
            RequireSnapshot("selected", .25f, "selected", .25f, false, true, false);
            if (latch.Reason != expected)
                throw new InvalidOperationException("Direct route round-trip escaped event latch.");
            try { latch.RequireSafe(); }
            catch (IOException) { continue; }
            throw new InvalidOperationException("Invalidated direct route was accepted.");
        }
        var racing = new EventLatch("selected");
        Parallel.Invoke(() => racing.VolumeChanged(), () => racing.EndpointChanged("selected"),
            () => racing.DefaultChanged(DataFlow.Render));
        var first = racing.Reason;
        racing.PropertyChanged("selected", deviceFormat, 0);
        if (first == EventLatch.Fault.None || racing.Reason != first)
            throw new InvalidOperationException("Concurrent direct route lost first fault.");
        Console.WriteLine("PASS: shared direct lab event and snapshot fence, volume/mute/default/hotplug/format round trips, cancellation and first-fault latch; no hardware.");
    }
}
