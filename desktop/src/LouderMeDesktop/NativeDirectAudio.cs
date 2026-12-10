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
    internal readonly record struct Result(double Ratio, double Peak, int Frames);

    internal static Prepared Prepare(WaveFormat mix, int boost, int? eqBand, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        if (!Levels.Contains(boost) || (eqBand.HasValue && !Bands.Contains(eqBand.Value)))
            throw new ArgumentException("Unsupported native direct gain or EQ band.");
        if (!PcmFormatAdapter.IsSupported(mix) || mix.Channels is < 1 or > 2)
            throw new NotSupportedException("Native direct playback requires supported mono/stereo PCM.");
        int rate = mix.SampleRate, channels = mix.Channels, hz = eqBand ?? 440;
        if (hz >= rate * 0.45)
            throw new NotSupportedException("This band exceeds the selected output sample rate.");
        int toneFrames = rate * 2, pad = rate / 4, phaseFrames = toneFrames + 2 * pad;
        int frameBytes = channels * sizeof(float);
        var floatMix = WaveFormat.CreateIeeeFloatWaveFormat(rate, channels);

        (byte[] Pcm, double[] Rms, double Peak) Phase(int gain, int? cut)
        {
            var pcm = new byte[checked(phaseFrames * frameBytes)];
            int ramp = Math.Max(1, rate / 50);
            for (int i = 0; i < toneFrames; i++)
            {
                if ((i & 4095) == 0) token.ThrowIfCancellationRequested();
                double envelope = Math.Min(1.0, Math.Min(i, toneFrames - 1 - i) / (double)ramp);
                float v = (float)(0.025 * envelope * Math.Sin(2 * Math.PI * hz * i / rate));
                for (int ch = 0; ch < channels; ch++)
                    BinaryPrimitives.WriteSingleLittleEndian(pcm.AsSpan((pad + i) * frameBytes + ch * 4), v);
            }
            using var dsp = new NativeDsp(rate, channels, gain);
            if (cut.HasValue)
            {
                var gains = new float[7];
                gains[Array.IndexOf(Bands, cut.Value)] = -4;
                dsp.ConfigureEqualizer(true, gains);
            }
            token.ThrowIfCancellationRequested();
            dsp.Process(pcm, pcm.Length, channels);
            token.ThrowIfCancellationRequested();
            // Each supported phase fits within 4 MiB; the combined 192 kHz stereo A/B does not.
            for (int i = 0; i < pcm.Length; i += sizeof(float))
            {
                float v = BinaryPrimitives.ReadSingleLittleEndian(pcm.AsSpan(i));
                if (!float.IsFinite(v) || Math.Abs(v) > 0.10f)
                    throw new InvalidDataException("Native PCM exceeded the quiet test peak ceiling before encoding.");
            }
            byte[] encoded = new PcmFormatAdapter(floatMix, mix).Encode(pcm, pcm.Length);
            if (encoded.LongLength != (long)phaseFrames * mix.BlockAlign)
                throw new InvalidDataException("Native output lost PCM frame alignment.");
            pcm = new PcmFormatAdapter(mix, floatMix).Decode(encoded, encoded.Length);
            double peak = 0;
            var energy = new double[channels];
            int count = 0;
            for (int f = 0; f < phaseFrames; f++)
            for (int ch = 0; ch < channels; ch++)
            {
                if ((f & 4095) == 0) token.ThrowIfCancellationRequested();
                float v = BinaryPrimitives.ReadSingleLittleEndian(pcm.AsSpan(f * frameBytes + ch * 4));
                if (!float.IsFinite(v) || Math.Abs(v) > 0.10f)
                    throw new InvalidDataException("Native direct PCM exceeded the quiet test peak ceiling.");
                peak = Math.Max(peak, Math.Abs(v));
                if (f >= pad + rate / 2 && f < pad + rate * 3 / 2)
                {
                    energy[ch] += (double)v * v;
                    if (ch == 0) count++;
                }
            }
            if (count != rate) throw new InvalidDataException("Native RMS window is incomplete.");
            return (encoded, energy.Select(x => Math.Sqrt(x / count)).ToArray(), peak);
        }

        var dry = Phase(100, null);
        var wet = Phase(boost, eqBand);
        double ratio = RequireComparison(dry.Rms, wet.Rms, boost, eqBand.HasValue);
        var all = new byte[checked(dry.Pcm.Length + wet.Pcm.Length)];
        dry.Pcm.CopyTo(all, 0);
        wet.Pcm.CopyTo(all, dry.Pcm.Length);
        token.ThrowIfCancellationRequested();
        return new(all, ratio, Math.Max(dry.Peak, wet.Peak), phaseFrames * 2);
    }

    // A valid aggregate can hide a silent or incorrectly amplified channel.
    // Validate each encoded lane before submitting audio to Windows.
    internal static double RequireComparison(double[] dry, double[] wet, int boost, bool cut)
    {
        if (dry.Length is < 1 or > 2 || dry.Length != wet.Length)
            throw new InvalidDataException("Native comparison channel layout changed.");
        double expected = boost / 100.0 * (cut ? Math.Pow(10, -4.0 / 20) : 1);
        foreach (int ch in Enumerable.Range(0, dry.Length))
        {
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

    internal static Result Play(NativeRouteEndpoint consented, int boost, int? eqBand, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (!consented.IsOutputCandidate)
            throw new IOException("Choose an eligible non-LouderMe output.");
        var outputId = consented.Id;
        // Do not modify the installed legacy route or silently stack two
        // gain/EQ engines. Hold the exact managed neutral lease through
        // playback disposal; an unrelated third-party effect is unverified.
        var legacy = new EqualizerApoEngine();
        using var neutralLease = legacy.AcquireNativeNeutralRouteLease();
        using var enumerator = new MMDeviceEnumerator();
        using var output = enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active)
            .SingleOrDefault(x => x.ID == outputId)
            ?? throw new IOException("Selected output is no longer active.");
        RequireSelectedOutput([new(output.ID, output.FriendlyName, OwnedVirtualEndpoint.Inspect(output))],
            outputId, consented);
        var route = new DirectPhysicalRouteFence(output);
        int changed = 0;
        using var notifications = enumerator.CreateNotificationClient(useSynchronizationContext: false);
        void Latch(string? id) { if (id == outputId) Interlocked.Exchange(ref changed, 1); }
        notifications.DeviceAdded += (_, e) => Latch(e.DeviceId);
        notifications.DeviceRemoved += (_, e) => Latch(e.DeviceId);
        notifications.DeviceStateChanged += (_, e) => Latch(e.DeviceId);
        notifications.DefaultDeviceChanged += (_, e) =>
        {
            if (e.Flow == DataFlow.Render) Interlocked.Exchange(ref changed, 1);
        };
        notifications.PropertyValueChanged += (_, e) =>
        {
            if (e.PropertyKey.formatId == new Guid("f19f064d-082c-4e27-bc73-6882a1bb8e4c") ||
                e.PropertyKey.formatId == new Guid("e4870e26-3cc5-4cd2-ba46-ca0a9a70ed04") ||
                e.PropertyKey.formatId == new Guid("1da5d803-d492-4edd-8c23-e0c0ffee7f0e"))
                Latch(e.DeviceId);
        };
        void Verify()
        {
            token.ThrowIfCancellationRequested();
            if (Volatile.Read(ref changed) != 0)
                throw new IOException("Audio route changed; start a fresh test.");
            route.Verify();
            RequireSelectedOutput([new(output.ID, output.FriendlyName, OwnedVirtualEndpoint.Inspect(output))],
                outputId, consented);
            legacy.RequireNativeNeutralRoute();
        }
        Verify();
        var mix = output.AudioClient.MixFormat;
        var prepared = Prepare(mix, boost, eqBand, token);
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
        return new(prepared.Ratio, prepared.Peak, consumedFrames);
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
            new WaveFormatExtensible(48000, 32, 2, false, 24, 0x3)
        })
        {
            var a = Prepare(mix, 150, null);
            if (a.Pcm.LongLength != (long)a.Frames * mix.BlockAlign)
                throw new InvalidDataException("Packaged native PCM encoding failed.");
        }
        // 192 kHz stereo produces 7,680,000 float bytes for both phases.
        foreach (var mix in new WaveFormat[] {
            WaveFormat.CreateIeeeFloatWaveFormat(192000, 2),
            new WaveFormatExtensible(192000, 32, 2, false, 24, 0x3)
        })
        {
            var a = Prepare(mix, 300, null);
            if (a.Frames != 960000 || a.Pcm.LongLength != (long)a.Frames * mix.BlockAlign ||
                Math.Abs(a.Ratio - 3) > 0.03 || a.Peak > 0.10)
                throw new InvalidDataException("192 kHz stereo A/B phase regression.");
        }
        double reference = 0.025 / Math.Sqrt(2);
        RequireComparison([reference, reference], [reference * 2, reference * 2], 200, false);
        foreach (double[] invalid in new double[][] { [reference * 2, 0], [reference * 2, reference], [double.NaN, reference * 2] })
        {
            try { RequireComparison([reference, reference], invalid, 200, false); }
            catch (InvalidDataException) { continue; }
            throw new InvalidDataException("Incorrect or missing channel passed native comparison.");
        }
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
        Console.WriteLine("PASS: actual native C++ A/B PCM 100–300%, seven EQ bands, quiet peak and exact float/PCM16/24/24-in-32 encoding. No device opened.");
    }
}
