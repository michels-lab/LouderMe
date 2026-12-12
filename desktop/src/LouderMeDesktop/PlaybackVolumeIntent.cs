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
        // Do not start a fresh route or invoke a refresh from disposal.
        _pointerActive = false;
        base.OnHandleDestroyed(e);
    }
}
