using System.Diagnostics;

namespace LouderMeDesktop;

// The child reports validated telemetry each second, even with silent
// input. A live OS process/open pipe is not proof that its management loop
// is responsive. A missed deadline is sticky; late data cannot re-arm it.
// This clock is independent of the UI message pump and audio callbacks.
internal sealed class NativeRouteHeartbeat
{
    private readonly object _gate = new();
    private readonly Func<long> _clock;
    private readonly long _limit;
    private enum State { Waiting, Live, Expired, Terminal }
    private State _state;
    private long _last;

    internal NativeRouteHeartbeat() : this(Stopwatch.GetTimestamp, 5L * Stopwatch.Frequency) { }
    private NativeRouteHeartbeat(Func<long> clock, long limit)
    {
        _clock = clock;
        _limit = limit;
    }

    internal void Ready()
    {
        lock (_gate)
        {
            if (_state != State.Waiting) throw new InvalidDataException("Invalid native heartbeat start.");
            _last = _clock();
            _state = State.Live;
        }
    }

    private bool CheckLocked(long now)
    {
        if (_state != State.Live) return false;
        if (now < _last || now - _last >= _limit)
        {
            _state = State.Expired;
            return false;
        }
        return true;
    }

    internal bool IsLive
    {
        get { lock (_gate) return CheckLocked(_clock()); }
    }

    internal bool Telemetry()
    {
        lock (_gate)
        {
            long now = _clock();
            if (!CheckLocked(now)) return false;
            _last = now;
            return true;
        }
    }

    internal void Terminal()
    {
        lock (_gate)
        {
            // Preserve an already missed deadline; a terminal receipt is
            // historical queue evidence, not a new live permission.
            if (_state != State.Expired) _state = State.Terminal;
        }
    }

    internal string StopReason
    {
        get
        {
            lock (_gate) return _state == State.Terminal
                ? "Terminal PCM accounting arrived; no live controls remain authorized."
                : "Validated native PCM status stopped arriving; the owned bridge is no longer trusted.";
        }
    }

    internal static void RunSelfTests()
    {
        long ticks = 0;
        var stalled = new NativeRouteHeartbeat(() => ticks, 5000);
        static void Check(bool condition, string error)
        {
            if (!condition) throw new InvalidOperationException(error);
        }
        Check(!stalled.IsLive && !stalled.Telemetry(), "Unstarted route authorized controls.");
        stalled.Ready();
        ticks = 4999;
        Check(stalled.IsLive, "Startup grace was shortened.");
        ticks = 5000;
        Check(!stalled.IsLive && !stalled.Telemetry(), "Open but stalled child retained live permissions.");
        ticks = 5100;
        Check(!stalled.Telemetry() && !stalled.IsLive, "Late telemetry resurrected an expired route.");
        stalled.Terminal();
        Check(!stalled.IsLive && stalled.StopReason.Contains("stopped arriving"), "Terminal resurrected missed heartbeat.");
        ticks = 0;
        var healthy = new NativeRouteHeartbeat(() => ticks, 5000);
        healthy.Ready();
        for (int i = 1; i <= 120; i++)
        {
            ticks = i * 1000;
            Check(healthy.Telemetry() && healthy.IsLive, "Regular zero-PCM telemetry failed liveness.");
        }
        healthy.Terminal();
        Check(!healthy.IsLive && !healthy.Telemetry() && healthy.StopReason.Contains("Terminal"),
            "Finished route still authorized live controls.");
        ticks = 0;
        var late = new NativeRouteHeartbeat(() => ticks, 5000);
        late.Ready();
        ticks = 5001;
        Check(!late.Telemetry(), "Unpolled missed deadline renewed itself.");
        ticks = 100;
        var backward = new NativeRouteHeartbeat(() => ticks, 5000);
        backward.Ready(); ticks = 99;
        Check(!backward.IsLive, "Backward clock re-armed native controls.");
        Console.WriteLine("PASS: independent native session heartbeat rejects open-pipe stalls, late telemetry, terminal controls and clock regression; valid silent-route heartbeat stays live.");
    }
}
