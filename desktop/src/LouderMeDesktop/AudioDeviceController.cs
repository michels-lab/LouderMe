using NAudio.CoreAudioApi;

namespace LouderMeDesktop;

internal readonly record struct PlaybackOutputSnapshot(string Id, string Name,
    long Revision, int VolumePercent, bool Muted);

internal sealed class AudioDeviceController : IDisposable
{
    private readonly MMDeviceEnumerator _enumerator = new();
    private MMDevice? _device;
    private long _deviceRevision = -1;
    public long DeviceRevision => _deviceRevision;
    private readonly PlaybackRouteEpoch _route = new();
    private MMDeviceNotificationClient? _notifications;

    public AudioDeviceController()
    {
        try
        {
            var client = _enumerator.CreateNotificationClient(useSynchronizationContext: false);
            _notifications = client;
            client.DefaultDeviceChanged += (_, e) => _route.DefaultChanged(e.Flow);
            client.DeviceStateChanged += (_, e) => _route.EndpointChanged(e.DeviceId);
            client.DeviceAdded += (_, e) => _route.EndpointChanged(e.DeviceId);
            client.DeviceRemoved += (_, e) => _route.EndpointChanged(e.DeviceId);
            client.PropertyValueChanged += (_, e) =>
                _route.PropertyChanged(e.DeviceId, e.PropertyKey.formatId, e.PropertyKey.propertyId);
        }
        catch (Exception ex) when (ex is System.Runtime.InteropServices.COMException or
            InvalidOperationException or NotSupportedException)
        {
            _route.MarkUnavailable();
        }
    }

    public long RouteRevision => _route.Revision;
    public bool RouteMonitoringAvailable => _route.MonitoringAvailable;

    // null: follow the Windows default render output. Non-null: control this
    // EXACT physical output, without changing the system's default device.
    // An unplugged explicit output must never silently fall back to speakers.
    public string? SelectedOutputId
    {
        get => _route.Selection;
        set => _route.Select(value);
    }

