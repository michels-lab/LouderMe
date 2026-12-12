using System.Buffers.Binary;
using System.Diagnostics;
using LouderMeAudioBridge;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace LouderMeDesktop;

/// <summary>
/// Direct playback of LouderMe's own test signal through the actual C++ DSP.
/// Does not intercept third-party audio, capture, change defaults or write APO.
/// </summary>
internal static class NativeDirectAudio
{
    internal static readonly int[] Levels = [100, 150, 200, 250, 275, 300];
    internal static readonly int[] Bands = [60, 150, 400, 1000, 2500, 6000, 12000];
    internal readonly record struct Prepared(byte[] Pcm, double Ratio, double Peak, int Frames);
    internal readonly record struct Result(double Ratio, double Peak, int Frames, string Speakers);
    internal sealed record SpeakerChoice(int Bit, string Name)
    {
        public override string ToString() => Name;
    }

    internal static readonly SpeakerChoice[] SpeakerChoices = [
        new(0, "All full-range speakers"), new(0x1, "Front left"), new(0x2, "Front right"),
        new(0x4, "Front center / mono"), new(0x10, "Back left"), new(0x20, "Back right"),
        new(0x200, "Side left"), new(0x400, "Side right")
    ];

    // Only the standard named speaker masks we can prove. LFE is
    // deliberately silent: these tests cover full-range EQ and gain,
    // not physical subwoofer response or the device's bass management.
    internal static (int Mask, bool[] Active, string Description) ResolveSpeakers(WaveFormat mix, int speaker)
    {
        if (!PcmFormatAdapter.IsSupported(mix) || mix.Channels is not (1 or 2 or 6 or 8))
            throw new NotSupportedException("Native direct playback requires supported mono, stereo, 5.1 or 7.1 PCM.");
        int mask = mix.Channels switch
        {
            1 => 0x4, 2 => 0x3,
            _ => (mix as WaveFormatExtensible)?.ChannelMask ?? 0
        };
        if ((mix.Channels == 6 && mask is not (0x3f or 0x60f)) ||
            (mix.Channels == 8 && mask != 0x63f))
            throw new NotSupportedException("Native surround test requires an explicit standard 5.1/7.1 layout.");
        if (!SpeakerChoices.Any(x => x.Bit == speaker) || (speaker != 0 && (mask & speaker) == 0))
            throw new NotSupportedException("The requested speaker is not in this Windows mixer layout. Choose an available speaker or all full-range speakers.");
        bool[] active = new bool[mix.Channels];
        var names = new List<string>();
        for (int lane = 0, remaining = mask; lane < active.Length; lane++)
        {
            int bit = remaining & -remaining;
            remaining &= remaining - 1;
            active[lane] = bit != 0x8 && (speaker == 0 || speaker == bit);
            if (active[lane]) names.Add(SpeakerChoices.Single(x => x.Bit == bit).Name);
        }
        if (!active.Any(x => x)) throw new NotSupportedException("No eligible full-range speaker selected.");
        string layout = mix.Channels switch { 1 => "mono", 2 => "stereo", 6 => "5.1", _ => "7.1" };
        return (mask, active, layout + " · " + string.Join(", ", names));
    }

    private static int RequireFrequency(WaveFormat mix, int boost, int? eqBand)
    {
        if (!Levels.Contains(boost) || (eqBand.HasValue && !Bands.Contains(eqBand.Value)))
            throw new ArgumentException("Unsupported native direct gain or EQ band.");
        int hz = eqBand ?? 440;
        if (hz >= mix.SampleRate * 0.45)
            throw new NotSupportedException("This band exceeds the selected output sample rate.");
        return hz;
    }

