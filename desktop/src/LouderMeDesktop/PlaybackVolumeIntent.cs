namespace LouderMeDesktop;

// UI-thread-only intent. Active is independent of ID validity and native
// capture: a null start or a rejected route cannot fall through to new
// displayed state until the original pointer transaction actually ends.
internal sealed class PlaybackVolumeIntent
{
    private string? _id;
    private long _revision;
    private bool _rejected;
    internal bool Active { get; private set; }
    internal void Begin(string? id, long revision)
    {
        if (Active) return; // nested/native repeated down cannot repin
        Active = true;
        _id = id;
        _revision = revision;
        _rejected = string.IsNullOrWhiteSpace(id) || revision < 0;
    }
    internal void Reject()
    {
        if (Active) _rejected = true;
    }
    internal bool End()
    {
        if (!Active) return false;
        Active = false;
        _id = null;
        _revision = -1;
        _rejected = false;
        return true;
    }
    internal bool TryResolve(string? displayedId, long displayedRevision,
        out string? id, out long revision)
    {
        id = Active ? _id : displayedId;
        revision = Active ? _revision : displayedRevision;
        return !_rejected && !string.IsNullOrWhiteSpace(id) && revision >= 0 &&
            string.Equals(id, displayedId, StringComparison.Ordinal) &&
            revision == displayedRevision;
    }

    internal static void RunSelfTests()
    {
        static void Check(bool ok, string error)
        { if (!ok) throw new InvalidOperationException(error); }
        var intent = new PlaybackVolumeIntent();
        Check(intent.TryResolve("A", 1, out var id, out var revision) && id == "A" && revision == 1,
            "Keyboard edit did not bind to the displayed route.");
        intent.Begin(null, 1);
        Check(!intent.TryResolve("B", 2, out _, out _), "Null pointer intent fell through to new endpoint.");
        intent.Begin("B", 2);
        Check(!intent.TryResolve("B", 2, out _, out _), "Repeated pointer-down repinned rejected gesture.");
        Check(intent.End(), "Null-start gesture was not ended.");
        intent.Begin("A", 3);
        Check(intent.TryResolve("A", 3, out id, out revision) && id == "A" && revision == 3,
            "Original pointer intent lost its route.");
        Check(!intent.TryResolve("B", 4, out _, out _), "Old gesture reached a new output.");
        Check(!intent.TryResolve("A", 5, out _, out _), "ABA output reused old gesture.");
        intent.Reject();
        Check(!intent.TryResolve("A", 3, out _, out _), "Rejected gesture was rearmed before release.");
        Check(intent.End() && !intent.End() && intent.TryResolve("B", 6, out id, out revision) &&
            id == "B" && revision == 6, "New input failed to rebind after release.");
        PlaybackOutputWrite.RunSelfTests();
        Console.WriteLine("PASS: volume intent rejects null starts, nested pointer events, hotplug/ABA and stale generations.");
    }
}

// Win32 TrackBar can send a synchronous scroll/value notification while its
// default window procedure is handling mouse-down. MouseDown event handlers
// are too late to guarantee the intended endpoint was captured first.
// End AFTER processing pointer-up, including nested capture-loss messages.
internal sealed class RouteBoundVolumeTrackBar : TrackBar
{
    private const int WmLeftDown = 0x0201, WmLeftUp = 0x0202, WmLeftDouble = 0x0203,
        WmCaptureChanged = 0x0215, WmCancelMode = 0x001F;
    private bool _pointerActive;
    private int _pointerDispatch;
    internal event Action? PointerGestureStarted;
    internal event Action? PointerGestureEnded;
    internal event Action? PointerGestureAbandoned;

    protected override void WndProc(ref Message m)
    {
        bool down = m.Msg is WmLeftDown or WmLeftDouble;
        bool up = m.Msg == WmLeftUp;
        bool cancel = m.Msg is WmCaptureChanged or WmCancelMode;
        if (down && !_pointerActive)
        {
            _pointerActive = true;
            PointerGestureStarted?.Invoke();
        }
        if (down || up) _pointerDispatch++;
        try { base.WndProc(ref m); }
        finally
        {
            if (down || up) _pointerDispatch--;
            if (_pointerActive && _pointerDispatch == 0 &&
                (up || (cancel && !Capture) || (down && !Capture)))
                FinishPointer();
        }
    }

    private void FinishPointer()
    {
        _pointerActive = false;
        PointerGestureEnded?.Invoke();
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        // Handle recreation or disposal must clear the old intent, but
        // never start a COM refresh from native handle destruction.
        if (_pointerActive)
        {
            _pointerActive = false;
            PointerGestureAbandoned?.Invoke();
        }
        base.OnHandleDestroyed(e);
    }
}

// Same transaction for volume and mute. The device object remains pinned
// by its caller; never retry a write against another endpoint. A changed
// generation means uncertainty, not proof that the OS reverted the call.
internal static class PlaybackOutputWrite
{
    internal static bool TryCommit<T>(Func<bool> stillCurrent, Action write,
        Func<T> read, out T observed)
    {
        observed = default!;
        if (!stillCurrent()) return false;
        write();
        if (!stillCurrent()) return false;
        T actual = read();
        if (!stillCurrent()) return false;
        observed = actual;
        return true;
    }

    internal static void RunSelfTests()
    {
        static void Check(bool ok, string error)
        { if (!ok) throw new InvalidOperationException(error); }
        int writes = 0, reads = 0;
        bool current = true;
        Check(TryCommit(() => current, () => writes++, () => { reads++; return 47; }, out int observed) &&
            observed == 47 && writes == 1 && reads == 1, "Quantized endpoint readback was not returned.");
        current = false;
        Check(!TryCommit(() => current, () => writes++, () => { reads++; return 90; }, out observed) &&
            observed == 0 && writes == 1 && reads == 1, "Stale endpoint intent still wrote a value.");
        current = true;
        Check(!TryCommit(() => current, () => { writes++; current = false; }, () => { reads++; return 90; },
            out observed) && observed == 0 && writes == 2 && reads == 1,
            "Route changed during write but a stale readback was accepted.");
        current = true;
        Check(!TryCommit(() => current, () => writes++, () => { reads++; current = false; return true; },
            out bool muted) && !muted && writes == 3 && reads == 2,
            "Route changed during mute readback but success was reported.");
        current = true;
        Check(TryCommit(() => current, () => writes++, () => { reads++; return false; },
            out muted) && !muted && writes == 4 && reads == 3,
            "Observed unmuted endpoint state was not returned.");
        Console.WriteLine("PASS: endpoint write transaction rejects stale intent, route changes during COM write/read and reports observed values.");
    }
}
