using System.Diagnostics;
using NAudio.Wave;

namespace LouderMeAudioBridge;

/// <summary>
/// Recovery budgets are based on a rolling window, not a tumbling interval
/// or just consecutive failures. Sporadic successful writes must not mask
/// sustained loss. Only the transport owner mutates this policy.
/// </summary>
internal sealed class AudioQueueRecovery
{
    internal enum Action { DropNewest, FlushStaleAndAccept, AbortRoute }
    private long _lastTicks = -1;
    private readonly long[] _losses = new long[6];
    private readonly long[] _resets = new long[2];
    private int _lossCount, _resetCount, _consecutiveOverflows;

    private static void Expire(long[] events, ref int count, long now, long window)
    {
        int remaining = 0;
        for (int i = 0; i < count; i++)
            if (now - events[i] < window) events[remaining++] = events[i];
        count = remaining;
    }

    internal Action OnOverflow(long nowTicks)
    {
        if (nowTicks < 0 || nowTicks < _lastTicks)
            throw new ArgumentOutOfRangeException(nameof(nowTicks));
        _lastTicks = nowTicks;
        Expire(_losses, ref _lossCount, nowTicks, 3L * Stopwatch.Frequency);
        // Consecutive losses are a suffix of the rolling loss window.
        // No capture callbacks during silence must not keep a burst alive.
        // The independent 30-second reset budget is deliberately unchanged.
        _consecutiveOverflows = Math.Min(_consecutiveOverflows, _lossCount);
        Expire(_resets, ref _resetCount, nowTicks, 30L * Stopwatch.Frequency);
        // The sixth loss in three seconds triggers recovery even when every
        // intervening healthy packet reset the consecutive-burst counter.
        if (_lossCount < _losses.Length) _losses[_lossCount++] = nowTicks;
        if (++_consecutiveOverflows < 3 && _lossCount < _losses.Length)
            return Action.DropNewest;
        _consecutiveOverflows = 0;
        _lossCount = 0;
        if (_resetCount == _resets.Length) return Action.AbortRoute;
        _resets[_resetCount++] = nowTicks;
        return Action.FlushStaleAndAccept;
    }

    internal void OnHealthyWrite() => _consecutiveOverflows = 0;

    public static void RunSelfTests()
    {
        static void Check(bool ok, string message)
        { if (!ok) throw new InvalidOperationException(message); }
        long t = Stopwatch.Frequency;
        var policy = new AudioQueueRecovery();
        Check(policy.OnOverflow(t) == Action.DropNewest &&
            policy.OnOverflow(t) == Action.DropNewest &&
            policy.OnOverflow(t) == Action.FlushStaleAndAccept, "Burst recovery failed.");
        policy.OnHealthyWrite();
        Check(policy.OnOverflow(t * 29) == Action.DropNewest &&
            policy.OnOverflow(t * 29) == Action.DropNewest &&
            policy.OnOverflow(t * 29) == Action.FlushStaleAndAccept, "Second bounded reset failed.");
        Check(policy.OnOverflow(t * 30) == Action.DropNewest &&
            policy.OnOverflow(t * 30) == Action.DropNewest &&
            policy.OnOverflow(t * 30) == Action.AbortRoute, "Rolling reset limit was bypassed.");
        Check(policy.OnOverflow(t * 31) == Action.DropNewest, "Expired recovery budget not released.");
        var intermittent = new AudioQueueRecovery();
        for (int i = 0; i < 6; i++)
        {
            Check(intermittent.OnOverflow(t + i * t / 4) ==
                (i == 5 ? Action.FlushStaleAndAccept : Action.DropNewest), "Intermittent loss escaped recovery.");
            intermittent.OnHealthyWrite();
        }
        var spaced = new AudioQueueRecovery();
        for (int i = 0; i < 12; i++)
            Check(spaced.OnOverflow((1L + i * 4L) * t) == Action.DropNewest,
                "Isolated overflow after inactivity was treated as sustained loss.");
        var sliding = new AudioQueueRecovery();
        Check(sliding.OnOverflow(t) == Action.DropNewest &&
            sliding.OnOverflow(3 * t) == Action.DropNewest &&
            sliding.OnOverflow(5 * t) == Action.DropNewest &&
            sliding.OnOverflow(5 * t) == Action.FlushStaleAndAccept,
            "Consecutive count did not expire at the rolling window boundary.");
        bool backward = false;
        try { intermittent.OnOverflow(t); }
        catch (ArgumentOutOfRangeException) { backward = true; }
        Check(backward, "Backward overflow clock accepted.");
        MonitoredRenderBuffer.RunSelfTests();
        Console.WriteLine("PASS: bounded queue flush, inactive overflow epoch expiry, exact payload counting, concurrent flush/write and PCM shutdown gate.");
    }
}