    internal static Prepared Prepare(WaveFormat mix, int boost, int? eqBand, CancellationToken token = default,
        int speaker = 0)
    {
        token.ThrowIfCancellationRequested();
        var layout = ResolveSpeakers(mix, speaker);
        int rate = mix.SampleRate, channels = mix.Channels, hz = RequireFrequency(mix, boost, eqBand);
        int toneFrames = rate * 2, pad = rate / 4, phaseFrames = toneFrames + 2 * pad;
        int frameBytes = channels * sizeof(float);
        WaveFormat floatMix = channels <= 2 ? WaveFormat.CreateIeeeFloatWaveFormat(rate, channels) :
            new WaveFormatExtensible(rate, 32, channels, true, 32, layout.Mask);
        // Keep a single bounded final buffer (5 s, at most 30.72 MB).
        // A 192 kHz 7.1 float phase is >4 MiB; never pass that whole
        // phase to the converter or allocate several whole-phase copies.
        var all = new byte[checked(phaseFrames * 2 * mix.BlockAlign)];
        const int packetFrames = 4096;
        var pcm = new byte[packetFrames * frameBytes];
        var decoded = new byte[pcm.Length];

        (double[] Rms, double Peak) Phase(int gain, int? cut, int phase)
        {
            using var dsp = new NativeDsp(rate, channels, gain);
            if (cut.HasValue)
            {
                var gains = new float[7];
                gains[Array.IndexOf(Bands, cut.Value)] = -4;
                dsp.ConfigureEqualizer(true, gains);
            }
            var encoder = new PcmFormatAdapter(floatMix, mix);
            var decoder = new PcmFormatAdapter(mix, floatMix);
            var encoded = new byte[encoder.RequiredOutputCapacity(packetFrames)];
            int ramp = Math.Max(1, rate / 50);
            double peak = 0;
            var energy = new double[channels];
            int measured = 0;
            for (int offset = 0; offset < phaseFrames;)
            {
                token.ThrowIfCancellationRequested();
                int count = Math.Min(packetFrames, phaseFrames - offset);
                int bytes = count * frameBytes;
                for (int f = 0; f < count; f++)
                {
                    int i = offset + f - pad;
                    float v = 0;
                    if (i >= 0 && i < toneFrames)
                    {
                        double envelope = Math.Min(1.0, Math.Min(i, toneFrames - 1 - i) / (double)ramp);
                        v = (float)(0.025 * envelope * Math.Sin(2 * Math.PI * hz * i / rate));
                    }
                    for (int ch = 0; ch < channels; ch++)
                        BinaryPrimitives.WriteSingleLittleEndian(pcm.AsSpan((f * channels + ch) * 4),
                            layout.Active[ch] ? v : 0f);
                }
                dsp.Process(pcm, bytes, channels);
                token.ThrowIfCancellationRequested();
                for (int at = 0; at < bytes; at += sizeof(float))
                {
                    float v = BinaryPrimitives.ReadSingleLittleEndian(pcm.AsSpan(at));
                    if (!float.IsFinite(v) || Math.Abs(v) > 0.10f)
                        throw new InvalidDataException("Native PCM exceeded quiet peak before encoding.");
                }
                int written = encoder.EncodeInto(pcm, bytes, encoded);
                if (written != count * mix.BlockAlign ||
                    decoder.DecodeInto(encoded, written, decoded) != bytes)
                    throw new InvalidDataException("Native output lost PCM frame alignment.");
                encoded.AsSpan(0, written).CopyTo(all.AsSpan((phase * phaseFrames + offset) * mix.BlockAlign));
                for (int f = 0; f < count; f++)
                {
                    bool measure = offset + f >= pad + rate / 2 && offset + f < pad + rate * 3 / 2;
                    if (measure) measured++;
                    for (int ch = 0; ch < channels; ch++)
                    {
                        float v = BinaryPrimitives.ReadSingleLittleEndian(decoded.AsSpan((f * channels + ch) * 4));
                        if (!float.IsFinite(v) || Math.Abs(v) > 0.10f || (!layout.Active[ch] && v != 0f))
                            throw new InvalidDataException("Native direct PCM exceeded quiet peak or leaked into an inactive speaker.");
                        peak = Math.Max(peak, Math.Abs(v));
                        if (measure) energy[ch] += (double)v * v;
                    }
                }
                offset += count;
            }
            if (measured != rate) throw new InvalidDataException("Native RMS window is incomplete.");
            return (energy.Select(x => Math.Sqrt(x / measured)).ToArray(), peak);
        }

        var dry = Phase(100, null, 0);
        var wet = Phase(boost, eqBand, 1);
        double ratio = RequireComparison(dry.Rms, wet.Rms, boost, eqBand.HasValue, layout.Active);
        token.ThrowIfCancellationRequested();
        return new(all, ratio, Math.Max(dry.Peak, wet.Peak), phaseFrames * 2);
    }

