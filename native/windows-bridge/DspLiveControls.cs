using System.Buffers.Binary;
using System.Globalization;
using System.Threading;

namespace LouderMeAudioBridge;

// Exactly one immutable command is published at a time: UI/console threads
// allocate and validate outside the audio callback. Only the capture callback
// applies DSP setters; no locks, waits, or managed allocations on the reader.
internal sealed class DspControlMailbox
{
    private sealed class Command
    {
        public readonly int Boost;
        public readonly bool EqEnabled;
        public readonly float[] EqDb; // private clone; never exposed to publisher
        public readonly long RequestId;
        public Command(int boost, bool enabled, float[] eqDb, long requestId)
        {
            Boost = boost;
            EqEnabled = enabled;
            EqDb = (float[])eqDb.Clone();
            RequestId = requestId;
        }
    }

    private Command? _pending;
    private long _published;
    private long _applied;
    private long _superseded;
    private long _lastAppliedRequestId; // 0 = legacy untracked command
    // Producer serialization is OFF the capture thread. Each side marks
    // its own accounting transaction; the management reader can sample
    // a coherent stable tuple without ever blocking the audio callback.
    private readonly object _publishGate = new();
    private long _publisherEpoch, _consumerEpoch;
    internal readonly record struct Counters(long Published, long Applied, long Superseded)
    {
        internal long Pending => Published - Applied - Superseded;
    }
    private Counters _lastObserved; // sole management reader
    public long LastAppliedRequestId => Interlocked.Read(ref _lastAppliedRequestId);
    public long Published => Interlocked.Read(ref _published);
    public long Applied => Interlocked.Read(ref _applied);
    public long Superseded => Interlocked.Read(ref _superseded);

    public void Publish(int boost, bool eqEnabled, float[] eqDb, long requestId = 0)
    {
        if (requestId < 0) throw new ArgumentOutOfRangeException(nameof(requestId));
        if (boost is < 100 or > 300 || eqDb is null || eqDb.Length != 7)
            throw new ArgumentException("DSP command needs boost 100–300 and exactly seven EQ values.");
        foreach (var value in eqDb)
            if (!float.IsFinite(value) || value is < -10f or > 10f)
                throw new ArgumentException("DSP EQ must be finite in [-10,+10] dB.");

        var next = new Command(boost, eqEnabled, eqDb, requestId);
        lock (_publishGate)
        {
            Interlocked.Increment(ref _publisherEpoch);
            try
            {
                if (Interlocked.Exchange(ref _pending, next) is not null)
                    Interlocked.Increment(ref _superseded);
                Interlocked.Increment(ref _published);
            }
            finally { Interlocked.Increment(ref _publisherEpoch); }
        }
    }

    // Called ONLY by WASAPI's capture callback; late or superseded commands
    // coalesce naturally. Cross-platform native DSP setters must never be
    // called by a UI thread. No background thread touches the DSP handle.
    public bool ApplyPending(NativeDsp engine)
    {
        // An empty packet does not need to open an accounting transaction.
        if (Volatile.Read(ref _pending) is null) return false;
        Interlocked.Increment(ref _consumerEpoch);
        try
        {
            var command = Interlocked.Exchange(ref _pending, null);
            if (command is null) return false;
            engine.ConfigureBoost(command.Boost);
            engine.ConfigureEqualizer(command.EqEnabled, command.EqDb);
            // This ID tags the processed packet, NOT a completion receipt.
            // Only the render ring may confirm actual submitted payload.
            Interlocked.Exchange(ref _lastAppliedRequestId, command.RequestId);
            Interlocked.Increment(ref _applied);
            return true;
        }
        finally { Interlocked.Increment(ref _consumerEpoch); }
    }

