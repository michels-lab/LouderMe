using System.Diagnostics;
using System.Threading;
using NAudio.Wave;

namespace LouderMeAudioBridge;

/// <summary>
/// Bounded queue recovery for an isolated experimental render path.
/// A run of overflows discards stale PCM only twice within 30 seconds;
/// continued overflow fails closed instead of replaying increasingly stale
/// sound, silently overriding a physical device or spinning forever.
/// </summary>
internal sealed class AudioQueueRecovery
{
    internal enum Action { DropNewest, FlushStaleAndAccept, AbortRoute }

    private long _windowStartTicks = -1;
    private int _consecutiveOverflows;
    private int _resetsInWindow;

    public Action OnOverflow(long nowTicks)
    {
        if (nowTicks < 0) throw new ArgumentOutOfRangeException(nameof(nowTicks));
        if (_windowStartTicks < 0 || nowTicks - _windowStartTicks >=
            30L * Stopwatch.Frequency)
        {
            _windowStartTicks = nowTicks;
            _consecutiveOverflows = 0;
            _resetsInWindow = 0;
        }

        if (++_consecutiveOverflows < 3)
            return Action.DropNewest;

        _consecutiveOverflows = 0;
        if (++_resetsInWindow <= 2)
            return Action.FlushStaleAndAccept;
        return Action.AbortRoute;
    }

    public void OnHealthyWrite() => _consecutiveOverflows = 0;

    public static void RunSelfTests()
    {
        var policy = new AudioQueueRecovery();
        long now = Stopwatch.Frequency;
        for (int i = 0; i < 2; i++)
            if (policy.OnOverflow(now) != Action.DropNewest)
                throw new InvalidOperationException("Overflow burst should first drop incoming PCM.");
        if (policy.OnOverflow(now) != Action.FlushStaleAndAccept)
            throw new InvalidOperationException("Three contiguous overflow events must flush stale PCM.");
        policy.OnHealthyWrite();
        if (policy.OnOverflow(now) != Action.DropNewest)
            throw new InvalidOperationException("Healthy writes must reset burst counter.");
        policy.OnOverflow(now);
        if (policy.OnOverflow(now) != Action.FlushStaleAndAccept)
            throw new InvalidOperationException("Second bounded flush was unavailable.");
        policy.OnHealthyWrite();
        if (policy.OnOverflow(now) != Action.DropNewest ||
            policy.OnOverflow(now) != Action.DropNewest ||
            policy.OnOverflow(now) != Action.AbortRoute)
            throw new InvalidOperationException("Persistent overflow must fail closed after two flushes.");
        if (policy.OnOverflow(now + 31L * Stopwatch.Frequency) != Action.DropNewest)
            throw new InvalidOperationException("Recovery window was not reset after 30 seconds.");
        try
        {
            policy.OnOverflow(-1);
            throw new InvalidOperationException("Negative timestamp accepted.");
        }
        catch (ArgumentOutOfRangeException) { }

        var format = WaveFormat.CreateIeeeFloatWaveFormat(48000, 2);
        var queued = new BufferedWaveProvider(
            format, TimeSpan.FromMilliseconds(250))
        {
            ReadFully = false
        };
        var monitor = new MonitoredRenderBuffer(queued);
        byte[] read = new byte[format.BlockAlign * 10];
        if (monitor.Read(read, 0, read.Length) != read.Length ||
            monitor.ReadsWithInsufficientPcm != 1)
            throw new InvalidOperationException("Playback underflow was not observed.");
        byte[] input = new byte[read.Length];
        if (monitor.PayloadFramesRead != 0)
            throw new InvalidOperationException("Zero-padded render read was misreported as actual queued PCM.");
        queued.AddSamples(input, 0, input.Length);
        monitor.Read(read, 0, read.Length);
        if (monitor.ReadsWithInsufficientPcm != 1 || monitor.PayloadFramesRead != 10)
            throw new InvalidOperationException("Fully supplied render read did not consume ten real queued frames.");
        queued.AddSamples(input, 0, format.BlockAlign * 4);
        monitor.Read(read.AsSpan());
        if (monitor.ReadsWithInsufficientPcm != 2 || monitor.PayloadFramesRead != 14)
            throw new InvalidOperationException("Span-based partial read counted silence padding as emitted PCM.");
        monitor.Read(read.AsSpan());
        if (monitor.PayloadFramesRead != 14 || monitor.ReadsWithInsufficientPcm != 3)
            throw new InvalidOperationException("Empty render callback cannot create physical PCM proof.");
        // Race a producer's clear/write with rendering. Each real queued
        // byte is 0x55, so zero padding must never increment payload proof.
        Array.Fill(input, (byte)0x55);
        using var ready = new ManualResetEventSlim(false);
        var producer = Task.Run(() =>
        {
            ready.Set();
            for (int i = 0; i < 1000; ++i)
            {
                queued.ClearBuffer();
                queued.AddSamples(input, 0, input.Length);
            }
        });
        if (!ready.Wait(TimeSpan.FromSeconds(10)))
            throw new InvalidOperationException("Queue race producer did not start.");
        long observedBytes = 0;
        long initialFrames = monitor.PayloadFramesRead;
        for (int i = 0; i < 1000; ++i)
        {
            Array.Fill(read, (byte)0x77);
            if (monitor.Read(read.AsSpan()) != read.Length)
                throw new InvalidOperationException("Render must keep returning padded complete requests.");
            observedBytes += read.Count(value => value == 0x55);
            if (read.Any(value => value != 0 && value != 0x55))
                throw new InvalidOperationException("Stale bytes escaped render padding.");
        }
        if (!producer.Wait(TimeSpan.FromSeconds(10)))
            throw new InvalidOperationException("Queue race producer did not finish.");
        if (monitor.PayloadFramesRead - initialFrames != observedBytes / format.BlockAlign)
            throw new InvalidOperationException("Concurrent flush produced false payload evidence.");
        var fencedQueue = new BufferedWaveProvider(format, TimeSpan.FromMilliseconds(250)) { ReadFully = false };
        fencedQueue.AddSamples(input, 0, input.Length);
        var closed = new MonitoredRenderBuffer(fencedQueue, () => false);
        Array.Fill(read, (byte)0x77);
        closed.Read(read.AsSpan());
        if (read.Any(x => x != 0) || closed.PayloadFramesRead != 0 ||
            fencedQueue.BufferedBytes != input.Length)
            throw new InvalidOperationException("Closed route emitted or consumed stale payload.");
        int checks = 0;
        var raced = new MonitoredRenderBuffer(fencedQueue, () => ++checks == 1);
        raced.Read(read.AsSpan());
        if (read.Any(x => x != 0) || raced.PayloadFramesRead != 0 ||
            raced.SuppressedPayloadFrames != 10 || fencedQueue.BufferedBytes != 0)
            throw new InvalidOperationException("Route change during render leaked PCM or forged payload count.");
        Console.WriteLine("PASS: bounded queue flush, exact payload counting, concurrent flush/write and PCM shutdown gate.");
    }
}