    // A valid aggregate can hide an incorrect speaker. Verify every active
    // lane independently and require exact digital silence in all others.
    internal static double RequireComparison(double[] dry, double[] wet, int boost, bool cut,
        bool[]? active = null)
    {
        if (dry.Length is not (1 or 2 or 6 or 8) || dry.Length != wet.Length ||
            (active is not null && (active.Length != dry.Length || !active.Any(x => x))))
            throw new InvalidDataException("Native comparison channel layout changed.");
        double expected = boost / 100.0 * (cut ? Math.Pow(10, -4.0 / 20) : 1);
        for (int ch = 0; ch < dry.Length; ch++)
        {
            if (active is not null && !active[ch])
            {
                if (dry[ch] != 0 || wet[ch] != 0)
                    throw new InvalidDataException("Inactive native speaker contains signal.");
                continue;
            }
            double reference = dry[ch], ratio = wet[ch] / reference;
            if (!double.IsFinite(reference) || Math.Abs(reference - 0.025 / Math.Sqrt(2)) > 0.001 ||
                !double.IsFinite(ratio) || Math.Abs(ratio - expected) > (cut ? 0.13 * expected : 0.03))
                throw new InvalidDataException("Native gain/EQ or channel amplitude is outside its contract.");
        }
        return Math.Sqrt(wet.Sum(x => x * x) / dry.Sum(x => x * x));
    }

    internal static int RequireCompletedPlayback(long read, long expected, int align, bool stopped, Exception? failure)
    {
        if (failure is not null) throw new IOException("Windows direct playback failed.", failure);
        if (!stopped || align <= 0 || expected <= 0 || read != expected || read % align != 0)
            throw new IOException("Direct playback stopped before all aligned native PCM was consumed.");
        return checked((int)(read / align));
    }

    // Use the same PnP classifier and equality contract as the global
    // route. Consent belongs to an exact endpoint identity, not its label
    // or a Windows ID which can survive a driver replacement.
    internal static NativeRouteEndpoint RequireSelectedOutput(
        IReadOnlyCollection<NativeRouteEndpoint> endpoints, string outputId,
        NativeRouteEndpoint? consented = null)
    {
        var matches = endpoints.Where(x => string.Equals(x.Id, outputId, StringComparison.Ordinal))
            .Take(2).ToArray();
        if (matches.Length != 1 || !matches[0].IsOutputCandidate ||
            (consented is not null && !matches[0].SameEndpoint(consented)))
            throw new IOException("Selected output identity is unavailable or changed. Close and select again.");
        return matches[0];
    }

    internal static NativeRouteEndpoint ResolveOutput(string outputId, NativeRouteEndpoint? consented = null) =>
        RequireSelectedOutput(NativeRouteSession.Discover(), outputId, consented);

