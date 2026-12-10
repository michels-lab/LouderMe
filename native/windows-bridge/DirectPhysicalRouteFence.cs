using NAudio.CoreAudioApi;

namespace LouderMeAudioBridge;

/// <summary>
/// Shared sampled identity fence for explicitly selected direct lab output.
/// It never changes a device, endpoint volume, mute or Windows defaults.
/// Changes entirely between polls and unrelated application audio cannot
/// be ruled out; this is not an acoustic or installed-driver attestation.
/// </summary>
internal sealed class DirectPhysicalRouteFence
{
    private readonly MMDevice _output;
    private readonly string _id;
    private readonly float _volume;
    private readonly RouteFormatEpoch _epoch;
    private readonly OwnedVirtualEndpoint.Identity _identity;

    internal DirectPhysicalRouteFence(MMDevice output)
    {
        ArgumentNullException.ThrowIfNull(output);
        _output = output;
        _id = output.ID;
        _identity = OwnedVirtualEndpoint.RequireOutput(output);
        _volume = output.AudioEndpointVolume.MasterVolumeLevelScalar;
        var mix = output.AudioClient.MixFormat;
        _epoch = new RouteFormatEpoch(mix, mix);
        Verify();
    }

    internal static void RequireSnapshot(string expectedId, float expectedVolume,
        string actualId, float actualVolume, bool muted, bool active, bool virtualOutput)
    {
        if (string.IsNullOrWhiteSpace(expectedId) ||
            !string.Equals(expectedId, actualId, StringComparison.Ordinal) ||
            !active || virtualOutput)
            throw new IOException("Selected physical endpoint changed or is unavailable.");
        if (muted || !float.IsFinite(expectedVolume) || expectedVolume <= 0 || expectedVolume > 1 ||
            !float.IsFinite(actualVolume) || actualVolume <= 0 || actualVolume > 1 ||
            Math.Abs(actualVolume - expectedVolume) > 0.00001f)
            throw new IOException("Selected physical endpoint volume/mute changed or is invalid.");
    }

    internal void Verify()
    {
        OwnedVirtualEndpoint.RequireSameOutput(_output, _identity);
        RequireSnapshot(_id, _volume, _output.ID,
            _output.AudioEndpointVolume.MasterVolumeLevelScalar,
            _output.AudioEndpointVolume.Mute, _output.State == DeviceState.Active,
            _output.FriendlyName.Contains("LouderMe Virtual", StringComparison.OrdinalIgnoreCase));
        var mix = _output.AudioClient.MixFormat;
        _epoch.EnsureUnchanged(mix, mix);
    }

    internal static void BetweenPhases(CancellationToken token, Action verifyRoute,
        int milliseconds = 500)
    {
        token.ThrowIfCancellationRequested();
        if (token.WaitHandle.WaitOne(milliseconds))
            token.ThrowIfCancellationRequested();
        verifyRoute();
        token.ThrowIfCancellationRequested();
    }

    internal static void RunSelfTests()
    {
        RequireSnapshot("selected", 0.25f, "selected", 0.25f, false, true, false);
        foreach (var (id, volume, muted, active, virtualOutput) in new[] {
            ("other", 0.25f, false, true, false),
            ("SELECTED", 0.25f, false, true, false),
            ("selected", 0.4f, false, true, false),
            ("selected", 0.25f, true, true, false),
            ("selected", 0.25f, false, false, false),
            ("selected", 0.25f, false, true, true),
            ("selected", float.NaN, false, true, false),
            ("selected", 0f, false, true, false),
            ("selected", 1.1f, false, true, false)
        })
        {
            try { RequireSnapshot("selected", 0.25f, id, volume, muted, active, virtualOutput); }
            catch (IOException) { continue; }
            throw new InvalidOperationException("Unsafe or changed route snapshot accepted.");
        }
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        bool called = false;
        try
        {
            BetweenPhases(cancelled.Token, () => called = true, 0);
            throw new InvalidOperationException("Cancelled comparison advanced to next phase.");
        }
        catch (OperationCanceledException) { }
        if (called) throw new InvalidOperationException("Cancelled phase accessed route.");
        using var duringCheck = new CancellationTokenSource();
        try
        {
            BetweenPhases(duringCheck.Token, () => duringCheck.Cancel(), 0);
            throw new InvalidOperationException("Cancellation at route check was lost.");
        }
        catch (OperationCanceledException) { }
        BetweenPhases(CancellationToken.None, () => called = true, 0);
        if (!called) throw new InvalidOperationException("Normal pause omitted route verification.");
        Console.WriteLine("PASS: shared direct lab endpoint identity, volume/mute and cancellation fence; no hardware.");
    }
}
