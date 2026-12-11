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
    private long _cohortSinceTicks = -1;
    private long _cohortTargetConsumed;
    private long _lastQueueResets;
    private int _cohortWindowSeconds;
    private const int TailStallWindowSeconds = 10;

    /// <summary>
    /// Follow an entire observed FIFO cohort, not just a nonzero read.
    /// A substantial cohort must be submitted within three seconds, a short
    /// tail within ten. A threshold dip cannot erase its deadline. A real
    /// bounded queue reset explicitly discards the old cohort; a drained
    /// queue starts no timer. No assertion of acoustic playback is made.
    /// </summary>
    public bool Observe(
        long nowTicks,
        long enqueuedFrames,
        long consumedFrames,
        long bufferedFrames,
        int outputSampleRate,
        long queueResets = 0)
    {
        if (nowTicks < 0 || enqueuedFrames < 0 || consumedFrames < 0 ||
            bufferedFrames < 0 || outputSampleRate <= 0 || queueResets < 0 ||
            consumedFrames > enqueuedFrames || bufferedFrames > enqueuedFrames - consumedFrames)
            throw new ArgumentOutOfRangeException(nameof(nowTicks),
                "Render-watchdog inputs must have valid nonnegative counters and sample rate.");

        if (_lastSampleTicks >= 0 &&
            (nowTicks < _lastSampleTicks ||
             enqueuedFrames < _lastEnqueuedFrames ||
             consumedFrames < _lastConsumedFrames ||
             queueResets < _lastQueueResets))
            throw new InvalidDataException(
                "Render-watchdog clock or PCM counters moved backward.");

        bool substantial = bufferedFrames >= Math.Max(1, outputSampleRate / 20);
        if (bufferedFrames == 0)
            _cohortSinceTicks = -1;
        else if (_cohortSinceTicks < 0 || consumedFrames >= _cohortTargetConsumed ||
                 queueResets != _lastQueueResets)
        {
            // This target fits inside the validated enqueued frame count.
            // New writes cannot move the target and microscopic reads do
            // not renew it. After explicit flush, observe the new cohort.
            _cohortSinceTicks = nowTicks;
            _cohortTargetConsumed = consumedFrames + bufferedFrames;
            _cohortWindowSeconds = substantial ? StallWindowSeconds : TailStallWindowSeconds;
        }
        else if (substantial)
            _cohortWindowSeconds = StallWindowSeconds; // latch until actual completion/reset

        _lastSampleTicks = nowTicks;
        _lastEnqueuedFrames = enqueuedFrames;
        _lastConsumedFrames = consumedFrames;
        _lastQueueResets = queueResets;
        return _cohortSinceTicks >= 0 &&
            nowTicks - _cohortSinceTicks >= _cohortWindowSeconds * (long)Stopwatch.Frequency;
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
        Require(trickle.Observe(At(3.1), 5280, 480, 4800, 48000),
            "Ten milliseconds of progress falsely completed the original cohort.");
        Require(!trickle.Observe(At(3.2), 9600, 4800, 4800, 48000),
            "Actual completion of the original cohort did not renew the watchdog.");

        // Same-failure fixtures: continuous tiny reads in a short queue,
        // threshold oscillation, and periodic 10 ms reads that used to
        // renew the substantial timer despite a 100 ms stranded cohort.
        foreach (var (initial, step, oscillate, deadline) in new[] {
            (1200, 1, false, 10), (2400, 1, true, 3), (4800, 160, false, 3)
        })
        {
            var stalled = new RenderProgressWatchdog();
            for (int i = 0; i <= deadline * 4; i++)
                Require(stalled.Observe(At(i * .25), initial + (long)i * step,
                    (long)i * step, initial - (oscillate ? i % 2 : 0), 48000) ==
                    (i == deadline * 4), "FIFO cohort deadline escaped by trickle/threshold jitter.");
        }
        var tiny = new RenderProgressWatchdog();
        for (int i = 0; i < 80; i++)
            Require(!tiny.Observe(At(i * .25), i + 1, i, 1, 48000),
                "Completed one-frame cohorts falsely stalled.");
        var flushed = new RenderProgressWatchdog();
        Require(!flushed.Observe(At(0), 4800, 0, 4800, 48000), "Flush fixture start.");
        Require(!flushed.Observe(At(2.9), 9600, 0, 4800, 48000, 1), "Bounded flush did not start a new cohort.");
        Require(!flushed.Observe(At(5.89), 9600, 0, 4800, 48000, 1), "New cohort timed out early.");
        Require(flushed.Observe(At(5.91), 9600, 0, 4800, 48000, 1), "New cohort escaped its deadline.");
        try
        {
            flushed.Observe(At(6), 9600, 0, 4800, 48000, 0);
            throw new InvalidOperationException("Backward reset count accepted.");
        }
        catch (InvalidDataException) { }
        try
        {
            new RenderProgressWatchdog().Observe(0, 1, 1, 1, 48000);
            throw new InvalidOperationException("Impossible queued accounting accepted.");
        }
        catch (ArgumentOutOfRangeException) { }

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
            "accepts idle/healthy render, detects stranded FIFO cohorts, threshold jitter and trickle, " +
            "tracks explicit queue resets and rejects invalid counters; device-free only.");
    }
}