/// <summary>
/// One owner for the bounded PCM ring and every output counter. The short
/// critical section contains only memory copies, gate reads and accounting:
/// no COM, DSP, I/O, allocation, waits or user callback on the live path.
/// A completed snapshot is coherent even while capture and render run.
/// Bytes already handed to WASAPI cannot be recalled.
/// </summary>
internal sealed class MonitoredRenderBuffer : IWaveProvider
{
    internal enum Admission { Accepted, Dropped, Closed }
    internal readonly record struct Snapshot(long Enqueued, long Submitted, long Suppressed,
        long Retained, long Flushed, long Resets, long Overflows, long Starved,
        long SubmittedControlId);
    private readonly object _gate = new();
    private readonly byte[] _ring;
    // Preallocated frame tags follow the PCM ring under the same lock.
    private readonly long[] _controlIds;
    private long _submittedControlId;
    private readonly Func<bool>? _canRender;
    private readonly AudioQueueRecovery _recovery = new();
    private int _read, _write, _count;
    private long _enqueued, _submitted, _suppressed, _flushed, _resets, _overflows, _starved;

    internal MonitoredRenderBuffer(WaveFormat format, TimeSpan duration, Func<bool>? canRender = null)
    {
        WaveFormat = format ?? throw new ArgumentNullException(nameof(format));
        if (format.BlockAlign <= 0 || format.SampleRate <= 0 ||
            duration <= TimeSpan.Zero || duration > TimeSpan.FromSeconds(1))
            throw new ArgumentOutOfRangeException(nameof(duration));
        int frames = checked((int)Math.Ceiling(format.SampleRate * duration.TotalSeconds));
        _ring = new byte[checked(frames * format.BlockAlign)];
        _controlIds = new long[frames];
        _canRender = canRender;
    }

    public WaveFormat WaveFormat { get; }
    internal Snapshot Observe()
    {
        lock (_gate)
            return new(_enqueued, _submitted, _suppressed, _count / WaveFormat.BlockAlign,
                _flushed, _resets, _overflows, _starved, _submittedControlId);
    }
    private bool Open => _canRender?.Invoke() != false;

    internal Admission Enqueue(ReadOnlySpan<byte> data, long nowTicks, long controlId = 0)
    {
        if (controlId < 0) throw new ArgumentOutOfRangeException(nameof(controlId));
        if (data.Length == 0 || data.Length % WaveFormat.BlockAlign != 0 ||
            data.Length > _ring.Length)
            throw new InvalidDataException("Invalid or oversized output PCM packet.");
        lock (_gate)
        {
            if (!Open) return Admission.Closed;
            if (data.Length > _ring.Length - _count)
            {
                _overflows++;
                switch (_recovery.OnOverflow(nowTicks))
                {
                    case AudioQueueRecovery.Action.DropNewest: return Admission.Dropped;
                    case AudioQueueRecovery.Action.AbortRoute:
                        throw new AudioRouteRecoverableException("Output queue overflow persisted despite bounded resets.");
                    case AudioQueueRecovery.Action.FlushStaleAndAccept:
                        // Actual removed frames, counted at the same boundary
                        // as render reads. No external ClearBuffer or estimate.
                        _flushed += _count / WaveFormat.BlockAlign;
                        _read = _write = _count = 0;
                        _resets++;
                        break;
                }
            }
            if (!Open) return Admission.Closed;
            int first = Math.Min(data.Length, _ring.Length - _write);
            data[..first].CopyTo(_ring.AsSpan(_write, first));
            data[first..].CopyTo(_ring);
            int align = WaveFormat.BlockAlign;
            _controlIds.AsSpan(_write / align, first / align).Fill(controlId);
            _controlIds.AsSpan(0, (data.Length - first) / align).Fill(controlId);
            _write = (_write + data.Length) % _ring.Length;
            _count += data.Length;
            _enqueued += data.Length / WaveFormat.BlockAlign;
            _recovery.OnHealthyWrite();
            return Admission.Accepted;
        }
    }

    public int Read(byte[] data, int offset, int count) => Read(data.AsSpan(offset, count));