/// <summary>
/// Counts actual queued PCM returned by NAudio before explicit silence
/// padding. A separate BufferedBytes snapshot is racy with ClearBuffer
/// and producer writes, and can falsely certify physical payload.
/// This is not a measured WASAPI hardware underrun or acoustic proof.
/// </summary>
internal sealed class MonitoredRenderBuffer : IWaveProvider
{
    private readonly BufferedWaveProvider _source;
    private long _readsWithInsufficientPcm;
    private long _realPayloadBytesRead;
    private long _suppressedPayloadBytes;
    private readonly Func<bool>? _canRender;

    public MonitoredRenderBuffer(BufferedWaveProvider source, Func<bool>? canRender = null)
    {
        _source = source ?? throw new ArgumentNullException(nameof(source));
        _canRender = canRender;
        // Own padding at this boundary; never count NAudio's padded return.
        _source.ReadFully = false;
    }

    public WaveFormat WaveFormat => _source.WaveFormat;
    public long ReadsWithInsufficientPcm => Interlocked.Read(ref _readsWithInsufficientPcm);
    public long PayloadFramesRead =>
        Interlocked.Read(ref _realPayloadBytesRead) / WaveFormat.BlockAlign;
    public long SuppressedPayloadFrames =>
        Interlocked.Read(ref _suppressedPayloadBytes) / WaveFormat.BlockAlign;

    public int Read(byte[] data, int offset, int count) =>
        Read(data.AsSpan(offset, count));

    // NAudio 3 IWaveProvider also supports Span<byte> reads.
    public int Read(Span<byte> data)
    {
        if (data.Length % WaveFormat.BlockAlign != 0)
            throw new ArgumentException("Render request contains a partial PCM frame.");
        if (_source.ReadFully)
            throw new InvalidOperationException("Only the monitor may pad render underflow.");
        if (_canRender?.Invoke() == false)
        {
            data.Clear();
            return data.Length;
        }
        int read = _source.Read(data);
        if (read < 0 || read > data.Length || read % WaveFormat.BlockAlign != 0)
            throw new InvalidDataException("Invalid unpadded PCM count.");
        if (_canRender?.Invoke() == false)
        {
            Interlocked.Add(ref _suppressedPayloadBytes, read);
            data.Clear();
            return data.Length;
        }
        if (read > 0)
            Interlocked.Add(ref _realPayloadBytesRead, read);
        if (read < data.Length)
        {
            data[read..].Clear();
            Interlocked.Increment(ref _readsWithInsufficientPcm);
        }
        return data.Length;
    }
}

internal sealed class AudioRouteRecoverableException : IOException
{
    public AudioRouteRecoverableException(string message) : base(message) { }
}