    // Called only by the management thread. If either writer is active,
    // publish the last coherent historical sample, not three unrelated
    // counters that could describe an impossible command history.
    internal Counters Observe()
    {
        for (int retry = 0; retry < 4; retry++)
        {
            long publisher = Interlocked.Read(ref _publisherEpoch);
            long consumer = Interlocked.Read(ref _consumerEpoch);
            if ((publisher & 1) != 0 || (consumer & 1) != 0) continue;
            var sample = new Counters(Published, Applied, Superseded);
            bool pending = Volatile.Read(ref _pending) is not null;
            if (publisher != Interlocked.Read(ref _publisherEpoch) ||
                consumer != Interlocked.Read(ref _consumerEpoch))
                continue;
            if (sample.Published < 0 || sample.Applied < 0 || sample.Superseded < 0 ||
                sample.Applied > sample.Published || sample.Superseded > sample.Published - sample.Applied ||
                sample.Pending != (pending ? 1 : 0))
                throw new InvalidDataException("Native DSP mailbox accounting is inconsistent.");
            _lastObserved = sample;
            return sample;
        }
        return _lastObserved;
    }

    public static void RunSelfTests()
    {
        using var engine = new NativeDsp(48000, 2, 100);
        // Reproduce the original publication gap: the consumer can take
        // the replacement before its producer increments Published.
        // A management read in that interval must not report applied > published.
        var partial = new DspControlMailbox();
        partial.Publish(100, false, new float[7]);
        var before = partial.Observe();
        Interlocked.Increment(ref partial._publisherEpoch);
        try
        {
            Interlocked.Increment(ref partial._applied);
            if (partial.Observe() != before)
                throw new InvalidOperationException("A half-published command tuple escaped.");
            Interlocked.Decrement(ref partial._applied);
        }
        finally { Interlocked.Increment(ref partial._publisherEpoch); }
        Interlocked.Increment(ref partial._consumerEpoch);
        try
        {
            Interlocked.Exchange(ref partial._pending, null);
            if (partial.Observe() != before)
                throw new InvalidOperationException("An in-flight setter escaped coherent accounting.");
            Interlocked.Increment(ref partial._applied);
        }
        finally { Interlocked.Increment(ref partial._consumerEpoch); }
        if (partial.Observe() != new Counters(1, 1, 0))
            throw new InvalidOperationException("Finished command did not advance coherent accounting.");
        var corrupt = new DspControlMailbox();
        Interlocked.Increment(ref corrupt._applied);
        bool inconsistentRejected = false;
        try { _ = corrupt.Observe(); }
        catch (InvalidDataException) { inconsistentRejected = true; }
        if (!inconsistentRejected)
            throw new InvalidOperationException("Impossible stable command history accepted.");
        var queue = new DspControlMailbox();
        var input = new float[7];
        input[4] = 8;
        queue.Publish(150, true, input);
        input[4] = -8; // producer cannot mutate a published command
        if (!queue.ApplyPending(engine) || queue.ApplyPending(engine))
            throw new InvalidOperationException("Control mailbox must consume exactly once.");

        // Actual native C ABI processing confirms boost, in-memory real PCM,
        // and no background-thread calls to NativeDsp.
        var samples = new byte[48000 * 2 * sizeof(float) / 10];
        for (int i = 0; i < samples.Length; i += sizeof(float))
            BinaryPrimitives.WriteSingleLittleEndian(samples.AsSpan(i), .02f);
        engine.Process(samples, samples.Length, 2);
        float last = BinaryPrimitives.ReadSingleLittleEndian(samples.AsSpan(samples.Length - 4));
        if (!float.IsFinite(last) || last <= .02f)
            throw new InvalidOperationException("Native DSP did not apply live gain/EQ command.");

        queue.Publish(100, false, new float[7]);
        if (!queue.ApplyPending(engine))
            throw new InvalidOperationException("Control mailbox failed to disable EQ.");
        // Bypass transition must settle without changing the selected stream.
        for (int i = 0; i < samples.Length; i += sizeof(float))
            BinaryPrimitives.WriteSingleLittleEndian(samples.AsSpan(i), .02f);
        engine.Process(samples, samples.Length, 2);
        last = BinaryPrimitives.ReadSingleLittleEndian(samples.AsSpan(samples.Length - 4));
        if (Math.Abs(last - .02f) > .0001f)
            throw new InvalidOperationException("100% live control did not settle to unity.");

        // The published 300% command must reach the real native DSP, not just the parser.
        queue.Publish(300, false, new float[7]);
        if (!queue.ApplyPending(engine))
            throw new InvalidOperationException("300% native Boost command was not applied.");
        for (int i = 0; i < samples.Length; i += sizeof(float))
            BinaryPrimitives.WriteSingleLittleEndian(samples.AsSpan(i), .02f);
        engine.Process(samples, samples.Length, 2);
        last = BinaryPrimitives.ReadSingleLittleEndian(samples.AsSpan(samples.Length - 4));
        if (Math.Abs(last - .06f) > .005f)
            throw new InvalidOperationException("300% native Boost did not produce 3x on low-level PCM.");

        var latest = new float[7];
        for (int i = 0; i < 200; i++) queue.Publish(100 + i % 201, false, latest);
        if (!queue.ApplyPending(engine) || queue.ApplyPending(engine) ||
            queue.Applied != 4 || queue.Published != 203 ||
            queue.Superseded != 199)
            throw new InvalidOperationException("Bursty DSP control updates were not coalesced.");

        foreach (var invalid in new[] { float.NaN, float.PositiveInfinity, 10.1f, -10.1f })
        {
            var bad = new float[7]; bad[0] = invalid;
            try { queue.Publish(120, true, bad); }
            catch (ArgumentException) { continue; }
            throw new InvalidOperationException("Invalid live EQ value accepted.");
        }
        bool invalidBoostRejected = false;
        try { queue.Publish(301, false, latest); }
        catch (ArgumentException) { invalidBoostRejected = true; }
        if (!invalidBoostRejected)
            throw new InvalidOperationException("Invalid live Boost accepted.");

        // Stress a changing producer while the only consumer processes native
        // PCM. The producer NEVER calls C ABI native setters or processes audio.
        var concurrentQueue = new DspControlMailbox();
        using var streamingEngine = new NativeDsp(48000, 2, 100);
        var producer = Task.Run(() =>
        {
            for (var i = 0; i < 1200; i++)
            {
                var eq = new float[7];
                eq[3] = i % 2 == 0 ? 3 : -3; // 1 kHz product band
                concurrentQueue.Publish(100 + i % 201, true, eq);
            }
        });
        using var observing = new CancellationTokenSource();
        var observer = Task.Run(() =>
        {
            Counters previous = default;
            while (!observing.IsCancellationRequested)
            {
                var sample = concurrentQueue.Observe();
                if (sample.Pending is < 0 or > 1 || sample.Published < previous.Published ||
                    sample.Applied < previous.Applied || sample.Superseded < previous.Superseded)
                    throw new InvalidOperationException("Concurrent management telemetry regressed or invented commands.");
                previous = sample;
                Thread.Yield();
            }
        });
        var chunk = new byte[480 * 2 * sizeof(float)];
        try
        {
        for (var batch = 0; batch < 240; batch++)
        {
            for (int i = 0; i < chunk.Length; i += 4)
                BinaryPrimitives.WriteSingleLittleEndian(chunk.AsSpan(i), .025f);
            concurrentQueue.ApplyPending(streamingEngine);
            streamingEngine.Process(chunk, chunk.Length, 2);
            for (int i = 0; i < chunk.Length; i += 4)
            {
                float sample = BinaryPrimitives.ReadSingleLittleEndian(chunk.AsSpan(i));
                if (!float.IsFinite(sample) || sample is < -1f or > 1f)
                    throw new InvalidOperationException("Concurrent live DSP update corrupted PCM.");
            }
        }
        producer.GetAwaiter().GetResult();
        concurrentQueue.ApplyPending(streamingEngine);
        }
        finally
        {
            observing.Cancel();
            observer.GetAwaiter().GetResult();
        }
        var final = concurrentQueue.Observe();
        if (final.Published != 1200 || final.Pending != 0 ||
            final.Applied + final.Superseded != final.Published || final.Applied == 0)
            throw new InvalidOperationException("Concurrent live DSP command accounting broken.");
        Console.WriteLine("PASS: coherent native command history across producer, capture and management reader; no callback lock or invented applied commands.");

        // Receipt IDs travel with the EXACT immutable command that survived
        // the mailbox; never acknowledge an earlier superseded command.
        var receiptQueue = new DspControlMailbox();
        receiptQueue.Publish(120, false, new float[7], 41);
        receiptQueue.Publish(150, false, new float[7], 42);
        if (receiptQueue.LastAppliedRequestId != 0 ||
            !receiptQueue.ApplyPending(engine) ||
            receiptQueue.LastAppliedRequestId != 42 ||
            receiptQueue.Superseded != 1 || receiptQueue.Applied != 1)
            throw new InvalidOperationException("Tagged DSP receipt was not tied to the applied callback.");
        // Exercise the real native setters, DSP PCM and render ring as
        // one chain. Command 42 may be queued then discarded; neither
        // setter completion nor admission is a render-side receipt.
        var render = new MonitoredRenderBuffer(
            NAudio.Wave.WaveFormat.CreateIeeeFloatWaveFormat(48000, 2),
            TimeSpan.FromMilliseconds(150));
        long ticks = System.Diagnostics.Stopwatch.Frequency;
        engine.Process(samples, samples.Length, 2);
        if (render.Enqueue(samples, ticks, receiptQueue.LastAppliedRequestId) !=
            MonitoredRenderBuffer.Admission.Accepted || render.Observe().SubmittedControlId != 0)
            throw new InvalidOperationException("Native setters or enqueue forged render receipt.");
        receiptQueue.Publish(175, false, new float[7], 43);
        receiptQueue.ApplyPending(engine);
        engine.Process(samples, samples.Length, 2);
        if (render.Enqueue(samples, ticks, receiptQueue.LastAppliedRequestId) !=
            MonitoredRenderBuffer.Admission.Dropped ||
            render.Observe().SubmittedControlId != 0)
            throw new InvalidOperationException("Dropped native packet acknowledged control.");
        byte[] output = new byte[samples.Length];
        render.Read(output.AsSpan());
        if (render.Observe().SubmittedControlId != 42)
            throw new InvalidOperationException("Renderer acknowledged an unsubmitted newer command.");
        if (render.Enqueue(samples, ticks, receiptQueue.LastAppliedRequestId) !=
            MonitoredRenderBuffer.Admission.Accepted)
            throw new InvalidOperationException("Native packet retry was not admitted.");
        render.Read(output.AsSpan());
        if (render.Observe().SubmittedControlId != 43)
            throw new InvalidOperationException("Native PCM did not confirm the exact submitted command.");
        receiptQueue.Publish(100, false, new float[7]); // legacy command has no ID
        receiptQueue.ApplyPending(engine);
        if (receiptQueue.LastAppliedRequestId != 0)
            throw new InvalidOperationException("Legacy DSP command retained a prior tag.");

        Console.WriteLine(
            "PASS: native DSP live controls, bounded valid parameter snapshots, " +
            "coalescing, concurrent producer/PCM consumer, finite output, no Windows endpoints.");
    }
}

