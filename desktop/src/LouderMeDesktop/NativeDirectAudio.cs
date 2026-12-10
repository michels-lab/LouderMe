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

        (byte[] Pcm, double Rms, double Peak) Phase(int gain, int? cut)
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
            double peak = 0, energy = 0;
            int count = 0;
            for (int f = 0; f < phaseFrames; f++)
            for (int ch = 0; ch < channels; ch++)
            {
                float v = BinaryPrimitives.ReadSingleLittleEndian(pcm.AsSpan(f * frameBytes + ch * 4));
                if (!float.IsFinite(v) || Math.Abs(v) > 0.10f)
                    throw new InvalidDataException("Native direct PCM exceeded the quiet test peak ceiling.");
                peak = Math.Max(peak, Math.Abs(v));
                if (f >= pad + rate / 2 && f < pad + rate * 3 / 2)
                {
                    energy += (double)v * v;
                    count++;
                }
            }
            return (encoded, Math.Sqrt(energy / count), peak);
        }

        var dry = Phase(100, null);
        var wet = Phase(boost, eqBand);
        double ratio = wet.Rms / dry.Rms;
        if (!double.IsFinite(ratio) || dry.Rms <= 0 || ratio <= 0)
            throw new InvalidDataException("Native comparison has no valid PCM amplitude.");
        var all = new byte[checked(dry.Pcm.Length + wet.Pcm.Length)];
        dry.Pcm.CopyTo(all, 0);
        wet.Pcm.CopyTo(all, dry.Pcm.Length);
        token.ThrowIfCancellationRequested();
        return new(all, ratio, Math.Max(dry.Peak, wet.Peak), phaseFrames * 2);
    }

    internal static Result Play(string outputId, int boost, int? eqBand, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        using var enumerator = new MMDeviceEnumerator();
        using var output = enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active)
            .SingleOrDefault(x => x.ID == outputId)
            ?? throw new IOException("Selected output is no longer active.");
        if (output.FriendlyName.Contains("LouderMe Virtual", StringComparison.OrdinalIgnoreCase))
            throw new IOException("Choose a physical speaker or headphone output.");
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
        playback.Init(reader);
        Verify();
        try
        {
            playback.Play();
            long started = Stopwatch.GetTimestamp();
            while (!completion.Task.Wait(75))
            {
                Verify();
                if (Stopwatch.GetElapsedTime(started) > TimeSpan.FromSeconds(8))
                    throw new TimeoutException("Direct native playback timed out.");
            }
            Verify();
            if (completion.Task.GetAwaiter().GetResult() is { } callbackFailure)
                throw new IOException("Windows direct playback failed.", callbackFailure);
            if (reader.Position != prepared.Pcm.LongLength)
                throw new IOException("Direct playback stopped before all native PCM was consumed.");
        }
        finally
        {
            playback.PlaybackStopped -= onStopped;
            playback.Stop();
        }
        Verify();
        return new(prepared.Ratio, prepared.Peak, prepared.Frames);
    }

    internal static void RunSelfTests()
    {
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
