using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace LouderMeAudioBridge;

/// <summary>
/// Quantitative native-DSP A/B evidence at the SAME explicitly selected
/// physical WASAPI endpoint. No virtual driver and no application capture.
/// This proves loopback amplitude comparison only, NOT acoustic SPL,
/// third-party global Boost, or trusted driver installation.
/// </summary>
internal static class DirectPhysicalGainComparison
{
    internal readonly record struct Result(
        bool Passed, string Code, double AmplitudeRatio, double DryRepeatRatio);

    internal static Result Evaluate(
        LoopbackToneVerifier.ToneEvidence unity,
        LoopbackToneVerifier.ToneEvidence boosted,
        LoopbackToneVerifier.ToneEvidence repeat)
    {
        if (!LoopbackToneVerifier.IsValidPhase(unity, LoopbackToneVerifier.FrequencyHz) ||
            !LoopbackToneVerifier.IsValidPhase(boosted, LoopbackToneVerifier.FrequencyHz) ||
            !LoopbackToneVerifier.IsValidPhase(repeat, LoopbackToneVerifier.FrequencyHz))
            return new(false, "INVALID_PHASE_EVIDENCE", double.NaN, double.NaN);
        double frameRatio = (double)boosted.Frames / unity.Frames;
        double repeatFrames = (double)repeat.Frames / unity.Frames;
        if (frameRatio is < 0.90 or > 1.10 || repeatFrames is < 0.90 or > 1.10)
            return new(false, "INCOMPARABLE_MONITOR_DURATION", double.NaN, double.NaN);
        double ratio = boosted.MatchedAmplitude / unity.MatchedAmplitude;
        double dry = repeat.MatchedAmplitude / unity.MatchedAmplitude;
        if (!double.IsFinite(ratio) || !double.IsFinite(dry))
            return new(false, "INVALID_GAIN_RATIO", double.NaN, double.NaN);
        if (ratio is < 1.25 or > 1.75)
            return new(false, "PHYSICAL_LOOPBACK_GAIN_OUT_OF_RANGE", ratio, dry);
        if (dry is < 0.85 or > 1.15)
            return new(false, "DRY_REPEAT_CHANGED", ratio, dry);
        if (!LoopbackToneVerifier.LaneRatiosWithin(unity, boosted, 1.25, 1.75))
            return new(false, "PHYSICAL_LANE_GAIN_OUT_OF_RANGE", ratio, dry);
        if (!LoopbackToneVerifier.LaneRatiosWithin(unity, repeat, 0.85, 1.15))
            return new(false, "PHYSICAL_LANE_DRY_REPEAT_CHANGED", ratio, dry);
        return new(true, "PHYSICAL_LOOPBACK_NATIVE_GAIN_AB_PASS", ratio, dry);
    }