// Text console is a LAB-only control source, NOT a shipped UI, driver, or
// network listener. It cannot change the default Windows output device.
internal sealed class DspLiveConsoleControls
{
    private readonly DspControlMailbox _mailbox;
    private int _boost;
    private bool _eqOn;
    private float[] _bands;
    private long _lastTaggedRequestId;
    private readonly uint _supportedEqMask;

    public DspLiveConsoleControls(DspControlMailbox mailbox, int boost, bool eqOn, float[] bands, uint supportedEqMask)
    {
        if (!NativeDsp.SupportsEqGains(supportedEqMask, bands))
            throw new ArgumentException("Initial EQ contains an unavailable band.", nameof(bands));
        _supportedEqMask = supportedEqMask;
        _mailbox = mailbox;
        _boost = boost;
        _eqOn = eqOn;
        _bands = (float[])bands.Clone();
    }

    // The owned control channel accepts complete newline-framed commands
    // only. ReadLine would allocate arbitrary input and accept EOF-truncated
    // commands. One optional CR is valid solely as part of CRLF.
    internal const int MaximumCommandChars = 256;

    internal static string? ReadCommand(TextReader reader)
    {
        Span<char> payload = stackalloc char[MaximumCommandChars];
        int length = 0;
        while (true)
        {
            int next = reader.Read();
            if (next < 0)
            {
                if (length == 0) return null;
                throw new InvalidDataException("Native control channel ended inside a command.");
            }
            char ch = (char)next;
            if (ch == '\n') return new string(payload[..length]);
            if (ch == '\r')
            {
                if (reader.Read() != '\n')
                    throw new InvalidDataException("Native control channel has invalid CRLF framing.");
                return new string(payload[..length]);
            }
            if (length == payload.Length || char.IsControl(ch))
                throw new InvalidDataException("Native control channel exceeded its framing contract.");
            payload[length++] = ch;
        }
    }

