using System.Globalization;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace LouderMeAudioBridge;

/// <summary>
/// Opt-in DIRECT physical loopback comparison, not the virtual Windows-app
/// route. A cut (never positive EQ or extra Boost) at one product frequency,
/// a distant control frequency, and a final dry repeat distinguish selective
/// EQ from an overall gain change. No raw PCM is retained or recorded to disk.
/// </summary>
internal static class DirectPhysicalEqComparison
{
    private static readonly int[] Bands = [60, 150, 400, 1000, 2500, 6000, 12000];
    internal const float CutDb = -4f;
    internal readonly record struct Request(string OutputId, int BandHz);
    internal readonly record struct Result(bool Passed, string Code,
        double TargetRatio, double ControlRatio, double DryRepeatRatio);

    internal static bool IsLabFrequency(int hz) =>
        hz == LoopbackToneVerifier.FrequencyHz || Array.IndexOf(Bands, hz) >= 0;

    internal static Request ParseRequest(string[] args)
    {
        if (args.Length != 6 || args[0] != "--probe-direct-eq" ||
            args[1] != "--output-id" || string.IsNullOrWhiteSpace(args[2]) ||
            args[3] != "--band-hz" || args[5] != "--confirm-experimental" ||
            !int.TryParse(args[4], NumberStyles.None, CultureInfo.InvariantCulture, out int band) ||
            args[4] != band.ToString(CultureInfo.InvariantCulture) || Array.IndexOf(Bands, band) < 0)
            throw new ArgumentException(
                "Usage: --probe-direct-eq --output-id EXACT_PHYSICAL_ID " +
                "--band-hz 60|150|400|1000|2500|6000|12000 --confirm-experimental.");
        return new(args[2], band);
    }

    internal static int ControlFor(int band)
    {
        if (Array.IndexOf(Bands, band) < 0)
            throw new ArgumentOutOfRangeException(nameof(band));
        return band <= 400 ? 6000 : 60;
    }

    internal static float[] CutFor(int band)
    {
        int index = Array.IndexOf(Bands, band);
        if (index < 0) throw new ArgumentOutOfRangeException(nameof(band));
        var values = new float[7];
        values[index] = CutDb;
        return values;
    }

    private static bool Valid(LoopbackToneVerifier.ToneEvidence e, int frequency) =>
        e.Passed && e.MeasuredFrequencyHz == frequency && e.Frames > 0 &&
        double.IsFinite(e.Rms) && e.Rms >= 0.005 &&
        double.IsFinite(e.Peak) && e.Peak >= 0.012 && e.Peak <= 0.15 &&
        double.IsFinite(e.MatchedAmplitude) && e.MatchedAmplitude >= 0.007 &&
        double.IsFinite(e.Coherence) && e.Coherence >= 0.50 && e.Coherence <= 1.02 &&
        e.Rms <= e.Peak && e.MatchedAmplitude <= 2 * e.Peak;

    private static bool Comparable(LoopbackToneVerifier.ToneEvidence a,
        LoopbackToneVerifier.ToneEvidence b) =>
        (double)b.Frames / a.Frames is >= 0.90 and <= 1.10;

    internal static Result Evaluate(int band,
        LoopbackToneVerifier.ToneEvidence targetDry,
        LoopbackToneVerifier.ToneEvidence targetCut,
        LoopbackToneVerifier.ToneEvidence controlDry,
        LoopbackToneVerifier.ToneEvidence controlCut,
        LoopbackToneVerifier.ToneEvidence targetDryRepeat)
    {
        int control = ControlFor(band);
        if (!Valid(targetDry, band) || !Valid(targetCut, band) ||
            !Valid(controlDry, control) || !Valid(controlCut, control) ||
            !Valid(targetDryRepeat, band))
            return new(false, "INVALID_PHASE_EVIDENCE", double.NaN, double.NaN, double.NaN);
        if (!Comparable(targetDry, targetCut) || !Comparable(controlDry, controlCut) ||
            !Comparable(targetDry, targetDryRepeat))
            return new(false, "INCOMPARABLE_MONITOR_DURATION", double.NaN, double.NaN, double.NaN);
        double t = targetCut.MatchedAmplitude / targetDry.MatchedAmplitude;
        double c = controlCut.MatchedAmplitude / controlDry.MatchedAmplitude;
        double repeat = targetDryRepeat.MatchedAmplitude / targetDry.MatchedAmplitude;
        // Ideal center-frequency response of -4 dB is about 0.631. These
        // conservative bounds tolerate the controlled capture window, not
        // arbitrary room acoustics. The distant control must stay near unity.
        if (t is < 0.50 or > 0.78) return new(false, "TARGET_CUT_OUT_OF_RANGE", t, c, repeat);
        if (c is < 0.85 or > 1.15) return new(false, "CONTROL_CHANGED", t, c, repeat);
        if (repeat is < 0.85 or > 1.15) return new(false, "DRY_REPEAT_CHANGED", t, c, repeat);
        return new(true, "DIRECT_NATIVE_EQ_SELECTIVE_LOOPBACK_PASS", t, c, repeat);
    }