    public int Read(Span<byte> data)
    {
        if (data.Length % WaveFormat.BlockAlign != 0)
            throw new ArgumentException("Render request contains a partial PCM frame.");
        lock (_gate)
        {
            if (!Open) { data.Clear(); return data.Length; }
            int read = Math.Min(data.Length, _count);
            int first = Math.Min(read, _ring.Length - _read);
            _ring.AsSpan(_read, first).CopyTo(data);
            _ring.AsSpan(0, read - first).CopyTo(data[first..]);
            int align = WaveFormat.BlockAlign;
            int tagStart = _read / align;
            int firstFrames = first / align;
            int wrappedFrames = (read - first) / align;
            _read = (_read + read) % _ring.Length;
            _count -= read;
            if (!Open)
            {
                _suppressed += read / WaveFormat.BlockAlign;
                data.Clear();
                return data.Length;
            }
            // Only actual payload submitted by the render reader advances
            // control confirmation. Flushes, suppression and padding do not.
            foreach (long id in _controlIds.AsSpan(tagStart, firstFrames))
                _submittedControlId = Math.Max(_submittedControlId, id);
            foreach (long id in _controlIds.AsSpan(0, wrappedFrames))
                _submittedControlId = Math.Max(_submittedControlId, id);
            _submitted += read / WaveFormat.BlockAlign;
            if (read < data.Length) { data[read..].Clear(); _starved++; }
            return data.Length;
        }
    }

