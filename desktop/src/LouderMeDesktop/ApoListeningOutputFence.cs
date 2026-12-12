using NAudio.CoreAudioApi;
using LouderMeAudioBridge;

namespace LouderMeDesktop;

// Stable APO listening evidence must distinguish attenuation from a user
// changing device volume/mute. Keep the existing route epoch and one owned
// endpoint-volume subscription for the complete consent/test/answer interval.
// Never change volume, mute, defaults, start playback or capture audio here.
internal sealed class ApoListeningOutputFence : IDisposable
{
    private readonly MMDevice _output;
    private readonly AudioEndpointVolume _volume;
    private readonly string _id;
    private readonly Func<bool> _routeCurrent;
    private readonly DirectPhysicalRouteFence.EventLatch _events;
    private readonly float _baseline;
    private bool _disposed;

    // Ownership transfers only after successful construction. The caller
    // disposes the MMDevice if subscription or preflight fails.
    internal ApoListeningOutputFence(MMDevice output, string id, Func<bool> routeCurrent)
    {
        _output = output;
        _id = id;
        _routeCurrent = routeCurrent;
        _events = new DirectPhysicalRouteFence.EventLatch(id);
        _volume = output.AudioEndpointVolume;
        bool attached = false;
        try
        {
            // Subscribe BEFORE reading the reference level. Even A->B->A
            // volume changes between sampled snapshots remain invalid.
            _volume.OnVolumeNotification += OnVolumeNotification;
            attached = true;
            _baseline = _volume.MasterVolumeLevelScalar;
            Verify();
        }
        catch
        {
            if (attached) _volume.OnVolumeNotification -= OnVolumeNotification;
            throw;
        }
    }

    internal string Name => _output.FriendlyName;
    private void OnVolumeNotification(AudioVolumeNotificationData _) => _events.VolumeChanged();

    internal void Verify()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _events.RequireSafe();
        if (!_routeCurrent())
            throw new IOException("Playback output changed during listening test.");
        // This uses the shared baseline comparison, but stable APO does
        // not require the native laboratory driver's PnP classification.
        RequireComparable(_id, _baseline, _output.ID,
            _volume.MasterVolumeLevelScalar, _volume.Mute, _output.State == DeviceState.Active);
        if (!_routeCurrent())
            throw new IOException("Playback output changed while reading listening level.");
        _events.RequireSafe();
    }

    private static void RequireComparable(string id, float baseline, string actualId,
        float actual, bool muted, bool active) =>
        DirectPhysicalRouteFence.RequireSnapshot(id, baseline, actualId, actual, muted, active,
            virtualOutput: false);

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        try { _volume.OnVolumeNotification -= OnVolumeNotification; }
        finally { _output.Dispose(); }
    }

    internal static void RunSelfTests()
    {
        static void Reject(Action action)
        {
            try { action(); }
            catch (IOException) { return; }
            throw new InvalidOperationException("Unsafe APO listening level was accepted.");
        }
        RequireComparable("A", .2f, "A", .2f, false, true);
        Reject(() => RequireComparable("A", .2f, "B", .2f, false, true));
        Reject(() => RequireComparable("A", .2f, "A", .4f, false, true));
        Reject(() => RequireComparable("A", .2f, "A", .2f, true, true));
        Reject(() => RequireComparable("A", .2f, "A", .2f, false, false));
        Reject(() => RequireComparable("A", 0f, "A", 0f, false, true));
        Reject(() => RequireComparable("A", float.NaN, "A", .2f, false, true));
        // Same scalar at every poll cannot hide a volume/mute round trip.
        var latch = new DirectPhysicalRouteFence.EventLatch("A");
        latch.RequireSafe();
        latch.VolumeChanged();
        latch.VolumeChanged();
        RequireComparable("A", .2f, "A", .2f, false, true);
        Reject(latch.RequireSafe);
        Console.WriteLine("PASS: APO listening uses an unchanged nonmuted endpoint level and rejects notification-latched volume/mute ABA.");
    }
}
