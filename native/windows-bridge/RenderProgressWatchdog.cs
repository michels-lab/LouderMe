using System.Diagnostics;

namespace LouderMeAudioBridge;

/// <summary>
/// Console-thread-only safety guard for a selected, experimental WASAPI
/// bridge route. A PlaybackState.Playing flag does not prove that queued
/// source PCM continues to reach NAudio's real render callbacks.
/// This guard observes queue occupancy and ACTUAL payload frames handed
/// to WASAPI; it never claims loudspeaker movement or acoustic SPL.
/// </summary>
internal sealed class RenderProgressWatchdog
{
    private const int StallWindowSeconds = 3;
    private long _lastSampleTicks = -1;
    private long _lastEnqueuedFrames;
    private long _lastConsumedFrames;
    private long _stallSinceTicks = -1;
    private long _substantialSinceTicks = -1;
    private long _substantialConsumedBaseline;
    private const int TailStallWindowSeconds = 10;

    /// <summary>
    /// Return true for a substantial queue with less than 10 ms of actual
    /// progress in three seconds, or any nonempty tail with zero progress
    /// for ten seconds. An empty/no-source queue never trips.
    /// Inputs are monotonic cumulative counters except bufferedFrames,
    /// which reflects current queue occupancy and may fall after a flush.
    /// </summary>
    public bool Observe(
        long nowTicks,
        long enqueuedFrames,
        long consumedFrames,
        long bufferedFrames,
        int outputSampleRate)
    {
        if (nowTicks < 0 || enqueuedFrames < 0 || consumedFrames < 0 ||
            bufferedFrames < 0 || outputSampleRate <= 0)
            throw new ArgumentOutOfRangeException(nameof(nowTicks),
                "Render-watchdog inputs must have valid nonnegative counters and sample rate.");

        if (_lastSampleTicks >= 0 &&
            (nowTicks < _lastSampleTicks ||
             enqueuedFrames < _lastEnqueuedFrames ||
             consumedFrames < _lastConsumedFrames))
            throw new InvalidDataException(
                "Render-watchdog clock or PCM counters moved backward.");

        bool payloadAdvanced = consumedFrames > _lastConsumedFrames;
        bool substantialQueue = bufferedFrames >=
            Math.Max(1, outputSampleRate / 20); // 50 ms

        // A nonempty short tail can be stranded forever under the old 50 ms
        // threshold. Use a longer tolerance for it; actual silence with no
        // queued payload never starts the timer.
        if (bufferedFrames == 0 || payloadAdvanced)
            _stallSinceTicks = -1;
        if (bufferedFrames > 0 && _stallSinceTicks < 0)
            _stallSinceTicks = nowTicks;

        // One tiny callback must not indefinitely reset the substantial
        // backlog watchdog. Accumulate meaningful progress across samples.
        if (!substantialQueue)
            _substantialSinceTicks = -1;
        else if (_substantialSinceTicks < 0 ||
                 consumedFrames - _substantialConsumedBaseline >= Math.Max(1, outputSampleRate / 100))
        {
            _substantialSinceTicks = nowTicks;
            _substantialConsumedBaseline = consumedFrames;
        }

        _lastSampleTicks = nowTicks;
        _lastEnqueuedFrames = enqueuedFrames;
        _lastConsumedFrames = consumedFrames;
        return (_substantialSinceTicks >= 0 &&
                nowTicks - _substantialSinceTicks >= StallWindowSeconds * (long)Stopwatch.Frequency) ||
               (_stallSinceTicks >= 0 &&
                nowTicks - _stallSinceTicks >= TailStallWindowSeconds * (long)Stopwatch.Frequency);
    }

    public static void RunSelfTests()
    {
        static long At(double seconds) =>
            (long)Math.Round(seconds * Stopwatch.Frequency);
        static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        var guard = new RenderProgressWatchdog();
        Require(!guard.Observe(At(0), 0, 0, 0, 48000), "No-source startup failed.");
        Require(!guard.Observe(At(20), 0, 0, 0, 48000),
            "Twenty seconds of valid input silence must not trip.");
        Require(!guard.Observe(At(21), 4800, 0, 4800, 48000),
            "Buffered PCM should begin a watchdog window, not abort immediately.");
        Require(!guard.Observe(At(23.75), 4800, 0, 4800, 48000),
            "Renderer stall window must allow short scheduling delays.");
        Require(guard.Observe(At(24.01), 4800, 0, 4800, 48000),
            "PlaybackState.Playing with queued PCM and zero render progress must abort.");
        Require(!guard.Observe(At(24.25), 9600, 4800, 4800, 48000),
            "A genuine payload read must clear the watchdog.");
        Require(!guard.Observe(At(26), 9600, 4800, 4800, 48000),
            "Recovered render should start a new independent stall window.");
        Require(!guard.Observe(At(26.1), 9600, 4800, 0, 48000),
            "A drained queue must cancel the stall window.");
        Require(!guard.Observe(At(100), 9600, 4800, 0, 48000),
            "Idle input after playback must remain safe.");

        var streaming = new RenderProgressWatchdog();
        for (int i = 0; i < 40; ++i)
            Require(!streaming.Observe(At(i * 0.25), (i + 1) * 4800L,
                i * 4800L, 4800, 48000),
                "Healthy continuously consumed audio was incorrectly interrupted.");

        var partial = new RenderProgressWatchdog();
        Require(!partial.Observe(At(0), 2399, 0, 2399, 48000),
            "Small startup buffer incorrectly triggered a failure.");
        Require(!partial.Observe(At(9.99), 2399, 0, 2399, 48000),
            "Short tail needs a longer scheduling tolerance.");
        Require(partial.Observe(At(10), 2399, 0, 2399, 48000),
            "Stranded sub-50-ms PCM tail escaped the watchdog.");
        Require(!partial.Observe(At(11), 2399, 2399, 0, 48000),
            "Draining a short tail must clear the fault window.");

        var trickle = new RenderProgressWatchdog();
        Require(!trickle.Observe(At(0), 4800, 0, 4800, 48000), "Trickle startup failed.");
        Require(!trickle.Observe(At(1), 4801, 1, 4800, 48000), "Premature trickle fault.");
        Require(!trickle.Observe(At(2), 4802, 2, 4800, 48000), "Premature trickle fault.");
        Require(trickle.Observe(At(3), 4803, 3, 4800, 48000),
            "Tiny callbacks masked a sustained render stall.");
        Require(!trickle.Observe(At(3.1), 5280, 480, 4800, 48000),
            "Meaningful cumulative consumption did not reset the watchdog.");

        try
        {
            guard.Observe(At(99), 9600, 4800, 0, 48000);
            throw new InvalidOperationException("Backward time was accepted.");
        }
        catch (InvalidDataException) { }
        try
        {
            guard.Observe(At(101), 9000, 4800, 0, 48000);
            throw new InvalidOperationException("Decreasing enqueue count was accepted.");
        }
        catch (InvalidDataException) { }
        try
        {
            guard.Observe(At(101), 9600, 4799, 0, 48000);
            throw new InvalidOperationException("Decreasing consumed count was accepted.");
        }
        catch (InvalidDataException) { }
        try
        {
            guard.Observe(At(101), 9600, 4800, 0, 0);
            throw new InvalidOperationException("Zero sample rate was accepted.");
        }
        catch (ArgumentOutOfRangeException) { }

        Console.WriteLine(
            "PASS: render-progress watchdog detects frozen physical payload reads, " +
            "accepts idle/short transient queues and healthy render, detects stranded tails and trickle, " +
            "and rejects invalid clock/counter data; device-free only.");
    }
}