    internal static void RunSelfTests()
    {
        static void Check(bool ok, string message)
        { if (!ok) throw new InvalidOperationException(message); }
        var f = WaveFormat.CreateIeeeFloatWaveFormat(48000, 2);
        int align = f.BlockAlign;
        var queue = new MonitoredRenderBuffer(f, TimeSpan.FromMilliseconds(1));
        byte[] input = new byte[align * 30], read = new byte[align * 40];
        Array.Fill(input, (byte)0x55);
        long t = Stopwatch.Frequency;
        Check(queue.Read(read, 0, read.Length) == read.Length &&
            queue.Observe().Starved == 1 && read.All(x => x == 0), "Idle padding failed.");
        Check(queue.Enqueue(input, t) == Admission.Accepted, "First packet rejected.");
        queue.Read(read.AsSpan(0, align * 20));
        Check(queue.Enqueue(input, t) == Admission.Accepted, "Wrapped write rejected.");
        queue.Read(read.AsSpan());
        Check(read.All(x => x == 0x55), "Wrapped ring corrupted payload.");
        var snap = queue.Observe();
        Check(snap.Enqueued == 60 && snap.Submitted == 60 && snap.Retained == 0, "Wrap accounting failed.");
        queue.Enqueue(input, t);
        Check(queue.Enqueue(input, t) == Admission.Dropped &&
            queue.Enqueue(input, t) == Admission.Dropped &&
            queue.Enqueue(input, t) == Admission.Accepted, "Bounded queue recovery failed.");
        snap = queue.Observe();
        Check(snap.Flushed == 30 && snap.Retained == 30 && snap.Resets == 1 && snap.Overflows == 3,
            "Flush accounting is not exact.");
        Check(PcmTransportReceipt.Validate(snap.Enqueued, snap.Submitted, snap.Suppressed,
            snap.Retained, snap.Flushed, snap.Resets).Flushed == 30, "Flush receipt failed.");
        var spacedQueue = new MonitoredRenderBuffer(f, TimeSpan.FromMilliseconds(1));
        spacedQueue.Enqueue(input, t);
        var distinct = new byte[input.Length]; Array.Fill(distinct, (byte)0x66);
        for (int i = 1; i <= 8; i++)
            Check(spacedQueue.Enqueue(distinct, (1L + i * 4L) * t) == Admission.Dropped,
                "Isolated losses flushed owned payload across inactive gaps.");
        spacedQueue.Read(read.AsSpan(0, input.Length));
        var spacedSnap = spacedQueue.Observe();
        Check(read.AsSpan(0, input.Length).SequenceEqual(input) &&
            spacedSnap.Resets == 0 && spacedSnap.Flushed == 0 &&
            spacedSnap.Overflows == 8 && spacedSnap.Submitted == 30,
            "Separated loss epoch corrupted ring or accounting.");
        PcmTransportReceipt.Validate(spacedSnap.Enqueued, spacedSnap.Submitted,
            spacedSnap.Suppressed, spacedSnap.Retained, spacedSnap.Flushed, spacedSnap.Resets);
        bool open = true;
        var closed = new MonitoredRenderBuffer(f, TimeSpan.FromMilliseconds(1), () => open);
        closed.Enqueue(input, t); open = false;
        Array.Fill(read, (byte)0x77); closed.Read(read.AsSpan());
        Check(read.All(x => x == 0) && closed.Observe().Retained == 30 &&
            closed.Enqueue(input, t) == Admission.Closed, "Closed gate admitted or emitted PCM.");
        int checks = 0;
        var raced = new MonitoredRenderBuffer(f, TimeSpan.FromMilliseconds(1), () => ++checks <= 3);
        raced.Enqueue(input, t); raced.Read(read.AsSpan());
        Check(read.All(x => x == 0) && raced.Observe().Suppressed == 30 &&
            raced.Observe().Submitted == 0, "Gate closure during read leaked PCM.");

        // Command tags must follow real FIFO payload, not queue admission.
        var tagged = new MonitoredRenderBuffer(f, TimeSpan.FromMilliseconds(1));
        tagged.Enqueue(input, t, 11);
        Check(tagged.Observe().SubmittedControlId == 0, "Admission forged render receipt.");
        tagged.Read(read.AsSpan(0, 20 * align));
        Check(tagged.Observe().SubmittedControlId == 11, "Real payload lost command ID.");
        tagged.Enqueue(input, t, 12);
        tagged.Read(read.AsSpan(0, 10 * align));
        Check(tagged.Observe().SubmittedControlId == 11, "Old PCM acknowledged newer command.");
        tagged.Read(read.AsSpan(0, align));
        Check(tagged.Observe().SubmittedControlId == 12, "Partial read lost new command.");
        tagged.Read(read.AsSpan());
        tagged.Read(read.AsSpan());
        Check(tagged.Observe().SubmittedControlId == 12, "Padding changed command receipt.");
        tagged.Enqueue(input, t, 0);
        tagged.Read(read.AsSpan());
        Check(tagged.Observe().SubmittedControlId == 12, "Legacy packet erased receipt.");

        var flushedTags = new MonitoredRenderBuffer(f, TimeSpan.FromMilliseconds(1));
        flushedTags.Enqueue(input, t, 21);
        Check(flushedTags.Enqueue(input, t, 22) == Admission.Dropped &&
            flushedTags.Enqueue(input, t, 23) == Admission.Dropped &&
            flushedTags.Enqueue(input, t, 24) == Admission.Accepted &&
            flushedTags.Observe().SubmittedControlId == 0,
            "Drop/flush acknowledged unrendered command.");
        flushedTags.Read(read.AsSpan(0, align));
        Check(flushedTags.Observe().SubmittedControlId == 24, "Flush retained stale command tag.");
        flushedTags.Read(read.AsSpan());
        flushedTags.Enqueue(input, t, 0);
        flushedTags.Read(read.AsSpan());
        Check(flushedTags.Observe().SubmittedControlId == 24, "Ring reuse resurrected discarded tag.");

        int tagGate = 0;
        var suppressedTags = new MonitoredRenderBuffer(f, TimeSpan.FromMilliseconds(1), () => ++tagGate <= 3);
        suppressedTags.Enqueue(input, t, 31);
        suppressedTags.Read(read.AsSpan());
        Check(suppressedTags.Observe().SubmittedControlId == 0 &&
            suppressedTags.Observe().Suppressed == 30 && read.All(x => x == 0),
            "Suppressed payload acknowledged a command.");

        // Exercise the actual shared queue with independent producer/reader.
        // Use spaced logical time so a deliberately fast fixture cannot
        // exhaust the production rolling reset budget merely by scheduling.
        var concurrent = new MonitoredRenderBuffer(f, TimeSpan.FromMilliseconds(1));
        using var started = new ManualResetEventSlim(false);
        var producer = Task.Run(() =>
        {
            started.Set();
            for (int i = 0; i < 1000; i++)
                concurrent.Enqueue(input, (1L + i * 31L) * t, i + 1);
        });
        Check(started.Wait(TimeSpan.FromSeconds(10)), "Producer did not start.");
        long observed = 0, lastControl = 0;
        for (int i = 0; i < 1000; i++)
        {
            Array.Fill(read, (byte)0x77);
            concurrent.Read(read.AsSpan());
            observed += read.Count(x => x == 0x55) / align;
            Check(read.All(x => x == 0 || x == 0x55), "Stale bytes escaped ring.");
            var live = concurrent.Observe();
            Check(live.SubmittedControlId >= lastControl && live.SubmittedControlId <= 1000 &&
                (live.Submitted == 0 ? live.SubmittedControlId == 0 : live.SubmittedControlId > 0),
                "Concurrent control receipt escaped actual payload.");
            lastControl = live.SubmittedControlId;
            PcmTransportReceipt.Validate(live.Enqueued, live.Submitted, live.Suppressed,
                live.Retained, live.Flushed, live.Resets);
        }
        Check(producer.Wait(TimeSpan.FromSeconds(10)), "Producer did not finish.");
        snap = concurrent.Observe();
        Check(snap.Submitted == observed, "Concurrent receipt counted silence as payload.");
        PcmTransportReceipt.Validate(snap.Enqueued, snap.Submitted, snap.Suppressed,
            snap.Retained, snap.Flushed, snap.Resets);
        Console.WriteLine("PASS: single PCM ring owner, coherent live snapshots, exact flush/suppression and concurrent accounting.");
    }
}

internal sealed class AudioRouteRecoverableException : IOException
{
    public AudioRouteRecoverableException(string message) : base(message) { }
}