    internal static bool IsStopCommand(string? text) =>
        string.Equals(text?.Trim(), "stop", StringComparison.OrdinalIgnoreCase);

    // GUI sends an explicit positive ID. Legacy hand-written lab commands
    // remain compatible, but cannot generate a false applied receipt.
    internal static bool TryParseTaggedCommand(
        string? line, out long requestId, out string command)
    {
        requestId = 0;
        command = string.Empty;
        if (line is null || line.Length > MaximumCommandChars ||
            !line.StartsWith("control ", StringComparison.Ordinal))
            return false;
        int delimiter = line.IndexOf(' ', "control ".Length);
        if (delimiter <= "control ".Length ||
            !long.TryParse(line["control ".Length..delimiter],
                NumberStyles.None, CultureInfo.InvariantCulture, out requestId) ||
            requestId <= 0)
            return false;
        command = line[(delimiter + 1)..];
        return command.Length is > 0 and <= 180 && command == command.Trim();
    }

    public bool TryHandle(string text, out string message, long requestId = 0)
    {
        if (requestId < 0 || (requestId > 0 && requestId <= _lastTaggedRequestId))
        {
            message = "Rejected: stale or repeated control request ID.";
            return false;
        }
        var command = text.Trim();
        if (command.StartsWith("boost ", StringComparison.OrdinalIgnoreCase) &&
            int.TryParse(command[6..].Trim(), NumberStyles.None,
                CultureInfo.InvariantCulture, out var newBoost) &&
            newBoost is >= 100 and <= 300)
        {
            _boost = newBoost;
        }
        else if (string.Equals(command, "reset", StringComparison.OrdinalIgnoreCase))
        {
            // One immutable DSP mailbox update, not two partial Boost/EQ writes.
            _boost = 100;
            _eqOn = false;
            _bands = new float[7];
        }
        else if (string.Equals(command, "eq off", StringComparison.OrdinalIgnoreCase))
        {
            _eqOn = false;
        }
        else if (command.StartsWith("eq ", StringComparison.OrdinalIgnoreCase))
        {
            var parts = command[3..].Split(',');
            if (parts.Length != 7)
            {
                message = "Rejected: EQ needs seven dB values [-10,+10].";
                return false;
            }
            var next = new float[7];
            for (var i = 0; i < next.Length; i++)
            {
                if (!float.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out next[i]) ||
                    !float.IsFinite(next[i]) || next[i] is < -10 or > 10)
                {
                    message = "Rejected: EQ values must be finite in [-10,+10] dB.";
                    return false;
                }
            }
            if (!NativeDsp.SupportsEqGains(_supportedEqMask, next))
            {
                message = "Rejected: a requested EQ frequency is unavailable at the source sample rate.";
                return false;
            }
            _bands = next;
            _eqOn = true;
        }
        else
        {
            message = "Rejected. Use: boost 100..300 | eq off | eq b1,b2,b3,b4,b5,b6,b7 | reset";
            return false;
        }