    internal IReadOnlyList<PlaybackOutputChoice> DiscoverOutputs()
    {
        var result = new List<PlaybackOutputChoice>();
        foreach (var endpoint in _enumerator.EnumerateAudioEndPoints(
            DataFlow.Render, DeviceState.Active))
        {
            try { result.Add(new PlaybackOutputChoice(endpoint.ID, endpoint.FriendlyName)); }
            finally { endpoint.Dispose(); }
        }
        return result.OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.Id, StringComparer.Ordinal).ToArray();
    }

    public string DeviceName => Device.FriendlyName;
    public string DeviceId => Device.ID;

    // The selected COM endpoint is owned by the UI thread. Read values
    // together and reject the entire snapshot if a notification invalidates
    // the route during either read. Never publish a mixed output/value pair.
    public PlaybackOutputSnapshot ReadSnapshot()
    {
        var device = Device;
        long revision = _deviceRevision;
        string id = device.ID;
        var snapshot = new PlaybackOutputSnapshot(id, device.FriendlyName,
            revision, ReadVolume(device), device.AudioEndpointVolume.Mute);
        if (!IsCurrentSnapshot(snapshot))
            throw new InvalidOperationException("Playback route changed while reading its controls.");
        return snapshot;
    }

    public bool IsCurrentSnapshot(PlaybackOutputSnapshot snapshot) =>
        _device is not null && _deviceRevision == snapshot.Revision &&
        _route.IsCurrent(snapshot.Id, snapshot.Revision, _device.ID);

    private static int ReadVolume(MMDevice device) =>
        Math.Clamp((int)Math.Round(device.AudioEndpointVolume.MasterVolumeLevelScalar * 100d), 0, 100);

    public void Refresh()
    {
        MMDevice? next = null;
        var startingRevision = _route.BeginRefresh();
        string? selected = SelectedOutputId;
        try
        {
            if (selected is null)
                next = _enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            else
            {
                if (DiscoverOutputs().Count(x => string.Equals(x.Id, selected, StringComparison.Ordinal)) != 1)
                    throw new InvalidOperationException(
                        "Selected Windows playback output is unavailable. Select another output or follow Windows default.");
                next = _enumerator.GetDevice(selected);
            }
            if (next is null || next.State != DeviceState.Active ||
                string.IsNullOrWhiteSpace(next.ID) ||
                (selected is not null && !string.Equals(next.ID, selected, StringComparison.Ordinal)))
                throw new InvalidOperationException("Selected playback endpoint disconnected or ambiguous.");
            if (!_route.TryCompleteRefresh(startingRevision, next.ID, out long revision))
                throw new InvalidOperationException("Windows changed the route during endpoint refresh.");

            var old = _device;
            _device = next;
            _deviceRevision = revision;
            next = null; // ownership transferred
            if (old is not null && !ReferenceEquals(old, _device)) old.Dispose();
        }
        catch
        {
            try { next?.Dispose(); }
            finally
            {
                _device?.Dispose();
                _device = null;
                _deviceRevision = -1;
                _route.Observe(null);
            }
            throw;
        }
    }

    // A trackbar click may arrive between device-refresh ticks. Bind each
    // actual write to the exact endpoint identity displayed when the user
    // interacted; a new default device must not inherit a stale slider event.
    public bool VerifyRoute(string? expectedId, long expectedRevision)
    {
        Refresh();
        return _deviceRevision == expectedRevision &&
            _route.Matches(expectedId, expectedRevision, _device!.ID);
    }

    public bool TrySetVolumeForOutput(string? expectedId, long expectedRevision, int percent,
        out int observedPercent)
    {
        observedPercent = 0;
        if (!VerifyRoute(expectedId, expectedRevision)) return false;
        var device = _device!;
        // COM write stays on this exact endpoint. A notification cannot be
        // atomic with the OS call; never transfer the intent to a new device
        // or claim success if the generation changed during the write/read.
        return PlaybackOutputWrite.TryCommit(
            () => _route.Matches(expectedId, expectedRevision, device.ID),
            () => device.AudioEndpointVolume.MasterVolumeLevelScalar = Math.Clamp(percent, 0, 100) / 100f,
            () => ReadVolume(device), out observedPercent);
    }

    public bool TrySetMuteForOutput(string? expectedId, long expectedRevision, bool mute,
        out bool observedMute)
    {
        observedMute = false;
        if (!VerifyRoute(expectedId, expectedRevision)) return false;
        var device = _device!;
        return PlaybackOutputWrite.TryCommit(
            () => _route.Matches(expectedId, expectedRevision, device.ID),
            () => device.AudioEndpointVolume.Mute = mute,
            () => device.AudioEndpointVolume.Mute, out observedMute);
    }

    // Own a separate exact endpoint for the whole user listening test.
    // Refresh() may replace the controller's ordinary slider COM object,
    // but it cannot silently reset this test's notification subscription.
    internal ApoListeningOutputFence AcquireListeningOutput(string id, long revision)
    {
        if (!VerifyRoute(id, revision))
            throw new IOException("Playback route changed before listening consent.");
        var output = _enumerator.GetDevice(id);
        try
        {
            return new ApoListeningOutputFence(output, id,
                () => _route.Matches(id, revision, output.ID));
        }
        catch
        {
            output.Dispose();
            throw;
        }
    }

    private MMDevice Device => _device ?? throw new InvalidOperationException(
        "No active playback output has been refreshed.");

    public void Dispose()
    {
        try { _notifications?.Dispose(); }
        finally
        {
            _device?.Dispose();
            _enumerator.Dispose();
        }
    }
}


/// <summary>
/// Hearing a short -18dB test is user-reported evidence for one exact output.
/// It cannot be carried to speakers, headphones or Bluetooth selected later.
/// </summary>
internal static class OutputRouteEvidencePolicy
{
    public static bool Changed(string? previous, string? current) =>
        !string.IsNullOrWhiteSpace(previous) &&
        !string.Equals(previous, current, StringComparison.Ordinal);

    public static bool SafeToWrite(string? displayedOutputId, string? nowOutputId) =>
        !string.IsNullOrWhiteSpace(displayedOutputId) &&
        string.Equals(displayedOutputId, nowOutputId, StringComparison.Ordinal);

    public static bool SameVerifiedOutput(
        string? probedDevice, string? nowDevice,
        long startingRevision, long nowRevision) =>
        !string.IsNullOrWhiteSpace(probedDevice) &&
        string.Equals(probedDevice, nowDevice, StringComparison.Ordinal) &&
        startingRevision == nowRevision;

    public static void RunSelfTests()
    {
        if (Changed(null, "A") || Changed("A", "A") ||
            !Changed("A", "B") || !Changed("A", null) ||
            !SameVerifiedOutput("A", "A", 1, 1) ||
            SameVerifiedOutput("A", "B", 1, 1) ||
            SameVerifiedOutput("A", "A", 1, 3) ||
            SameVerifiedOutput(null, "A", 1, 1) ||
            !SafeToWrite("A", "A") ||
            SafeToWrite("A", "B") ||
            SafeToWrite(null, "A") ||
            SafeToWrite("", "A") ||
            SafeToWrite("A", null) ||
            SafeToWrite("a", "A"))
            throw new InvalidOperationException(
                "Output change incorrectly retained an old physical listening test.");
        Console.WriteLine(
            "PASS: output identity, unplug, A->B and A->B->A stale-evidence rejection, route-bound user volume writes.");
    }
}