    // One worker owns the COM endpoint and its route/volume/format fence
    // from BEFORE consent through playback disposal. The UI sees only the
    // name and sends a decision; no COM object crosses threads. There is
    // no audio initialization, DSP preparation or APO pin before approval.
    internal static Result Play(NativeRouteEndpoint selected, int boost, int? eqBand,
        DirectPlaybackConsent consent, CancellationToken token, int speaker = 0)
    {
        token.ThrowIfCancellationRequested();
        if (!selected.IsOutputCandidate)
            throw new IOException("Choose an eligible non-LouderMe output.");
        var outputId = selected.Id;
        // Discover disposes every enumerated endpoint, unlike filtering a
        // collection of live MMDevice objects and disposing only its match.
        RequireSelectedOutput(NativeRouteSession.Discover(), outputId, selected);
        using var enumerator = new MMDeviceEnumerator();
        using var output = enumerator.GetDevice(outputId);
        using var route = new DirectPhysicalRouteFence(output);
        void VerifySelected()
        {
            token.ThrowIfCancellationRequested();
            route.Verify();
            RequireSelectedOutput([new(output.ID, output.FriendlyName, OwnedVirtualEndpoint.Inspect(output))],
                outputId, selected);
        }
        var mix = EndpointMixFormat.Read(output);
        var selectedSpeakers = ResolveSpeakers(mix, speaker);
        _ = RequireFrequency(mix, boost, eqBand);
        consent.AwaitApproval(output.FriendlyName + "\n" + selectedSpeakers.Description,
            VerifySelected, token);
        // Only after explicit approval, confirm and pin the existing
        // managed route. Never modify it or stack another gain/EQ engine.
        var legacy = new EqualizerApoEngine();
        using var neutralLease = legacy.AcquireNativeNeutralRouteLease();
        void Verify()
        {
            VerifySelected();
            legacy.RequireNativeNeutralRoute();
        }
        Verify();
        var prepared = Prepare(mix, boost, eqBand, token, speaker);
        Verify();
        using var reader = new RawSourceWaveStream(new MemoryStream(prepared.Pcm, writable: false), mix);
        var completion = new TaskCompletionSource<Exception?>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var playback = new WasapiOut(output, AudioClientShareMode.Shared, true, 75);
        EventHandler<StoppedEventArgs> onStopped = (_, e) => completion.TrySetResult(e.Exception);
        playback.PlaybackStopped += onStopped;
        int consumedFrames;
        bool playbackStarted = false;
        try
        {
            playback.Init(reader);
            Verify();
            playbackStarted = true;
            playback.Play();
            long started = Stopwatch.GetTimestamp();
            while (!completion.Task.Wait(75))
            {
                Verify();
                if (Stopwatch.GetElapsedTime(started) > TimeSpan.FromSeconds(8))
                    throw new TimeoutException("Direct native playback timed out.");
            }
            Verify();
            consumedFrames = RequireCompletedPlayback(reader.Position, prepared.Pcm.LongLength,
                mix.BlockAlign, completion.Task.IsCompletedSuccessfully, completion.Task.GetAwaiter().GetResult());
            if (consumedFrames != prepared.Frames)
                throw new IOException("Native playback completion frame count changed.");
        }
        finally
        {
            // Keep receipt subscription and the managed neutral lease until
            // requested playback stop has actually acknowledged. Cancellation
            // is not itself proof of released WASAPI resources.
            try
            {
                if (playbackStarted)
                {
                    playback.Stop();
                    if (!completion.Task.Wait(TimeSpan.FromSeconds(5)))
                        throw new IOException("Native playback stop was not acknowledged.");
                    if (completion.Task.GetAwaiter().GetResult() is Exception failure)
                        throw new IOException("Native playback stopped with an error.", failure);
                }
            }
            finally { playback.PlaybackStopped -= onStopped; }
        }
        Verify();
        return new(prepared.Ratio, prepared.Peak, consumedFrames, selectedSpeakers.Description);
    }