        _mailbox.Publish(_boost, _eqOn, _bands, requestId);
        if (requestId > 0) _lastTaggedRequestId = requestId;
        message = $"QUEUED for audio callback: Boost {_boost}% / EQ {(_eqOn ? "on" : "off")}.";
        return true;
    }

    public static void RunSelfTests()
    {
        using (var wire = new StringReader("control 1 boost 200\r\nreset\nstop\n"))
        {
            if (ReadCommand(wire) != "control 1 boost 200" ||
                ReadCommand(wire) != "reset" || ReadCommand(wire) != "stop" ||
                ReadCommand(wire) is not null)
                throw new InvalidOperationException("Bounded native control framing changed valid commands.");
        }
        foreach (var ending in new[] { "\n", "\r\n" })
            if (ReadCommand(new StringReader(new string('x', MaximumCommandChars) + ending))?.Length != MaximumCommandChars)
                throw new InvalidOperationException("Exact command boundary rejected.");
        foreach (string bad in new[] { "boost 300", "control 1 boost 300", "stop\r",
            "reset\rboost 300\n", "boost 1\0" + "00\n", new string('x', MaximumCommandChars + 1) + "\n" })
        {
            var failedMailbox = new DspControlMailbox();
            var receiver = new DspLiveConsoleControls(failedMailbox, 100, false, new float[7], 0x7f);
            bool rejected = false;
            try
            {
                var command = ReadCommand(new StringReader(bad));
                if (command is not null) receiver.TryHandle(command, out _);
            }
            catch (InvalidDataException) { rejected = true; }
            if (!rejected || failedMailbox.Published != 0)
                throw new InvalidOperationException("Incomplete/invalid native command escaped framing.");
        }
        if (!IsStopCommand("stop") || !IsStopCommand(" STOP ") ||
            IsStopCommand("stop everything") || IsStopCommand("boost 100") ||
            IsStopCommand(null))
            throw new InvalidOperationException("Native bridge stop session command contract changed.");
        var mailbox = new DspControlMailbox();
        var controls = new DspLiveConsoleControls(mailbox, 100, false, new float[7], 0x7f);
        if (!controls.TryHandle("boost 150", out _) ||
            !controls.TryHandle("boost 300", out _) ||
            !controls.TryHandle("eq 0,0,0,0,8,0,0", out _) ||
            controls.TryHandle("eq 0,NaN,0,0,0,0,0", out _) ||
            controls.TryHandle("boost 301", out _) ||
            controls.TryHandle("eq 0,0", out _) ||
            !controls.TryHandle("eq off", out _) ||
            !controls.TryHandle("reset", out _) ||
            controls.TryHandle("reset now", out _) ||
            controls._boost != 100 || controls._eqOn ||
            controls._bands.Any(x => x != 0) ||
            mailbox.Published != 5)
            throw new InvalidOperationException("Live console parser rejected valid commands or published invalid ones.");
        if (!TryParseTaggedCommand("control 17 boost 200", out var id, out var body) ||
            id != 17 || body != "boost 200" ||
            !controls.TryHandle(body, out _, id) ||
            mailbox.Published != 6)
            throw new InvalidOperationException("Tagged GUI DSP command was not accepted.");
        if (controls.TryHandle("boost 300", out _, 17) ||
            controls.TryHandle("reset", out _, 16) ||
            controls._boost != 200 || mailbox.Published != 6)
            throw new InvalidOperationException("Repeated or older tagged command changed DSP intent.");
        foreach (var malformed in new[] {
            "control 0 reset", "control -1 boost 100", "control +2 reset",
            "control 999999999999999999999999 reset", "control 1",
            "control 1 ", "control 1  reset", "control x eq off",
            "control 1 reset now", new string('a', 260)
        })
        {
            // Either reject the envelope or reject the underlying action.
            // Never strip invalid whitespace and accept it implicitly.
            if (TryParseTaggedCommand(malformed, out var n, out var cmd) &&
                controls.TryHandle(cmd, out _, n))
                throw new InvalidOperationException("Malformed tagged DSP request accepted.");
        }
        using var lowDsp = new NativeDsp(8000, 1, 100);
        var lowMailbox = new DspControlMailbox();
        var lowControls = new DspLiveConsoleControls(lowMailbox, 100, false, new float[7], lowDsp.SupportedEqMask);
        if (!lowControls.TryHandle("eq 4,0,0,0,0,0,0", out _, 1) ||
            lowControls.TryHandle("eq -4,0,0,0,0,4,4", out _, 2) ||
            lowMailbox.Published != 1 || lowControls._bands[0] != 4 ||
            !lowMailbox.ApplyPending(lowDsp) ||
            !lowControls.TryHandle("boost 150", out _, 2) ||
            !lowMailbox.ApplyPending(lowDsp))
            throw new InvalidOperationException("Unavailable band reached DSP mailbox or changed prior intent.");
        Console.WriteLine("PASS: bounded newline-only native command framing, truncated/oversized rejection without DSP publication, exact EQ capability, tagged controls and receipt identity.");
    }
}