    internal static int Run(MMDevice output, int band)
    {
        ArgumentNullException.ThrowIfNull(output);
        int control = ControlFor(band);
        var cut = CutFor(band);
        if (output.State != DeviceState.Active ||
            output.FriendlyName.Contains("LouderMe Virtual", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("EQ LAB requires one explicitly selected active physical output.");
        var mix = output.AudioClient.MixFormat;
        if (!PcmFormatAdapter.IsSupported(mix) || mix.Channels is < 1 or > 2 ||
            mix.SampleRate < 32000)
            throw new NotSupportedException("EQ LAB needs supported mono/stereo PCM at >=32 kHz.");
        var epoch = new RouteFormatEpoch(mix, mix);
        string id = output.ID;
        float volume = output.AudioEndpointVolume.MasterVolumeLevelScalar;
        bool muted = output.AudioEndpointVolume.Mute;
        if (muted || !float.IsFinite(volume) || volume <= 0 || volume > 1)
            throw new InvalidOperationException("Selected physical endpoint must already be unmuted with valid volume.");
        // No device volume or default-role mutation. Sampling these snapshots
        // cannot attest to transient changes that occur entirely between polls,
        // per-app volume or other audio. Treat results as controlled lab data.
        void VerifyRoute()
        {
            if (output.State != DeviceState.Active || output.ID != id ||
                output.FriendlyName.Contains("LouderMe Virtual", StringComparison.OrdinalIgnoreCase))
                throw new IOException("Selected physical endpoint changed.");
            var current = output.AudioClient.MixFormat;
            epoch.EnsureUnchanged(current, current);
            float currentVolume = output.AudioEndpointVolume.MasterVolumeLevelScalar;
            if (!float.IsFinite(currentVolume) || Math.Abs(currentVolume - volume) > 0.00001f ||
                output.AudioEndpointVolume.Mute != muted)
                throw new IOException("Endpoint volume/mute changed during EQ comparison.");
        }
        using var cancellation = new CancellationTokenSource();
        ConsoleCancelEventHandler cancel = (_, e) => { e.Cancel = true; cancellation.Cancel(); };
        Console.CancelKeyPress += cancel;
        try
        {
            Console.WriteLine($"DIRECT_EQ_AB: bandHz={band} controlHz={control} cutDb={CutDb} " +
                "five quiet 2-second phases, 100% Boost, no defaults changed; isolated lab only.");
            LoopbackToneVerifier.ToneEvidence Phase(string name, int frequency, float[]? eq)
            {
                cancellation.Token.ThrowIfCancellationRequested();
                VerifyRoute();
                Console.WriteLine($"DIRECT_EQ_PHASE: {name} frequencyHz={frequency}");
                LoopbackToneVerifier.ToneEvidence receipt = default;
                if (DirectPhysicalDspProbe.Run(output, 100, eq, evidence => receipt = evidence,
                    frequency, cancellation.Token, VerifyRoute) != 0)
                    throw new IOException("Direct EQ phase did not return accepted evidence.");
                cancellation.Token.ThrowIfCancellationRequested();
                VerifyRoute();
                return receipt;
            }
            void Pause()
            {
                if (cancellation.Token.WaitHandle.WaitOne(500))
                    cancellation.Token.ThrowIfCancellationRequested();
                VerifyRoute();
            }
            var td = Phase("target-dry", band, null);
            Pause();
            var tc = Phase("target-cut", band, cut);
            Pause();
            var cd = Phase("control-dry", control, null);
            Pause();
            var cc = Phase("control-cut", control, cut);
            Pause();
            var tr = Phase("target-dry-repeat", band, null);
            var result = Evaluate(band, td, tc, cd, cc, tr);
            cancellation.Token.ThrowIfCancellationRequested();
            VerifyRoute();
            Console.WriteLine(FormattableString.Invariant(
                $"DIRECT_EQ_AB: bandHz={band} controlHz={control} targetRatio={result.TargetRatio:F5} controlRatio={result.ControlRatio:F5} dryRepeatRatio={result.DryRepeatRatio:F5} status={result.Code}"));
            if (!result.Passed) return 4;
            Console.WriteLine("PASS: selective native EQ cut, distant control and dry repeat on direct selected WASAPI loopback. " +
                "NOT acoustic SPL, signed driver or independent Windows application routing proof.");
            return 0;
        }
        finally { Console.CancelKeyPress -= cancel; }
    }

    private static LoopbackToneVerifier.ToneEvidence Synthetic(WaveFormat mix, int frequency, float[]? gains)
    {
        byte[] pcm = DirectPhysicalDspProbe.PreparePcm(mix, 100, gains, frequency);
        var format = WaveFormat.CreateIeeeFloatWaveFormat(mix.SampleRate, mix.Channels);
        var decoded = new PcmFormatAdapter(mix, format).Decode(pcm, pcm.Length);
        var verifier = new LoopbackToneVerifier(format, requireEverySpeakerLane: true, frequencyHz: frequency);
        int bytes = 217 * format.BlockAlign;
        for (int offset = 0; offset < decoded.Length; offset += bytes)
            verifier.Add(decoded.AsSpan(offset, Math.Min(bytes, decoded.Length - offset)));
        return verifier.Evaluate();
    }

    internal static void RunSelfTests()
    {
        // Real C++ -> managed P/Invoke -> selected-format encode/decode ->
        // fragmented frequency-tagged verifier. No Windows endpoint opened.
        foreach (var mix in new WaveFormat[] {
            new WaveFormat(44100, 16, 1), new WaveFormat(48000, 24, 2),
            WaveFormat.CreateIeeeFloatWaveFormat(96000, 2)
        })
        foreach (int band in Bands)
        {
            int control = ControlFor(band);
            float[] cut = CutFor(band);
            var td = Synthetic(mix, band, null);
            var tc = Synthetic(mix, band, cut);
            var cd = Synthetic(mix, control, null);
            var cc = Synthetic(mix, control, cut);
            var tr = Synthetic(mix, band, null);
            var result = Evaluate(band, td, tc, cd, cc, tr);
            if (!result.Passed || result.TargetRatio is < 0.60 or > 0.67)
                throw new InvalidOperationException($"Seven-band EQ PCM failed at {band} Hz / {mix.SampleRate}: {result}");
            if (Evaluate(band, td, td, cd, cc, tr).Passed ||
                Evaluate(band, tc, td, cd, cc, tr).Passed ||
                Evaluate(band, td, tc, cd, cd with {
                    Matched440Amplitude = cd.MatchedAmplitude * result.TargetRatio
                }, tr).Passed ||
                Evaluate(band, td, tc, cd, cc, tc).Passed ||
                Evaluate(band, td, tc with { MeasuredFrequencyHz = control }, cd, cc, tr).Passed ||
                Evaluate(band, td, tc with { Frames = tc.Frames / 2 }, cd, cc, tr).Passed ||
                Evaluate(band, td, tc with { Peak = 0.2 }, cd, cc, tr).Passed ||
                Evaluate(band, td, tc with { Matched440Amplitude = double.NaN }, cd, cc, tr).Passed ||
                Evaluate(band, td, tc, cd, default, tr).Passed)
                throw new InvalidOperationException("Invalid EQ A/B evidence accepted.");
            Console.WriteLine(FormattableString.Invariant(
                $"EQ synthetic {mix.SampleRate}/{mix.BitsPerSample}/{mix.Channels} band={band} target={result.TargetRatio:F4} control={result.ControlRatio:F4} dry={result.DryRepeatRatio:F4}"));
        }
        foreach (int band in Bands)
            if (ParseRequest(["--probe-direct-eq", "--output-id", "fixture-id", "--band-hz",
                band.ToString(CultureInfo.InvariantCulture), "--confirm-experimental"]).BandHz != band)
                throw new InvalidOperationException("Valid EQ LAB command rejected.");
        foreach (string[] invalid in new string[][] {
            ["--probe-direct-eq", "--output-id", "fixture-id", "--band-hz", "440", "--confirm-experimental"],
            ["--probe-direct-eq", "--output-id", "fixture-id", "--band-hz", "1000"],
            ["--probe-direct-eq", "--output-id", " ", "--band-hz", "1000", "--confirm-experimental"],
            ["--probe-direct-eq", "--output-id", "fixture-id", "--band-hz", "060", "--confirm-experimental"],
            ["--probe-direct-eq", "--output-id", "fixture-id", "--band-hz", "1000", "--confirm-experimental", "--boost", "150"]
        })
        {
            try { ParseRequest(invalid); }
            catch (ArgumentException) { continue; }
            throw new InvalidOperationException("Unsafe EQ LAB command accepted.");
        }
        try
        {
            DirectPhysicalDspProbe.PreparePcm(WaveFormat.CreateIeeeFloatWaveFormat(16000, 1),
                100, CutFor(12000), 12000);
            throw new InvalidOperationException("Aliased high-band stimulus accepted.");
        }
        catch (ArgumentOutOfRangeException) { }
        Console.WriteLine("PASS: actual native seven-band target/control/dry-repeat PCM and adversarial evidence, 21 format/band combinations. No hardware.");
    }
}