    internal static void RunSelfTests()
    {
        var own = new OwnedVirtualEndpoint.Identity(OwnedVirtualEndpoint.Kind.OwnedLab,
            new string('a', 64), new string('b', 64));
        var other = new OwnedVirtualEndpoint.Identity(OwnedVirtualEndpoint.Kind.Other,
            null, new string('c', 64));
        var selected = new NativeRouteEndpoint("selected", "Speakers", other);
        var renamed = selected with { Name = "Renamed speakers" };
        if (RequireSelectedOutput([renamed], selected.Id, selected) != renamed)
            throw new InvalidOperationException("Renamed output lost its consented identity.");
        foreach (NativeRouteEndpoint[] unsafeSnapshot in new NativeRouteEndpoint[][] {
            [], [selected, selected], [selected with { Identity = own }],
            [selected with { Identity = new(OwnedVirtualEndpoint.Kind.Unknown, null) }],
            [selected with { Identity = other with { PathHash = new string('d', 64) } }],
            [selected with { Id = "other" }], [selected with { Name = "LouderMe Virtual imitation" }]
        })
        {
            try { RequireSelectedOutput(unsafeSnapshot, selected.Id, selected); }
            catch (IOException) { continue; }
            throw new InvalidOperationException("Unsafe direct A/B output was accepted.");
        }
        Console.WriteLine("PASS: direct A/B uses consented PnP identity, rejects replacement and ambiguous/unknown outputs.");
        DirectPlaybackConsent.RunSelfTests();
        EndpointMixFormat.RunSelfTests();
        NativeDsp.RunSelfTests();
        foreach (int rate in new[] { 44100, 48000, 96000 })
        foreach (int channels in new[] { 1, 2 })
        {
            var mix = WaveFormat.CreateIeeeFloatWaveFormat(rate, channels);
            foreach (int gain in Levels)
            {
                var a = Prepare(mix, gain, null);
                if (Math.Abs(a.Ratio - gain / 100.0) > 0.03 || a.Peak > 0.10 ||
                    a.Pcm.LongLength != (long)a.Frames * mix.BlockAlign)
                    throw new InvalidDataException("Packaged own DSP gain/peak/frame contract failed.");
            }
            foreach (int band in Bands)
            {
                var a = Prepare(mix, 100, band);
                if (a.Ratio is < 0.56 or > 0.71 || a.Peak > 0.10)
                    throw new InvalidDataException("Packaged own DSP seven-band cut failed.");
            }
        }
        foreach (var mix in new WaveFormat[] {
            new WaveFormat(48000, 16, 2),
            new WaveFormatExtensible(48000, 24, 2, false, 24, 0x3),
            new WaveFormatExtensible(48000, 32, 2, false, 24, 0x3),
            new WaveFormat(48000, 32, 2),
            new WaveFormatExtensible(48000, 32, 2, false, 32, 0x3)
        })
        {
            foreach (int gain in new[] { 150, 275, 300 })
            {
                var a = Prepare(mix, gain, null);
                if (a.Pcm.LongLength != (long)a.Frames * mix.BlockAlign ||
                    Math.Abs(a.Ratio - gain / 100.0) > 0.03 || a.Peak > 0.10)
                    throw new InvalidDataException("Packaged native PCM encoding/gain failed.");
            }
            foreach (int band in Bands)
            {
                var a = Prepare(mix, 100, band);
                if (a.Ratio is < 0.56 or > 0.71 || a.Peak > 0.10)
                    throw new InvalidDataException("Packaged native integer PCM seven-band EQ failed.");
            }
        }
        // 192 kHz stereo produces 7,680,000 float bytes for both phases.
        foreach (var mix in new WaveFormat[] {
            WaveFormat.CreateIeeeFloatWaveFormat(192000, 2),
            new WaveFormatExtensible(192000, 32, 2, false, 24, 0x3),
            new WaveFormatExtensible(192000, 32, 2, false, 32, 0x3)
        })
        {
            var a = Prepare(mix, 300, null);
            if (a.Frames != 960000 || a.Pcm.LongLength != (long)a.Frames * mix.BlockAlign ||
                Math.Abs(a.Ratio - 3) > 0.03 || a.Peak > 0.10)
                throw new InvalidDataException("192 kHz stereo A/B phase regression.");
        }
        // Actual encoded PCM fixtures for standard surround maps. Check
        // individual lane selection with an independent signed PCM32 reader.
        foreach (var (channels, mask) in new[] { (6, 0x3f), (6, 0x60f), (8, 0x63f) })
        {
            var mix = new WaveFormatExtensible(48000, 32, channels, false, 32, mask);
            var all = Prepare(mix, 275, null);
            var expectedAll = ResolveSpeakers(mix, 0);
            if (expectedAll.Active.Count(x => x) != channels - 1 || expectedAll.Active[3] ||
                Math.Abs(all.Ratio - 2.75) > 0.03)
                throw new InvalidDataException("Full-range surround A/B failed.");
            for (int lane = 0, remaining = mask; lane < channels; lane++)
            {
                int bit = remaining & -remaining; remaining &= remaining - 1;
                if (bit == 0x8) continue;
                var speakerRun = Prepare(mix, 100, 1000, speaker: bit);
                if (speakerRun.Ratio is < 0.56 or > 0.71 || speakerRun.Peak > 0.10 ||
                    speakerRun.Pcm.LongLength != (long)speakerRun.Frames * mix.BlockAlign)
                    throw new InvalidDataException("Selected surround speaker EQ failed.");
                for (int f = 0; f < speakerRun.Frames; f++)
                for (int ch = 0; ch < channels; ch++)
                    if (ch != lane && BinaryPrimitives.ReadInt32LittleEndian(
                        speakerRun.Pcm.AsSpan((f * channels + ch) * 4)) != 0)
                        throw new InvalidDataException("Independent PCM32 reader found unselected speaker signal.");
            }
        }
        var highSurround = new WaveFormatExtensible(192000, 32, 8, true, 32, 0x63f);
        var high = Prepare(highSurround, 300, null, speaker: 0x400);
        if (high.Frames != 960000 || high.Pcm.LongLength != 30720000 ||
            Math.Abs(high.Ratio - 3) > 0.03 || high.Peak > 0.10)
            throw new InvalidDataException("High-rate surround packetized preparation failed.");
        foreach (var (mix, speaker) in new (WaveFormat, int)[] {
            (new WaveFormatExtensible(48000, 32, 6, true, 32, 0x60f), 0x10),
            (new WaveFormatExtensible(48000, 32, 6, true, 32, 0x3f), 0x200),
            (new WaveFormatExtensible(48000, 32, 6, true, 32, 0x3f), 0x8),
            (new WaveFormatExtensible(48000, 32, 6, true, 32, 0x137), 0),
            (WaveFormat.CreateIeeeFloatWaveFormat(48000, 1), 0x1)
        })
        {
            try { _ = ResolveSpeakers(mix, speaker); }
            catch (NotSupportedException) { continue; }
            throw new InvalidDataException("Unavailable speaker or unsupported surround layout accepted.");
        }
        Console.WriteLine("PASS: direct 5.1 back/side and 7.1 speaker-specific C++ A/B, independent PCM32 inactive-lane silence, 192 kHz/8-channel packetized preparation; no physical device.");
        double reference = 0.025 / Math.Sqrt(2);
        RequireComparison([reference, reference], [reference * 2, reference * 2], 200, false);
        foreach (double[] invalid in new double[][] { [reference * 2, 0], [reference * 2, reference], [double.NaN, reference * 2] })
        {
            try { RequireComparison([reference, reference], invalid, 200, false); }
            catch (InvalidDataException) { continue; }
            throw new InvalidDataException("Incorrect or missing channel passed native comparison.");
        }
        try
        {
            RequireComparison([reference, 0], [reference * 2, 0.001], 200, false, [true, false]);
            throw new Exception("Inactive lane signal accepted.");
        }
        catch (InvalidDataException) { }
        if (RequireCompletedPlayback(768000, 768000, 8, true, null) != 96000)
            throw new InvalidDataException("Actual playback completion count incorrect.");
        foreach (var (read, expected, align, stopped, failure) in new (long, long, int, bool, Exception?)[] {
            (768000, 768000, 8, false, null), (767992, 768000, 8, true, null),
            (768008, 768000, 8, true, null), (767999, 767999, 8, true, null),
            (0, 0, 8, true, null), (768000, 768000, 0, true, null),
            (768000, 768000, 8, true, new IOException("fixture"))
        })
        {
            try { RequireCompletedPlayback(read, expected, align, stopped, failure); }
            catch (IOException) { continue; }
            throw new InvalidDataException("Incomplete native playback was accepted.");
        }
        using (var cancelled = new CancellationTokenSource())
        {
            cancelled.Cancel();
            bool rejected = false;
            try { Prepare(WaveFormat.CreateIeeeFloatWaveFormat(48000, 2), 100, null, cancelled.Token); }
            catch (OperationCanceledException) { rejected = true; }
            if (!rejected) throw new InvalidDataException("Cancelled native preparation proceeded.");
        }
        foreach (var (gain, band) in new (int, int?)[] { (99, null), (301, null), (175, null), (100, 123) })
        {
            try { Prepare(WaveFormat.CreateIeeeFloatWaveFormat(48000, 2), gain, band); }
            catch (ArgumentException) { continue; }
            throw new InvalidDataException("Unsupported native direct controls were accepted.");
        }
        Console.WriteLine("PASS: actual native C++ A/B PCM 100–300%, seven EQ bands, quiet peak and bounded float/PCM16/24/24-in-32/32 encoding. No device opened.");
    }
}