    internal static int Run(MMDevice physical)
    {
        ArgumentNullException.ThrowIfNull(physical);
        if (physical.State != DeviceState.Active ||
            physical.FriendlyName.Contains("LouderMe Virtual",
                StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(
                "Gain A/B lab needs one explicitly selected active physical output.");

        // Same explicit endpoint, format and device-volume epoch across
        // all three phases. Cancel remains active even between playbacks.
        using var route = new DirectPhysicalRouteFence(physical);
        using var cancellation = new CancellationTokenSource();
        ConsoleCancelEventHandler cancel = (_, e) => { e.Cancel = true; cancellation.Cancel(); };
        Console.CancelKeyPress += cancel;
        try
        {
            LoopbackToneVerifier.ToneEvidence Phase(int boost, string label)
            {
                cancellation.Token.ThrowIfCancellationRequested();
                route.Verify();
                Console.WriteLine($"DIRECT_GAIN_AB: PHASE {label} START");
                LoopbackToneVerifier.ToneEvidence receipt = default;
                if (DirectPhysicalDspProbe.Run(physical, boost, null, evidence => receipt = evidence,
                    cancellationToken: cancellation.Token, verifyRoute: route.Verify) != 0)
                    throw new IOException("Direct gain phase did not return accepted evidence.");
                cancellation.Token.ThrowIfCancellationRequested();
                route.Verify();
                return receipt;
            }
            var unity = Phase(100, "100%");
            DirectPhysicalRouteFence.BetweenPhases(cancellation.Token, route.Verify);
            var boosted = Phase(150, "150%");
            DirectPhysicalRouteFence.BetweenPhases(cancellation.Token, route.Verify);
            var repeat = Phase(100, "100% DRY REPEAT");
            var result = Evaluate(unity, boosted, repeat);
            cancellation.Token.ThrowIfCancellationRequested();
            route.Verify();
            Console.WriteLine(FormattableString.Invariant(
                $"DIRECT_GAIN_AB: baseMatched440={unity.MatchedAmplitude:F6} boostedMatched440={boosted.MatchedAmplitude:F6} ratio={result.AmplitudeRatio:F4} baseMonitorFrames={unity.Frames} boostedMonitorFrames={boosted.Frames} repeatMonitorFrames={repeat.Frames} dryRepeatRatio={result.DryRepeatRatio:F4} status={result.Code}"));
            if (!result.Passed)
            {
                Console.Error.WriteLine("FAIL: gain or dry-repeat comparison failed; no native gain proof.");
                return 4;
            }
            Console.WriteLine(
                "PASS: 100%->150% native DSP produced a comparable measured " +
                "440-Hz amplitude rise and stable dry repeat on the same physical WASAPI loopback. " +
                "NOT proof of audible SPL, OS-wide effects, driver signing, " +
                "independent third-party app capture, or pre/post silence controls.");
            return 0;
        }
        finally { Console.CancelKeyPress -= cancel; }
    }

    internal static void RunSelfTests()
    {
        // These use the ACTUAL native C++ DSP and PCM adapter, but cannot
        // demonstrate any physical sound hardware without a user lab.
        var format = WaveFormat.CreateIeeeFloatWaveFormat(48000, 2);
        static LoopbackToneVerifier.ToneEvidence SyntheticEvidence(
            WaveFormat mix, int boost)
        {
            var pcm = DirectPhysicalDspProbe.PreparePcm(mix, boost);
            var verifier = new LoopbackToneVerifier(mix, requireEverySpeakerLane: true);
            verifier.Add(pcm);
            return verifier.Evaluate();
        }
        var baseEvidence = SyntheticEvidence(format, 100);
        var boostedEvidence = SyntheticEvidence(format, 150);
        var repeat = SyntheticEvidence(format, 100);
        var good = Evaluate(baseEvidence, boostedEvidence, repeat);
        if (!good.Passed || good.AmplitudeRatio is < 1.3 or > 1.7 ||
            good.DryRepeatRatio is < 0.99 or > 1.01)
            throw new InvalidOperationException("Owned DSP 100/150/100 PCM gain and dry-repeat contract failed.");

        foreach (var (unity, boost, dry) in new[] {
            (baseEvidence, baseEvidence, repeat),
            (boostedEvidence, baseEvidence, repeat),
            (default(LoopbackToneVerifier.ToneEvidence), boostedEvidence, repeat),
            (baseEvidence, default(LoopbackToneVerifier.ToneEvidence), repeat),
            (baseEvidence, boostedEvidence, default(LoopbackToneVerifier.ToneEvidence)),
            (baseEvidence, boostedEvidence with { Frames = boostedEvidence.Frames / 2 }, repeat),
            (baseEvidence, boostedEvidence, repeat with { Frames = repeat.Frames / 2 }),
            (baseEvidence, boostedEvidence with { Matched440Amplitude = double.NaN }, repeat),
            (baseEvidence, boostedEvidence with { Matched440Amplitude = double.PositiveInfinity }, repeat),
            (baseEvidence, boostedEvidence with { Coherence = 0.49 }, repeat),
            (baseEvidence, boostedEvidence with { Coherence = 1.01 }, repeat),
            (baseEvidence, boostedEvidence with { Peak = 0.2 }, repeat),
            (baseEvidence, boostedEvidence with { Rms = 0.001 }, repeat),
            (baseEvidence, boostedEvidence with { MeasuredFrequencyHz = 400 }, repeat),
            (baseEvidence, boostedEvidence with { Matched440Amplitude = baseEvidence.MatchedAmplitude * 3 }, repeat),
            (baseEvidence, boostedEvidence, boostedEvidence)
        })
            if (Evaluate(unity, boost, dry).Passed)
                throw new InvalidOperationException("Invalid native gain/dry-repeat phase evidence was accepted.");

        // Old average-only comparison passes 1x left / 2x right as 1.5x.
        // Generate actual PCM with both lanes present, not a forged PASS flag.
        static LoopbackToneVerifier.ToneEvidence Stereo(double left, double right)
        {
            var mix = WaveFormat.CreateIeeeFloatWaveFormat(48000, 2);
            var pcm = new byte[48000 * mix.BlockAlign];
            for (int i = 0; i < 48000; i++)
            {
                double sine = Math.Sin(2 * Math.PI * 440 * i / 48000);
                System.Buffers.Binary.BinaryPrimitives.WriteSingleLittleEndian(pcm.AsSpan(i * 8), (float)(left * sine));
                System.Buffers.Binary.BinaryPrimitives.WriteSingleLittleEndian(pcm.AsSpan(i * 8 + 4), (float)(right * sine));
            }
            var verifier = new LoopbackToneVerifier(mix, requireEverySpeakerLane: true);
            verifier.Add(pcm);
            return verifier.Evaluate();
        }
        var stereoDry = Stereo(.025, .025);
        var stereoBoost = Stereo(.0375, .0375);
        var wrongLane = Stereo(.025, .050);
        if (!Evaluate(stereoDry, stereoBoost, stereoDry).Passed ||
            !wrongLane.Passed ||
            Evaluate(stereoDry, wrongLane, stereoDry).Code != "PHYSICAL_LANE_GAIN_OUT_OF_RANGE" ||
            Evaluate(stereoDry, stereoBoost, Stereo(.020, .030)).Code != "PHYSICAL_LANE_DRY_REPEAT_CHANGED" ||
            Evaluate(stereoDry, stereoBoost with { LaneMatchedAmplitudes = null }, stereoDry).Passed)
            throw new InvalidOperationException("Aggregate gain hid per-speaker lane failure.");

        DirectPhysicalRouteFence.RunSelfTests();
        Console.WriteLine(
            "PASS: native C++ 100/150 boost A/B candidate ratio; reject " +
            "no change, reversed gain, unstable dry repeat, missing phase, invalid durations, " +
            "nonfinite amplitude, low coherence and implausible gain. " +
            "No real output hardware was used.");
    }
}
