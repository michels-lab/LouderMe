using NAudio.CoreAudioApi;
using NAudio.Wave;
using System.Buffers.Binary;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace LouderMeAudioBridge;

internal static class Program
{
    private static RoutePreflight.Endpoint CreatePreflightSnapshot(MMDevice device)
    {
        WaveFormat? mixFormat;
        try
        {
            mixFormat = EndpointMixFormat.Read(device);
        }
        catch (System.Runtime.InteropServices.COMException)
        {
            // Device lost between enumeration and query; never guess a format.
            mixFormat = null;
        }
        catch (InvalidOperationException)
        {
            mixFormat = null;
        }
        return new RoutePreflight.Endpoint(
            device.ID, device.FriendlyName, mixFormat,
            device.State == DeviceState.Active, OwnedVirtualEndpoint.Inspect(device));
    }

    private static int Main(string[] args) => Run(args);

    // Same entry for the standalone signed-VM kit and the embedded desktop
    // diagnostic host. The desktop host separately limits its permitted commands.
    internal static int Run(string[] args)
    {
        // Explicit opt-in only. Probe runs never retry: repeating a tone
        // invalidates their bounded four-second physical-route evidence.
        bool retry = args.Contains("--auto-reconnect") &&
                     args.Contains("--confirm-experimental") &&
                     !args.Any(arg => arg.StartsWith("--probe-", StringComparison.Ordinal));
        int attempts = retry ? 3 : 1;
        // Do not re-pin the Windows default route on an automatic retry.
        // A user/device-initiated role change requires NEW explicit consent.
        var defaultRouteFence = new DefaultRenderRouteFence();
        // Keep the notification epoch alive through every reconnect delay.
        RouteContinuityGuard? continuity = null;
        try
        {
            for (int attempt = 1; attempt <= attempts; attempt++)
            {
                int exit = RunSingleSession(args, defaultRouteFence, ref continuity);
                if (exit != 75 || attempt == attempts || continuity?.CanRetry != true) return exit;
                Console.Error.WriteLine(
                    $"Experimental route interrupted. Same endpoint IDs only; " +
                    $"retry {attempt}/{attempts - 1} after 2 seconds.");
                Thread.Sleep(TimeSpan.FromSeconds(2));
            }
            return 75;
        }
        finally { continuity?.Dispose(); }
    }

    private static int RunSingleSession(
        string[] args, DefaultRenderRouteFence defaultRouteFence,
        ref RouteContinuityGuard? continuity)
    {
        try
        {
            if (args.Contains("--check-native"))
                return CheckNative();
            if (args.Contains("--check-pipeline"))
                return CheckPipeline();
            if (args.Contains("--check-loopback"))
            {
                LoopbackToneVerifier.RunSelfTests();
                return 0;
            }
            if (args.Contains("--check-virtual-formats"))
            {
                VirtualLoopbackProbePcm.RunSelfTests();
                VirtualSpeakerMapVerifier.RunSelfTests();
                return 0;
            }
            if (args.Contains("--check-route-tone"))
            {
                PhysicalRouteTone.RunSelfTests();
                PhysicalRouteStimulus.RunSelfTests();
                return 0;
            }
            if (args.Contains("--check-timing"))
            {
                AdaptiveBufferClock.RunSelfTests();
                AudioProcessingTelemetry.RunSelfTests();
                return 0;
            }
            if (args.Contains("--check-direct-dsp"))
            {
                DirectPhysicalDspProbe.RunSelfTests();
                return 0;
            }
            if (args.Contains("--check-direct-gain"))
            {
                DirectPhysicalGainComparison.RunSelfTests();
                return 0;
            }
            if (args.Contains("--check-direct-eq"))
            {
                if (args.Length != 1) throw new ArgumentException("Use --check-direct-eq alone.");
                DirectPhysicalEqComparison.RunSelfTests();
                return 0;
            }
            if (args.Contains("--check-route-preflight"))
            {
                OwnedVirtualEndpoint.RunSelfTests();
                RoutePreflight.RunSelfTests();
                RouteFormatEpoch.RunSelfTests();
                EndpointMixFormat.RunSelfTests();
                RenderEndpointSnapshot.RunSelfTests();
                DefaultRenderRouteFence.RunSelfTests();
                RouteContinuityGuard.RunSelfTests();
                CaptureStopReceipt.RunSelfTests();
                return 0;
            }
            if (args.Contains("--check-recovery"))
            {
                AudioQueueRecovery.RunSelfTests();
                PcmTransportReceipt.RunSelfTests();
                RenderProgressWatchdog.RunSelfTests();
                return 0;
            }
            if (args.Contains("--check-controls"))
            {
                NativeRouteCapabilityWire.RunSelfTests();
                NativeDsp.RunSelfTests();
                DspControlMailbox.RunSelfTests();
                DspLiveConsoleControls.RunSelfTests();
                return 0;
            }
            if (args.Contains("--check-formats"))
            {
                PcmFormatAdapter.RunSelfTests();
                return 0;
            }
            if (args.Contains("--check-scratch"))
            {
                PcmFormatAdapter.RunScratchSelfTests();
                return 0;
            }

            using var enumerator = new MMDeviceEnumerator();
            if (args.Contains("--default-render-roles"))
            {
                if (args.Length != 1)
                    throw new ArgumentException("Read-only default role query accepts no other arguments.");
                Console.WriteLine(ReadDefaultRoleHashes(enumerator));
                return 0;
            }
            if (args.Contains("--default-render-fingerprint"))
            {
                // Read-only metadata-only preflight for an isolated VM. Never
                // print the raw WASAPI endpoint ID or select/change defaults.
                // Installation can implicitly alter the Windows default even
                // when our tools never call a SetDefaultDevice API.
                if (args.Length != 1)
                    throw new ArgumentException("Default-route preflight accepts no other arguments.");
                // Windows tracks three independent render-default roles.
                // PnP may alter only Console or Communications while leaving
                // Multimedia alone. Fingerprint the ordered tuple, never
                // disclose any raw endpoint ID or friendly name.
                var identity = new StringBuilder();
                foreach (var role in new[] { Role.Console, Role.Multimedia, Role.Communications })
                {
                    using var endpoint = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, role);
                    if (endpoint is null || endpoint.State != DeviceState.Active ||
                        string.IsNullOrWhiteSpace(endpoint.ID))
                        throw new InvalidOperationException(
                            "Missing active Windows default output for at least one render role.");
                    identity.Append(role).Append(':').Append(endpoint.ID.Length)
                        .Append(':').Append(endpoint.ID).Append('\n');
                }
                var hash = SHA256.HashData(Encoding.UTF8.GetBytes(identity.ToString()));
                Console.WriteLine($"DEFAULT_RENDER_SHA256={Convert.ToHexString(hash).ToLowerInvariant()}");
                return 0;
            }
            using var endpointSnapshot = RenderEndpointSnapshot.ReadActive(enumerator);
            var devices = endpointSnapshot.Items;
            if (args.Contains("--resolve-owned-lab-endpoint"))
            {
                if (args.Length != 2 || args[0] != "--resolve-owned-lab-endpoint" ||
                    args[1].Length != 64 || args[1].Any(c => !(c is >= '0' and <= '9' or >= 'a' and <= 'f')))
                    throw new ArgumentException("Expected exact owned LAB root instance hash.");
                var matches = devices.Where(x => x.State == DeviceState.Active &&
                    OwnedVirtualEndpoint.Inspect(x) is { Type: OwnedVirtualEndpoint.Kind.OwnedLab } identity &&
                    identity.RootHash == args[1]).Take(2).ToArray();
                if (matches.Length != 1)
                    throw new InvalidOperationException("Exact owned LAB render endpoint missing or ambiguous.");
                // Only the private VM runner consumes this opaque endpoint ID.
                Console.WriteLine(matches[0].ID);
                return 0;
            }

            if (args.Contains("--list-devices"))
            {
                foreach (var device in devices)
                    Console.WriteLine($"[{device.FriendlyName}] {device.ID}");
                return 0;
            }

            if (args.Contains("--diagnose-route"))
            {
                // Diagnostic is strictly read-only: no capture, audio playback,
                // default endpoint changes, registry access, or driver install.
                if (args[0] != "--diagnose-route" ||
                    (args.Length != 1 &&
                     !(args.Length == 5 &&
                       args[1] == "--source-id" && args[3] == "--output-id")))
                    throw new ArgumentException(
                        "Read-only usage: --diagnose-route [--source-id ID --output-id ID].");

                string? requestedSource = args.Length == 5 ? args[2] : null;
                string? requestedOutput = args.Length == 5 ? args[4] : null;
                var candidates = devices
                    .Where(x => args.Length == 1 ||
                        x.ID == requestedSource || x.ID == requestedOutput)
                    .Select(CreatePreflightSnapshot).ToArray();
                var check = RoutePreflight.Assess(
                    candidates, requestedSource, requestedOutput);
                Console.WriteLine(JsonSerializer.Serialize(new
                {
                    code = check.Code,
                    ready_for_controlled_lab_only = check.Ready,
                    explanation = check.Explanation,
                    real_audio_verified = false,
                    driver_signing_verified = false,
                    windows_system_audio_routing_verified = false,
                    acoustic_output_verified = false
                }));
                return check.Ready ? 0 : 3;
            }

            if (args.Contains("--probe-direct-eq"))
            {
                // Explicit one-band, cut-only, low-amplitude lab. The old
                // 440-Hz gain/virtual-app evidence protocol is unchanged.
                var request = DirectPhysicalEqComparison.ParseRequest(args);
                var matches = devices.Where(x =>
                    string.Equals(x.ID, request.OutputId, StringComparison.Ordinal)).Take(2).ToArray();
                if (matches.Length != 1)
                    throw new InvalidOperationException("Selected physical output missing or ambiguous.");
                return DirectPhysicalEqComparison.Run(matches[0], request.BandHz);
            }

            if (args.Contains("--probe-direct-gain"))
            {
                // Distinct from a single physical tone: same selected sink,
                // native C++ 100% then 150%, quantified at physical loopback.
                // Both stimuli are low-amplitude, explicitly consented, and
                // never auto-retried or redirected to a Windows default.
                if (args.Length != 4 ||
                    args[0] != "--probe-direct-gain" ||
                    args[1] != "--output-id" ||
                    args[3] != "--confirm-experimental" ||
                    string.IsNullOrWhiteSpace(args[2]))
                    throw new ArgumentException(
                        "Usage: --probe-direct-gain --output-id EXACT_PHYSICAL_ID " +
                        "--confirm-experimental.");
                var matches = devices.Where(x =>
                    string.Equals(x.ID, args[2], StringComparison.Ordinal))
                    .Take(2).ToArray();
                if (matches.Length != 1)
                    throw new InvalidOperationException(
                        "Selected physical playback endpoint missing or ambiguous.");
                return DirectPhysicalGainComparison.Run(matches[0]);
            }

            if (args.Contains("--probe-direct-dsp"))
            {
                // Deliberately independent of the virtual-driver route. The
                // caller must select an active physical sink and explicitly
                // accept the low-amplitude audible signal; never use defaults.
                if (!args.Contains("--confirm-experimental") ||
                    args.Contains("--source-id") || args.Contains("--probe-route") ||
                    args.Contains("--probe-app-route") ||
                    args.Contains("--probe-virtual") ||
                    args.Contains("--interactive-controls") ||
                    args.Contains("--auto-reconnect") ||
                    args.Length != (args.Contains("--eq-db") ? 8 : 6) ||
                    args.Distinct(StringComparer.Ordinal).Count() != args.Length)
                    throw new ArgumentException(
                        "Usage: --probe-direct-dsp --output-id PHYSICAL_ID " +
                        "--boost 100..150 [--eq-db b1,...,b7] --confirm-experimental.");
                string selectedId = GetArg(args, "--output-id") ??
                    throw new ArgumentException("Selected physical endpoint ID required.");
                if (!int.TryParse(GetArg(args, "--boost"),
                    System.Globalization.NumberStyles.None,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out int directBoost) || directBoost is < 100 or > 150)
                    throw new ArgumentException("Direct physical lab boost is 100..150 only.");
                var matching = devices.Where(x => x.ID == selectedId).Take(2).ToArray();
                if (matching.Length != 1)
                    throw new InvalidOperationException(
                        "Selected physical playback endpoint is absent or ambiguous.");
                float[]? directEq = DirectPhysicalDspProbe.ParseEq(
                    GetArg(args, "--eq-db"));
                return DirectPhysicalDspProbe.Run(matching[0], directBoost, directEq);
            }

            if (args.Contains("--probe-virtual-speaker-map"))
                return ProbeVirtualEndpoint(devices, args,
                    externalSource: true, speakerMap: true);
            if (args.Contains("--probe-virtual-external"))
                return ProbeVirtualEndpoint(devices, args, externalSource: true);
            if (args.Contains("--probe-virtual"))
                return ProbeVirtualEndpoint(devices, args, externalSource: false);

            // Never install a driver or change Windows' default endpoint.
            var sourceId = GetArg(args, "--source-id");
            var outputId = GetArg(args, "--output-id");
            var percentText = GetArg(args, "--boost");
            bool proveExternalAppRoute = args.Contains("--probe-app-route");
            bool ownTone = args.Contains("--probe-route");
            bool provePhysicalRoute = ownTone || proveExternalAppRoute;
            var frequencyText = GetArg(args, "--frequency-hz");
            var bandText = GetArg(args, "--eq-test-band-hz");
            int monitorFrequency = LoopbackToneVerifier.FrequencyHz;
            int eqTestBand = 0;
            if (args.Contains("--frequency-hz") || args.Contains("--eq-test-band-hz"))
            {
                if (!proveExternalAppRoute || frequencyText is null || bandText is null ||
                    !int.TryParse(frequencyText, out monitorFrequency) ||
                    !int.TryParse(bandText, out eqTestBand) ||
                    frequencyText != monitorFrequency.ToString(System.Globalization.CultureInfo.InvariantCulture) ||
                    bandText != eqTestBand.ToString(System.Globalization.CultureInfo.InvariantCulture) ||
                    !DirectPhysicalEqComparison.IsLabFrequency(eqTestBand) || eqTestBand == 440 ||
                    (monitorFrequency != eqTestBand &&
                     monitorFrequency != DirectPhysicalEqComparison.ControlFor(eqTestBand)) ||
                    args.Count(x => x == "--frequency-hz") != 1 ||
                    args.Count(x => x == "--eq-test-band-hz") != 1)
                    throw new ArgumentException("Selective EQ proof requires an exact external target or control frequency.");
            }
            if (ownTone && proveExternalAppRoute)
                throw new ArgumentException("Select exactly one source stimulus for lab proof.");
            if (!args.Contains("--confirm-experimental") ||
                string.IsNullOrWhiteSpace(sourceId) ||
                string.IsNullOrWhiteSpace(outputId) ||
                !int.TryParse(percentText, out var boost) || boost is < 100 or > 300)
            {
                Console.Error.WriteLine(
                    "Experimental only. Use --list-devices, then " +
                    "--source-id <LOUDERME_VIRTUAL_ENDPOINT_ID> --output-id <PHYSICAL_ENDPOINT_ID> " +
                    "--boost <100-300> [--eq-db b1,b2,b3,b4,b5,b6,b7] --confirm-experimental");
                return 2;
            }

            if (sourceId == outputId)
                throw new InvalidOperationException("Capture and physical output endpoints must differ.");
            // This probe intentionally emits audible sound through the chosen
            // physical sink. Keep lab signal quiet even if product boost
            // normally allows 300%. No default-device modifications.
            if (provePhysicalRoute && boost is < 100 or > 150)
                throw new ArgumentException(
                    "Physical-route lab proof requires --boost 100..150 to limit test output.");
            if (provePhysicalRoute && args.Contains("--interactive-controls"))
                throw new ArgumentException(
                    "Physical-route tone evidence forbids live control changes during measurement.");
            if (args.Contains("--interactive-controls") && args.Contains("--auto-reconnect"))
                throw new ArgumentException(
                    "Live stdin controls cannot safely survive experimental reconnect; " +
                    "start a new confirmed session after a route interruption.");

            continuity ??= new RouteContinuityGuard(sourceId, outputId);
            continuity.Attach(); // fail closed if registration cannot be established
            var routeGuard = continuity;
            routeGuard.BeginAttempt();
            var pcmGate = new RoutePcmGate(routeGuard);

            // Never fall back to the new Windows default device after a
            // Bluetooth/USB/HDMI hot-swap. Retry ONLY the exact supplied IDs.
            var sources = devices.Where(x => x.ID == sourceId).Take(2).ToArray();
            var sinks = devices.Where(x => x.ID == outputId).Take(2).ToArray();
            if (sources.Length != 1 || sinks.Length != 1)
                throw new AudioRouteRecoverableException(
                    "Selected endpoint IDs are missing or ambiguous; no alternate device selected.");
            var source = sources[0];
            var physical = sinks[0];

            // Fail closed: capturing arbitrary physical output would cause doubled sound/feedback.
            var routePreflight = RoutePreflight.Assess(
                new[] { CreatePreflightSnapshot(source), CreatePreflightSnapshot(physical) },
                sourceId, outputId);
            if (!routePreflight.Ready)
                throw new NotSupportedException(
                    "Experimental route preflight " + routePreflight.Code + ": " +
                    routePreflight.Explanation);
            var sourceIdentity = OwnedVirtualEndpoint.RequireSource(source);
            var sinkIdentity = OwnedVirtualEndpoint.RequireOutput(physical);
            OwnedVirtualEndpoint.RequireInteractiveConsent(args, sourceIdentity, sinkIdentity);
            routeGuard.VerifyOrPinIdentity(sourceIdentity, sinkIdentity);
            void VerifyPnpRoute()
            {
                routeGuard.VerifyOrPinIdentity(
                    OwnedVirtualEndpoint.Inspect(source), OwnedVirtualEndpoint.Inspect(physical));
            }
            VerifyPnpRoute();

            // A default-role switch while this bridge routes virtual PCM
            // can bypass DSP or produce direct + processed audio at once.
            // Capture the baseline BEFORE opening any stream, then pin it
            // across every bounded reconnect; never change Windows defaults.
            defaultRouteFence.VerifyOrPin(enumerator);
            var expectedDefaultRoles = GetArg(args, "--expected-default-roles");
            if (args.Contains("--expected-default-roles") &&
                (!proveExternalAppRoute || string.IsNullOrWhiteSpace(expectedDefaultRoles) ||
                 !expectedDefaultRoles.StartsWith(
                     $"DEFAULT_RENDER_ROLES console={HashRenderId(sourceId)} multimedia={HashRenderId(sourceId)} communications=",
                     StringComparison.Ordinal) ||
                 ReadDefaultRoleHashes(enumerator) != expectedDefaultRoles))
                throw new InvalidOperationException("Approved default role tuple is not active; no audio opened.");
            routeGuard.RequireSafe();
            using var capture = new WasapiLoopbackCapture(source);
            var inputFormat = capture.WaveFormat;
            var outputFormat = EndpointMixFormat.Read(physical);
            // Capture the exact selected endpoint format epoch. A Windows
            // Sound control-panel change can keep an endpoint ID Active but
            // replace its mix format. The adapter/queue must never continue
            // interpreting PCM using stale channel order or sample width.
            var formatEpoch = routeGuard.VerifyOrPinFormats(
                EndpointMixFormat.Read(source), outputFormat, inputFormat);
            // Decode to native float32, run own DSP on ALL source channels,
            // then map explicit 5.1/7.1 speaker positions to a physical
            // front-stereo sink when needed. Unknown layouts fail closed.
            var adapter = new PcmFormatAdapter(inputFormat, outputFormat);
            // One reusable pair of scratch arrays per isolated route.
            // Reserve 500 ms of input outside WASAPI callbacks; an abnormal
            // larger callback fails closed rather than allocating on a
            // timing-sensitive audio thread. No source PCM is persisted.
            int maxCaptureFrames = checked(inputFormat.SampleRate / 2 + 16);
            var decodedScratch = new byte[checked(maxCaptureFrames *
                inputFormat.Channels * sizeof(float))];
            var outputScratch = new byte[
                adapter.RequiredOutputCapacity(maxCaptureFrames)];
            var clockController = new AdaptiveBufferClock();
            var processingTelemetry = new AudioProcessingTelemetry();
            // The owned tone test remains mono/stereo; the separate
            // Windows source process may supply a negotiated 5.1/7.1
            // format. Native DSP handles every source channel, then
            // the PCM adapter folds them into the selected stereo sink.
            if (ownTone && inputFormat.Channels is < 1 or > 2)
                throw new NotSupportedException(
                    "Owned physical-route tone proof requires mono or stereo source.");
            if (proveExternalAppRoute &&
                (inputFormat.Channels is 6 or 8) &&
                outputFormat.Channels != 2)
                throw new NotSupportedException(
                    "Independent 5.1/7.1 proof needs an actual front-stereo physical output.");

            using var engine = new NativeDsp(
                inputFormat.SampleRate, inputFormat.Channels, boost);
            float[] eqGains = new float[7];
            var eqText = GetArg(args, "--eq-db");
            if (eqText is not null)
            {
                var parts = eqText.Split(',');
                if (parts.Length != 7)
                    throw new ArgumentException("Expected seven comma-separated EQ dB values.");
                for (var i = 0; i < 7; i++)
                {
                    if (!float.TryParse(parts[i],
                            System.Globalization.NumberStyles.Float,
                            System.Globalization.CultureInfo.InvariantCulture,
                            out eqGains[i]) || !float.IsFinite(eqGains[i]) ||
                        eqGains[i] is < -10 or > 10)
                        throw new ArgumentException("EQ gains must be finite values from -10 to +10 dB.");
                }
            }
            DirectPhysicalRouteFence? eqRouteFence = null;
            if (eqTestBand != 0)
            {
                if (boost != 100 || inputFormat.Channels is < 1 or > 2 ||
                    outputFormat.Channels is < 1 or > 2 ||
                    monitorFrequency >= Math.Min(inputFormat.SampleRate, outputFormat.SampleRate) * 0.45 ||
                    (eqText is not null && !eqGains.SequenceEqual(DirectPhysicalEqComparison.CutFor(eqTestBand))))
                    throw new ArgumentException("Selective EQ proof requires 100% gain, mono/stereo and a flat or exact -4 dB band cut.");
                eqRouteFence = new DirectPhysicalRouteFence(physical);
                static string Stamp(WaveFormat f)
                {
                    var ext = f as WaveFormatExtensible;
                    return FormattableString.Invariant($"{f.SampleRate}/{f.Channels}/{f.BitsPerSample}/{f.BlockAlign}/{f.Encoding}/{ext?.ValidBitsPerSample}/{ext?.ChannelMask}/{ext?.SubFormat}");
                }
                var identity = HashRenderId(FormattableString.Invariant(
                    $"{Stamp(inputFormat)}|{Stamp(outputFormat)}|{physical.AudioEndpointVolume.MasterVolumeLevelScalar:R}"));
                Console.WriteLine($"EXTERNAL_EQ_CONFIGURATION frequencyHz={monitorFrequency} bandHz={eqTestBand} cutDb={(eqText is null ? 0 : -4)} routeSha256={identity}");
            }
            engine.ConfigureEqualizer(eqText is not null, eqGains);
            var liveControlQueue = new DspControlMailbox();
            using var playback = new WasapiOut(physical, AudioClientShareMode.Shared, true, 75);
            var playbackReader = new MonitoredRenderBuffer(
                outputFormat, TimeSpan.FromMilliseconds(250), () => pcmGate.IsOpen);
            // Console-only watchdog: detect a nominally Playing render path
            // that stopped consuming real, already buffered PCM.
            var renderProgressWatchdog = new RenderProgressWatchdog();
            playback.Init(playbackReader);

            // Optional LAB-only end-to-end observable. A second WASAPI
            // loopback reads the *physical* playback endpoint, never an
            // arbitrary microphone or remote stream.
            using var monitor = provePhysicalRoute
                ? new WasapiLoopbackCapture(physical) : null;
            using var toneStream = ownTone
                ? new RawSourceWaveStream(
                    new MemoryStream(PhysicalRouteTone.Create(inputFormat), writable: false),
                    inputFormat) : null;
            using var sourceToneOutput = ownTone
                ? new WasapiOut(source, AudioClientShareMode.Shared, true, 75) : null;
            var monitorGate = new object();
            var monitorStop = new CaptureStopReceipt();
            var captureStop = new CaptureStopReceipt();
            var renderStop = new CaptureStopReceipt();
            var toneStop = new CaptureStopReceipt();
            playback.PlaybackStopped += (_, e) =>
            {
                pcmGate.Close();
                renderStop.MarkStopped(e.Exception);
            };
            if (sourceToneOutput is not null)
                sourceToneOutput.PlaybackStopped += (_, e) => toneStop.MarkStopped(e.Exception);
            bool captureStarted = false, monitorStarted = false, playbackStarted = false, toneStarted = false;
            LoopbackToneVerifier? monitorVerifier = null;
            PcmFormatAdapter? monitorDecoder = null;
            Exception? monitorError = null;
            if (provePhysicalRoute)
            {
                if (monitor is null || (ownTone &&
                    (toneStream is null || sourceToneOutput is null)))
                    throw new InvalidOperationException("Lab physical-route initialization failed.");
                var recordedFormat = monitor.WaveFormat;
                if (!PcmFormatAdapter.IsSupported(recordedFormat) ||
                    recordedFormat.Channels is < 1 or > 2)
                    throw new NotSupportedException(
                        "Physical LAB monitor requires PCM16/PCM24/PCM32/float32 mono or stereo.");
                var floatMonitor = WaveFormat.CreateIeeeFloatWaveFormat(
                    recordedFormat.SampleRate, recordedFormat.Channels);
                monitorDecoder = new PcmFormatAdapter(recordedFormat, floatMonitor);
                monitorVerifier = new LoopbackToneVerifier(floatMonitor,
                    requireEverySpeakerLane: eqTestBand != 0, frequencyHz: monitorFrequency);
                int maxMonitorFrames = checked(recordedFormat.SampleRate / 2 + 16);
                var monitorScratch = new byte[checked(maxMonitorFrames *
                    recordedFormat.Channels * sizeof(float))];
                monitor.RecordingStopped += (_, e) =>
                {
                    if (e.Exception is not null)
                        Interlocked.CompareExchange(ref monitorError, e.Exception, null);
                    pcmGate.Close();
                    monitorStop.MarkStopped(e.Exception);
                };
                monitor.DataAvailable += (_, e) =>
                {
                    lock (monitorGate)
                    {
                        try
                        {
                            if (e.BytesRecorded > 0)
                            {
                                if (e.BytesRecorded / recordedFormat.BlockAlign > maxMonitorFrames)
                                    throw new InvalidDataException("Physical observer packet exceeds fixed scratch capacity.");
                                int decoded = monitorDecoder.DecodeInto(e.Buffer, e.BytesRecorded, monitorScratch);
                                monitorVerifier.Add(monitorScratch.AsSpan(0, decoded));
                            }
                        }
                        catch (Exception ex)
                        {
                            Interlocked.CompareExchange(ref monitorError, ex, null);
                            pcmGate.Close();
                        }
                    }
                };
                // External-app mode intentionally has NO owned toneStream or
                // tone WasapiOut. The old unconditional Init(null) aborted
                // every independent-source proof before EXTERNAL_SOURCE_READY.
                PhysicalRouteStimulus.Initialize(
                    ownTone, proveExternalAppRoute,
                    initializeOwnTone: () =>
                    {
                        if (sourceToneOutput is null || toneStream is null)
                            throw new InvalidOperationException(
                                "Internal tone mode is missing its sound source.");
                        sourceToneOutput.Init(toneStream);
                    });
            }

            long processedFrames = 0;
            long droppedFrames = 0;
            Exception? callbackError = null;
            capture.RecordingStopped += (_, e) =>
            {
                pcmGate.Close();
                captureStop.MarkStopped(e.Exception);
            };
            capture.DataAvailable += (_, e) =>
            {
                if (!pcmGate.IsOpen || captureStop.IsStopped || Volatile.Read(ref callbackError) is not null) return;
                long processingStart = Stopwatch.GetTimestamp();
                try
                {
                    if (e.BytesRecorded == 0) return;
                    // Never mutate NAudio's recycled event buffer. Native DSP
                    // receives an independent float32 copy even for PCM16 input.
                    int sourceFrames = e.BytesRecorded / inputFormat.BlockAlign;
                    if (sourceFrames > maxCaptureFrames)
                        throw new InvalidDataException(
                            "Unexpected >500 ms WASAPI capture packet; stop instead of allocating.");
                    int decodedLength = adapter.DecodeInto(
                        e.Buffer, e.BytesRecorded, decodedScratch);
                    // The ONLY reader and native-state writer is the PCM
                    // callback. The control worker publishes immutable data.
                    liveControlQueue.ApplyPending(engine);
                    engine.Process(decodedScratch, decodedLength, inputFormat.Channels);
                    int convertedLength = adapter.EncodeInto(
                        decodedScratch, decodedLength, outputScratch);
                    if (convertedLength == 0) return;
                    var admission = playbackReader.Enqueue(outputScratch.AsSpan(0, convertedLength),
                        Stopwatch.GetTimestamp(), liveControlQueue.LastAppliedRequestId);
                    if (admission == MonitoredRenderBuffer.Admission.Closed) return;
                    if (admission == MonitoredRenderBuffer.Admission.Dropped)
                    {
                        Interlocked.Add(ref droppedFrames, sourceFrames);
                        return;
                    }
                    Interlocked.Add(ref processedFrames, sourceFrames);
                    // Only the render reader, not enqueue, confirms the command.
                }
                catch (Exception error)
                {
                    // Managed exceptions must not escape a WASAPI callback;
                    // fail closed on the console thread and release endpoints.
                    Interlocked.CompareExchange(ref callbackError, error, null);
                    pcmGate.Close();
                    // This is a processing fault, NOT the RecordingStopped event.
                }
                finally
                {
                    // This is actual callback work time, not an acoustic
                    // end-to-end latency measurement or total process CPU.
                    processingTelemetry.Record(
                        Stopwatch.GetTimestamp() - processingStart,
                        e.BytesRecorded / inputFormat.BlockAlign,
                        inputFormat.SampleRate);
                }
            };

            using var shutdown = new ManualResetEventSlim(false);
            Exception? controlChannelError = null;
            void RequestStop()
            {
                pcmGate.Close();
                try { shutdown.Set(); } catch (ObjectDisposedException) { }
            }
            ConsoleCancelEventHandler cancel = (_, e) =>
            {
                e.Cancel = true;
                RequestStop();
            };
            Console.CancelKeyPress += cancel;
            try
            {
                Console.WriteLine("Experimental routing. System default device is NOT changed.");
                Console.WriteLine($"Source: {source.FriendlyName}");
                Console.WriteLine($"Output: {physical.FriendlyName}");
                Console.WriteLine($"DSP: {boost}% gain, own C++ engine, EQ " +
                    (eqText is null ? "disabled" : $"enabled ({eqText} dB)"));
                Console.WriteLine($"Formats: virtual {inputFormat}; physical {outputFormat}");
                Console.WriteLine("PCM16/PCM24/PCM32/float32 conversion + linear rate adaptation; matching channels, mono/stereo or explicit speaker-aware 5.1/7.1->stereo map.");
                Console.WriteLine("Reusable callback PCM scratch; maximum 500ms capture packet, no per-packet managed PCM buffer allocation.");
                Console.WriteLine("Press Ctrl+C to stop; this is not a shipped system driver.");
                if (args.Contains("--interactive-controls"))
                {
                    var consoleControls = new DspLiveConsoleControls(
                        liveControlQueue, boost, eqText is not null, eqGains, engine.SupportedEqMask);
                    // The background reader owns only a bounded command pipe.
                    // It never changes the native engine or device routing directly.
                    var controlReader = new Thread(() =>
                    {
                        try
                        {
                            string? command;
                            while ((command = DspLiveConsoleControls.ReadCommand(Console.In)) is not null)
                            {
                                // "stop" is a graceful, session-scoped shutdown
                                // request from the GUI. It never modifies an OS
                                // default endpoint or installs a driver.
                                if (DspLiveConsoleControls.IsStopCommand(command))
                                {
                                    Console.WriteLine("NATIVE_ROUTE_STOP_REQUESTED");
                                    RequestStop();
                                    break;
                                }
                                if (DspLiveConsoleControls.TryParseTaggedCommand(
                                    command, out long requestId, out var action))
                                {
                                    if (consoleControls.TryHandle(action, out _, requestId))
                                        Console.WriteLine($"NATIVE_CONTROL_QUEUED id={requestId}");
                                    else
                                        Console.WriteLine($"NATIVE_CONTROL_REJECTED id={requestId}");
                                }
                                else
                                {
                                    // Legacy lab CLI: unchanged, no receipt.
                                    consoleControls.TryHandle(command, out var status);
                                    Console.WriteLine(status);
                                }
                            }
                        }
                        catch (Exception ex) when (ex is IOException or InvalidDataException or ObjectDisposedException)
                        {
                            Interlocked.CompareExchange(ref controlChannelError, ex, null);
                        }
                        finally
                        {
                            // Interactive bridge is owned by its control
                            // channel; EOF must not leave orphaned audio.
                            RequestStop();
                        }
                    }) { IsBackground = true, Name = "LouderMe-Lab-Controls" };
                    controlReader.Start();
                    Console.WriteLine("LAB live controls: boost 100..300 | eq off | eq seven comma-separated dB values | reset");
                    Console.WriteLine($"LAB exact EQ capability mask=0x{engine.SupportedEqMask:X2}; unavailable bands require 0 dB.");
                    Console.WriteLine("Tagged GUI controls report applied only after processed PCM is admitted to the render queue.");
                    Console.WriteLine("Changes are applied on the next capture callback; no UI/console thread touches DSP.");
                }
                if (provePhysicalRoute)
                    Console.WriteLine(ownTone
                        ? "LAB: internally generated 2-second 440 Hz tone; physical loopback, 4-second window."
                        : $"LAB: awaiting 2-second {monitorFrequency} Hz from SEPARATE Windows application. " +
                          "Independent source app must start after EXTERNAL_SOURCE_READY; " +
                          "physical monitor has a 5-second total measurement window.");

                // Device activation itself can take time. Re-check the
                // pinned default-role tuple immediately before playback so
                // a mid-initialization switch never starts bridge audio.
                defaultRouteFence.VerifyOrPin(enumerator);
                VerifyPnpRoute();
                routeGuard.CheckFormat(formatEpoch, EndpointMixFormat.Read(source), EndpointMixFormat.Read(physical));
                routeGuard.RequireSafe();
                if (!pcmGate.IsOpen) throw new IOException("Control channel closed before activation.");
                // Even partially started clients require owned cleanup.
                playbackStarted = true;
                playback.Play();
                routeGuard.RequireSafe();
                captureStarted = true;
                capture.StartRecording();
                if (monitor is not null) { monitorStarted = true; monitor.StartRecording(); }
                routeGuard.RequireSafe();
                if (sourceToneOutput is not null) { toneStarted = true; sourceToneOutput.Play(); }
                routeGuard.RequireSafe();
                if (!pcmGate.IsOpen) throw new IOException("Stream stopped during route activation.");
                routeGuard.MarkAttemptActivated();
                // Stream activation ONLY. Does not claim third-party audio
                // entered the virtual endpoint, native gain reached speakers,
                // signed-driver readiness or acoustically measured output.
                if (!provePhysicalRoute)
                {
                    Console.WriteLine(args.Contains("--interactive-controls")
                        ? NativeRouteCapabilityWire.FormatReady(engine.SupportedEqMask) : "NATIVE_PCM_ROUTE_STARTED");
                    Console.Out.Flush();
                }
                // Flush readiness only AFTER both WASAPI captures are active.
                // The disposable VM runner starts the separate process only
                // after seeing this line; bridge NEVER synthesizes its tone.
                eqRouteFence?.Verify();
                if (proveExternalAppRoute)
                    Console.WriteLine("EXTERNAL_SOURCE_READY");
                var routeStarted = Stopwatch.GetTimestamp();
                long lastStats = routeStarted;
                long lastNotifiedControlId = 0;
                long lastFormatCheck = routeStarted;
                while (!shutdown.Wait(250))
                {
                    routeGuard.RequireSafe();
                    eqRouteFence?.Verify();
                    if (renderStop.IsStopped)
                        throw new AudioRouteRecoverableException("Physical renderer stopped before requested shutdown.");
                    if (Volatile.Read(ref monitorError) is Exception observerFault)
                        throw new IOException("Physical PCM loopback observer failed.", observerFault);
                    if (monitorStarted && monitorStop.IsStopped)
                        throw new IOException("Physical observer stopped before measurement completed.");
                    if (Volatile.Read(ref callbackError) is AudioRouteRecoverableException recoverable)
                        throw recoverable;
                    if (Volatile.Read(ref callbackError) is Exception processingFault)
                        throw new IOException("PCM bridge callback failed.", processingFault);
                    if (captureStop.IsStopped)
                        throw new AudioRouteRecoverableException(
                            "Virtual capture interrupted before requested stop.");
                    if (playback.PlaybackState != PlaybackState.Playing)
                        throw new AudioRouteRecoverableException(
                            "Selected physical audio playback stopped.");
                    try
                    {
                        if (source.State != DeviceState.Active ||
                            physical.State != DeviceState.Active)
                            routeGuard.RejectObservedDeviceChange();
                    }
                    catch (System.Runtime.InteropServices.COMException)
                    {
                        routeGuard.RejectObservedDeviceChange();
                    }
                    // Endpoint State==Active alone is insufficient: USB /
                    // Bluetooth / Windows Sound may renegotiate its mix
                    // format without changing MMDevice.ID. Poll metadata
                    // only on this console thread, never in WASAPI callback.
                    if (Stopwatch.GetElapsedTime(lastFormatCheck) >=
                        TimeSpan.FromSeconds(1))
                    {
                        // Check the three default-render roles BEFORE the
                        // immutable format epoch. If any role changes, stop
                        // both streams and forbid auto-reconnect (exit 76).
                        defaultRouteFence.VerifyOrPin(enumerator);
                        VerifyPnpRoute();
                        try
                        {
                            routeGuard.CheckFormat(formatEpoch,
                                EndpointMixFormat.Read(source),
                                EndpointMixFormat.Read(physical));
                        }
                        catch (System.Runtime.InteropServices.COMException)
                        {
                            routeGuard.RejectObservedDeviceChange();
                        }
                        catch (InvalidOperationException)
                        {
                            routeGuard.RejectObservedDeviceChange();
                        }
                        lastFormatCheck = Stopwatch.GetTimestamp();
                    }
                    // Evaluate deadline only AFTER checking faults and route health.
                    if (provePhysicalRoute &&
                        Stopwatch.GetElapsedTime(routeStarted) >=
                            TimeSpan.FromSeconds(proveExternalAppRoute ? 5 : 4))
                        break;
                    // A render device's real clock can run tens/hundreds of
                    // ppm faster/slower than the capture endpoint. Steer the
                    // output frame count gradually based on queue occupancy.
                    // Allow startup to settle before applying feedback.
                    var queue = playbackReader.Observe();
                    double queuedMs = queue.Retained * 1000.0 / outputFormat.SampleRate;
                    long observationTicks = Stopwatch.GetTimestamp();
                    if (renderProgressWatchdog.Observe(
                        observationTicks, queue.Enqueued, queue.Submitted,
                        queue.Retained, outputFormat.SampleRate, queue.Resets))
                        throw new AudioRouteRecoverableException(
                            "Physical render callbacks stalled or made insufficient progress with queued PCM; " +
                            "release both selected endpoints instead of hiding a stalled route.");
                    // Publish only actual FIFO payload after route/fault checks.
                    routeGuard.RequireSafe();
                    if (pcmGate.IsOpen && queue.SubmittedControlId > lastNotifiedControlId)
                    {
                        Console.WriteLine($"NATIVE_CONTROL_SUBMITTED id={queue.SubmittedControlId}");
                        lastNotifiedControlId = queue.SubmittedControlId;
                    }
                    long currentResets = queue.Resets;
                    double correctionPpm = clockController.ObserveTransport(
                        observationTicks, queue.Enqueued, queue.Retained,
                        currentResets, outputFormat.SampleRate);
                    adapter.SetRateAdjustmentPpm(correctionPpm);
                    if (Stopwatch.GetElapsedTime(lastStats) >= TimeSpan.FromSeconds(1))
                    {
                        var timing = processingTelemetry.Read();
                        var commands = liveControlQueue.Observe();
                        Console.WriteLine(
                            $"sourceFrames={Interlocked.Read(ref processedFrames)} " +
                            $"queuedPhysicalFrames={queue.Enqueued} " +
                            $"renderConsumedFrames={queue.Submitted} " +
                            $"droppedSourceFrames={Interlocked.Read(ref droppedFrames)} " +
                            $"queuedAudio={queuedMs:F1}ms (NOT acoustic latency) " +
                            $"clockCorrection={correctionPpm:+0.0;-0.0;0.0}ppm " +
                            $"callbackWorkToAudio={timing.WorkToAudioPercent:F1}% " +
                            $"worstCallback={timing.WorstWorkMs:F2}ms " +
                            $"overBudgetCallbacks={timing.OverBudgetChunks} " +
                            $"starvedRenderReads={queue.Starved} " +
                            $"overflows={queue.Overflows} " +
                            $"queueResets={currentResets} " +
                            $"flushedOutputFrames={queue.Flushed} " +
                            $"liveCommandsPublished={commands.Published} " +
                            $"liveCommandsApplied={commands.Applied} " +
                            $"liveCommandsSuperseded={commands.Superseded}");
                        if (queuedMs > 160)
                            Console.Error.WriteLine(
                                "WARNING: experimental render queue above 160 ms; " +
                                "clock compensation may be insufficient.");
                        lastStats = Stopwatch.GetTimestamp();
                    }
                }
            }
            finally
            {
                Console.CancelKeyPress -= cancel;
                pcmGate.Close();
                // Always attempt all owned stops, even if an earlier stop fails.
                // Stop render output first; a late capture callback cannot
                // keep playing PCM during a failed teardown.
                CaptureStopReceipt.StopAll(
                    playbackStarted ? () => playback.Stop() : null,
                    toneStarted ? () => sourceToneOutput!.Stop() : null,
                    captureStarted ? () => capture.StopRecording() : null,
                    monitorStarted ? () => monitor!.StopRecording() : null,
                    playbackStarted ? () => renderStop.RequireStopped(TimeSpan.FromSeconds(5)) : null,
                    toneStarted ? () => toneStop.RequireStopped(TimeSpan.FromSeconds(5)) : null,
                    captureStarted ? () => captureStop.RequireStopped(TimeSpan.FromSeconds(5)) : null,
                    monitorStarted ? () => monitorStop.RequireStopped(TimeSpan.FromSeconds(5)) : null);
            }
            // The bounded 4/5-second physical lab window may end between
            // periodic polls. A final live role check is mandatory before
            // claiming any virtual->physical proof, including no-source.
            routeGuard.RequireSafe();
            defaultRouteFence.VerifyOrPin(enumerator);
            VerifyPnpRoute();
            routeGuard.CheckFormat(formatEpoch, EndpointMixFormat.Read(source), EndpointMixFormat.Read(physical));
            eqRouteFence?.Verify();
            if (Volatile.Read(ref controlChannelError) is Exception channelFault)
                throw new IOException("Native control channel failed before confirmed shutdown.", channelFault);
            var finalQueue = playbackReader.Observe();
            var transport = PcmTransportReceipt.Validate(
                finalQueue.Enqueued, finalQueue.Submitted, finalQueue.Suppressed,
                finalQueue.Retained, finalQueue.Flushed, finalQueue.Resets);
            Console.WriteLine($"NATIVE_PCM_TRANSPORT_RECEIPT queued={transport.Enqueued} " +
                $"submitted={transport.Submitted} suppressed={transport.Suppressed} " +
                $"retained={transport.Retained} flushed={transport.Flushed}");
            if (Volatile.Read(ref callbackError) is Exception lateFault)
                throw new IOException("PCM callback failed before teardown completed.", lateFault);
            if (provePhysicalRoute && shutdown.IsSet)
                throw new IOException("Cancelled physical lab attempt cannot certify proof.");
            if (provePhysicalRoute)
            {
                if (monitorError is not null)
                    throw new IOException("Physical LAB observer failed.", monitorError);
                LoopbackToneVerifier.ToneEvidence physicalProof;
                lock (monitorGate)
                    physicalProof = monitorVerifier!.Evaluate();
                Console.WriteLine(
                    $"Physical LAB proof: frames={physicalProof.Frames} " +
                    $"RMS={physicalProof.Rms:F5} peak={physicalProof.Peak:F5} " +
                    $"matched{monitorFrequency}={physicalProof.MatchedAmplitude:F5} " +
                    $"coherence={physicalProof.Coherence:F3} " +
                    $"virtualProcessed={Interlocked.Read(ref processedFrames)} " +
                    $"physicalQueued={finalQueue.Enqueued} " +
                    $"renderConsumed={finalQueue.Submitted} " +
                    $"starvedRenderReads={finalQueue.Starved} " +
                    $"dropped={Interlocked.Read(ref droppedFrames)}");
                if (!physicalProof.Passed ||
                    Interlocked.Read(ref processedFrames) < inputFormat.SampleRate ||
                    finalQueue.Submitted < outputFormat.SampleRate ||
                    finalQueue.Submitted > finalQueue.Enqueued ||
                    Interlocked.Read(ref droppedFrames) != 0 ||
                    finalQueue.Resets != 0 || finalQueue.Suppressed != 0)
                {
                    Console.Error.WriteLine(
                        "FAIL: no matching lab tone reached the physical render loopback " +
                        "through the bridge, real WASAPI render consumed under a second of " +
                        "queued PCM, or the route reported inconsistent source frames. " +
                        "No native global sound proof.");
                    return 4;
                }
                if (eqTestBand != 0)
                {
                    var lanes = physicalProof.LaneMatchedAmplitudes
                        ?? throw new InvalidDataException("Selective EQ requires every physical speaker lane.");
                    Console.WriteLine("EXTERNAL_EQ_LANES frequencyHz=" + monitorFrequency + " amplitudes=" +
                        string.Join(",", lanes.Select(v => v.ToString("F6", System.Globalization.CultureInfo.InvariantCulture))));
                }
                Console.WriteLine(proveExternalAppRoute
                    ? "PASS: LAB independent source Windows process -> selected virtual endpoint -> " +
                      $"own C++ DSP -> separate physical WASAPI loopback {monitorFrequency} Hz identity. " +
                      "NOT general third-party/default-app audio proof or acoustic loudness."
                    : "PASS: isolated LAB 440 Hz virtual→native DSP→physical loopback route. " +
                      "This does NOT certify sound pressure, end-user audibility, " +
                      "other apps' routing, gain calibration or driver installation.");
            }
            routeGuard.RequireSafe();
            Console.WriteLine("Audio bridge stopped and endpoints released.");
            return 0;
        }
        catch (DefaultRenderRouteChangedException ex)
        {
            Console.Error.WriteLine(
                "Unsafe Windows route change: " + ex.Message);
            return 76; // terminal: fresh user approval required, NO retry
        }
        catch (AudioRouteRecoverableException ex)
        {
            if (continuity is { IsSafe: false })
            {
                Console.Error.WriteLine("Unsafe Windows route change during interruption; no retry.");
                return 76;
            }
            Console.Error.WriteLine("Recoverable LAB route interruption: " + ex.Message);
            return 75; // outer loop may retry, strictly bounded/opt-in
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"{ex.GetType().Name}: {ex.Message}");
            return 1;
        }
    }

    private static int ProbeVirtualEndpoint(
        IEnumerable<MMDevice> devices, string[] args, bool externalSource,
        bool speakerMap = false)
    {
        // Virtual ONLY: in external mode this process MUST NOT generate PCM,
        // open a render client or have any access to the physical speaker.
        // A separate process starts only after EXTERNAL_VIRTUAL_READY.
        if (!args.Contains("--confirm-experimental"))
            throw new ArgumentException("Probe requires explicit --confirm-experimental.");
        if (externalSource &&
            (args.Length != 4 ||
             args[0] != (speakerMap
                 ? "--probe-virtual-speaker-map" : "--probe-virtual-external") ||
             args[1] != "--source-id" || args[3] != "--confirm-experimental"))
            throw new ArgumentException(
                "Usage: --probe-virtual-external or --probe-virtual-speaker-map " +
                "--source-id EXACT_VIRTUAL_ID --confirm-experimental.");
        var sourceId = GetArg(args, "--source-id")
            ?? throw new ArgumentException("Probe requires --source-id.");
        var endpoints = devices.Where(d => d.ID == sourceId).Take(2).ToArray();
        if (endpoints.Length != 1)
            throw new InvalidOperationException("Selected virtual endpoint missing or ambiguous.");
        var endpoint = endpoints[0];
        var ownedIdentity = OwnedVirtualEndpoint.RequireSource(endpoint);

        using var capture = new WasapiLoopbackCapture(endpoint);
        var format = capture.WaveFormat;
        var epoch = new RouteFormatEpoch(format, format);
        // Poll exact source identity/state/mix format during the bounded
        // virtual proof; the independent source also has sticky notifications.
        void VerifyVirtual()
        {
            OwnedVirtualEndpoint.RequireSameSource(endpoint, ownedIdentity);
            if (endpoint.State != DeviceState.Active)
                throw new IOException("Virtual LAB endpoint no longer active.");
            var live = EndpointMixFormat.Read(endpoint);
            epoch.EnsureUnchanged(live, live);
        }
        void MeasureFor(TimeSpan interval)
        {
            var stop = Stopwatch.GetTimestamp() + (long)(interval.TotalSeconds * Stopwatch.Frequency);
            while (Stopwatch.GetTimestamp() < stop)
            {
                VerifyVirtual();
                Thread.Sleep(50);
            }
            VerifyVirtual();
        }
        // WASAPI endpoints may expose PCM16, packed PCM24, signed PCM32 or float32
        // virtual mix formats. Verify both via the same float32 tone evidence
        // without ever changing OS defaults or constructing a physical sink.
        var virtualPcm = new VirtualLoopbackProbePcm(format);

        // Existing self-tone path keeps its own two-second stimulus. In
        // external mode, no test tone or WasapiOut is constructed here.
        byte[]? audio = externalSource
            ? null : VirtualLoopbackProbePcm.CreateInternalTone(format);

        // In virtual-only mode, a 440Hz average is not sufficient:
        // every negotiated 5.1/7.1 speaker lane must contain the tone.
        // Physical monitoring intentionally keeps OS-mix-compatible mode.
        var verifier = speakerMap ? null : new LoopbackToneVerifier(
            virtualPcm.EvidenceFormat, requireEverySpeakerLane: true);
        // Maps 440+53*lane on an independently synthesized source.
        // The bridge itself never generates per-speaker pilot tones.
        var mapVerifier = speakerMap
            ? new VirtualSpeakerMapVerifier(virtualPcm.EvidenceFormat) : null;
        var sync = new object();
        Exception? callbackError = null;
        Exception? captureError = null;
        using var recordingStopped = new ManualResetEventSlim(false);
        capture.RecordingStopped += (_, e) =>
        {
            if (e.Exception is not null)
                Interlocked.CompareExchange(ref captureError, e.Exception, null);
            recordingStopped.Set();
        };
        capture.DataAvailable += (_, e) =>
        {
            lock (sync)
            {
                try
                {
                    if (e.BytesRecorded > 0)
                    {
                        if (mapVerifier is not null)
                            virtualPcm.AddPacket(mapVerifier, e.Buffer, e.BytesRecorded);
                        else
                            virtualPcm.AddPacket(verifier!, e.Buffer, e.BytesRecorded);
                    }
                }
                catch (Exception ex)
                {
                    Interlocked.CompareExchange(ref callbackError, ex, null);
                }
            }
        };
        using var playback = externalSource
            ? null : new WasapiOut(endpoint, AudioClientShareMode.Shared, true, 75);
        using var tone = audio is null ? null :
            new RawSourceWaveStream(new MemoryStream(audio, writable: false), format);
        if (!externalSource)
        {
            if (tone is null || playback is null)
                throw new InvalidOperationException("Owned LAB tone missing.");
            playback.Init(tone);
        }
        try
        {
            VerifyVirtual();
            capture.StartRecording();
            if (externalSource)
            {
                Console.WriteLine("EXTERNAL_VIRTUAL_READY");
                Console.Out.Flush();
                MeasureFor(TimeSpan.FromSeconds(5));
            }
            else
            {
                playback!.Play();
                MeasureFor(TimeSpan.FromSeconds(3));
            }
        }
        finally
        {
            playback?.Stop();
            capture.StopRecording();
        }
        if (!recordingStopped.Wait(TimeSpan.FromSeconds(3)))
            throw new IOException("Virtual WASAPI loopback did not confirm recording shutdown.");
        if (captureError is not null)
            throw new IOException("Virtual endpoint capture stopped with an error.", captureError);
        if (callbackError is not null)
            throw new IOException("Invalid virtual endpoint PCM packet.", callbackError);

        VerifyVirtual();
        if (mapVerifier is not null)
        {
            VirtualSpeakerMapVerifier.SpeakerMapEvidence positional;
            lock (sync) positional = mapVerifier.Evaluate();
            Console.WriteLine(FormattableString.Invariant(
                $"VIRTUAL_SPEAKER_MAP_PROOF frames={positional.Frames} channels={positional.Channels} minOwn={positional.MinOwnAmplitude:F6} maxLeakage={positional.MaxForeignAmplitude:F6}"));
            if (!positional.Passed)
            {
                Console.Error.WriteLine(
                    "FAIL: independent virtual speaker position signature missing, swapped or leaking.");
                return 3;
            }
            Console.WriteLine(
                "PASS: independent Windows process -> LouderMe virtual WASAPI positional speaker map. No physical output or DSP was opened.");
            return 0;
        }

        LoopbackToneVerifier.ToneEvidence evidence;
        lock (sync) evidence = verifier!.Evaluate();
        Console.WriteLine(FormattableString.Invariant(
            $"Virtual PCM proof: frames={evidence.Frames} RMS={evidence.Rms:F5} peak={evidence.Peak:F5} matched440={evidence.Matched440Amplitude:F5} coherence={evidence.Coherence:F3}"));
        if (externalSource)
            Console.WriteLine(FormattableString.Invariant(
                $"VIRTUAL_EXTERNAL_PROOF frames={evidence.Frames} matched440={evidence.Matched440Amplitude:F6} coherence={evidence.Coherence:F4} rms={evidence.Rms:F6} peak={evidence.Peak:F6}"));
        if (!evidence.Passed)
        {
            Console.Error.WriteLine(
                "FAIL: no matching 440 Hz tone in the virtual WASAPI loopback. " +
                "Unrelated energy, silence and synthetic driver tones do not qualify.");
            return 3;
        }
        Console.WriteLine(externalSource
            ? "PASS: independent Windows process -> LouderMe virtual WASAPI loopback 440 Hz identity. No physical output or DSP was opened."
            : "PASS: loopback PCM contained the specific generated 440 Hz tone (frequency-matched, phase-insensitive). This proves only the isolated LAB virtual endpoint signal. Physical playback and other applications remain unverified.");
        return 0;
    }

    private static string HashRenderId(string id) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(id)));

    private static string ReadDefaultRoleHashes(MMDeviceEnumerator enumerator)
    {
        var hashes = new List<string>();
        foreach (var role in new[] { Role.Console, Role.Multimedia, Role.Communications })
        {
            using var endpoint = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, role);
            if (endpoint is null || endpoint.State != DeviceState.Active || string.IsNullOrWhiteSpace(endpoint.ID))
                throw new InvalidOperationException("An active default render role is unavailable.");
            hashes.Add(HashRenderId(endpoint.ID));
        }
        return $"DEFAULT_RENDER_ROLES console={hashes[0]} multimedia={hashes[1]} communications={hashes[2]}";
    }

    private static string? GetArg(string[] args, string name)
    {
        var i = Array.IndexOf(args, name);
        return i < 0 || i >= args.Length - 1 ? null : args[i + 1];
    }

    // In-memory, hardware-free proof that real PCM16 packets can flow through
    // our native C++ DSP into the physical output's independent float32 rate.
    // This does NOT prove that an installed virtual driver supplies OS PCM.
    private static int CheckPipeline()
    {
        const int sourceRate = 44100;
        const int outputRate = 48000;
        const int channels = 2;
        const int framesPerPacket = 441;
        const int packetCount = 10;
        var adapter = new PcmFormatAdapter(
            new WaveFormat(sourceRate, 16, channels),
            WaveFormat.CreateIeeeFloatWaveFormat(outputRate, channels));
        using var engine = new NativeDsp(sourceRate, channels, 150);
        long framesOut = 0;
        double power = 0;
        long measuredSamples = 0;
        for (int packet = 0; packet < packetCount; packet++)
        {
            var input = new byte[framesPerPacket * channels * sizeof(short)];
            for (int i = 0; i < framesPerPacket; i++)
            {
                var frame = packet * framesPerPacket + i;
                var sample = (short)MathF.Round(0.1f * 32767f *
                    MathF.Sin(2f * MathF.PI * 440f * frame / sourceRate));
                for (int channel = 0; channel < channels; channel++)
                    BinaryPrimitives.WriteInt16LittleEndian(
                        input.AsSpan((i * channels + channel) * sizeof(short)),
                        sample);
            }

            byte[] dspInput = adapter.Decode(input, input.Length);
            engine.Process(dspInput, dspInput.Length, channels);
            byte[] physicalPcm = adapter.Encode(dspInput, dspInput.Length);
            if (physicalPcm.Length % (channels * sizeof(float)) != 0)
                throw new InvalidOperationException("Native pipeline lost output frame alignment.");
            framesOut += physicalPcm.Length / (channels * sizeof(float));
            if (packet < 2) continue; // Skip gain-smoother startup for RMS check.
            for (int offset = 0; offset < physicalPcm.Length; offset += sizeof(float))
            {
                float value = BinaryPrimitives.ReadSingleLittleEndian(
                    physicalPcm.AsSpan(offset));
                if (!float.IsFinite(value) || Math.Abs(value) > 1f)
                    throw new InvalidOperationException("Invalid native pipeline output sample.");
                power += value * value;
                measuredSamples++;
            }
        }
        double rms = Math.Sqrt(power / Math.Max(1, measuredSamples));
        if (Math.Abs(framesOut - outputRate / 10) > 2 || rms is < 0.095 or > 0.12)
            throw new InvalidOperationException(
                $"Native PCM16→DSP→48k float pipeline failed: frames={framesOut}, RMS={rms:F5}");
        Console.WriteLine(
            $"PASS: own native 150% DSP on PCM16 44.1k stereo → float32 48k; " +
            $"frames={framesOut}, RMS={rms:F5}; no Windows devices accessed.");
        CheckFullWidthPcm32Pipeline();
        return 0;
    }

    // Exercise the actual callback decode, native C++ gain/EQ, resample,
    // linked limiter and integer render encoder as one streaming chain.
    // Independently synthesize/measure signed codes; do not use our output
    // encoder as the source or decoder as the measurement oracle.
    private static void CheckFullWidthPcm32Pipeline()
    {
        foreach (var (sourceRate, sinkRate) in new[] { (44100, 48000), (96000, 48000) })
        {
            const int channels = 2;
            var source = new WaveFormat(sourceRate, 32, channels);
            var sink = new WaveFormatExtensible(sinkRate, 32, channels, false, 32, 0x3);
            double[] Run(int gain, bool cut)
            {
                var adapter = new PcmFormatAdapter(source, sink);
                using var engine = new NativeDsp(sourceRate, channels, gain);
                if (cut) engine.ConfigureEqualizer(true, new float[] { 0, 0, 0, -4, 0, 0, 0 });
                const int maximum = 1021;
                byte[] input = new byte[maximum * source.BlockAlign];
                byte[] decoded = new byte[input.Length];
                byte[] output = new byte[adapter.RequiredOutputCapacity(maximum)];
                int[] sizes = [1, 7, 439, 3, 1021, 113, 2, 511];
                var energy = new double[channels];
                int totalInput = sourceRate, emitted = 0, measured = 0;
                for (int frame = 0, packet = 0; frame < totalInput; packet++)
                {
                    int count = Math.Min(sizes[packet % sizes.Length], totalInput - frame);
                    for (int i = 0; i < count; i++)
                    for (int lane = 0; lane < channels; lane++)
                    {
                        // Different frequencies on each lane detect routing
                        // errors as well as target-band response.
                        int hz = lane == 0 ? 1000 : 4400;
                        int raw = (int)Math.Round(0.025 * 2147483648.0 *
                            Math.Sin(2 * Math.PI * hz * (frame + i) / sourceRate));
                        BinaryPrimitives.WriteInt32LittleEndian(
                            input.AsSpan((i * channels + lane) * 4), raw);
                    }
                    int decodedBytes = adapter.DecodeInto(input, count * source.BlockAlign, decoded);
                    engine.Process(decoded, decodedBytes, channels);
                    int written = adapter.EncodeInto(decoded, decodedBytes, output);
                    if (written % sink.BlockAlign != 0)
                        throw new InvalidOperationException("PCM32 native pipeline emitted a partial frame.");
                    for (int i = 0; i < written / sink.BlockAlign; i++, emitted++)
                    {
                        for (int lane = 0; lane < channels; lane++)
                        {
                            double value = BinaryPrimitives.ReadInt32LittleEndian(
                                output.AsSpan((i * channels + lane) * 4)) / 2147483648.0;
                            if (Math.Abs(value) > 0.10)
                                throw new InvalidOperationException("PCM32 native pipeline exceeded quiet peak bound.");
                            if (emitted >= sinkRate / 2)
                                energy[lane] += value * value;
                        }
                        if (emitted >= sinkRate / 2) measured++;
                    }
                    frame += count;
                }
                if (Math.Abs(emitted - sinkRate) > 2 || measured <= 0)
                    throw new InvalidOperationException("PCM32 native streaming duration changed.");
                return energy.Select(x => Math.Sqrt(x / measured)).ToArray();
            }
            var dry = Run(100, false);
            var wet = Run(275, false);
            var eq = Run(275, true);
            for (int lane = 0; lane < channels; lane++)
                if (dry[lane] is < 0.016 or > 0.019 ||
                    Math.Abs(wet[lane] / dry[lane] - 2.75) > 0.05)
                    throw new InvalidOperationException("Native PCM32 275% gain failed a lane.");
            double target = eq[0] / wet[0], control = eq[1] / wet[1];
            if (target is < 0.57 or > 0.70 || control is < 0.90 or > 1.06)
                throw new InvalidOperationException("Native PCM32 selective EQ failed target/control ratio.");
            Console.WriteLine($"PASS: actual C++ DSP signed PCM32 {sourceRate}->{sinkRate}, fragmented 275% gain and selective EQ; target={target:F3}, control={control:F3}; no device.");
        }
    }

    private static int CheckNative()
    {
        const int rate = 48000;
        const int channels = 2;
        // Native DLL smoke test without requiring a Windows audio device.
        using var engine = new NativeDsp(rate, channels, 150);
        byte[] pcm = new byte[rate / 10 * channels * sizeof(float)];
        for (var offset = 0; offset < pcm.Length; offset += sizeof(float))
            BinaryPrimitives.WriteSingleLittleEndian(pcm.AsSpan(offset), 0.1f);
        engine.Process(pcm, pcm.Length, channels);
        float sample = BinaryPrimitives.ReadSingleLittleEndian(pcm.AsSpan(pcm.Length - sizeof(float)));
        if (Math.Abs(sample - 0.15f) > 0.001f)
            throw new InvalidOperationException("Managed-to-native DSP gain test failed.");
        using var eqEngine = new NativeDsp(rate, channels, 100);
        eqEngine.ConfigureEqualizer(true, new float[] { 0, 0, 0, 8, 0, 0, 0 });
        byte[] tone = new byte[rate / 10 * channels * sizeof(float)];
        for (var frame = 0; frame < rate / 10; frame++)
        {
            float value = 0.02f * MathF.Sin(2f * MathF.PI * 1000f * frame / rate);
            for (var channel = 0; channel < channels; channel++)
                BinaryPrimitives.WriteSingleLittleEndian(
                    tone.AsSpan((frame * channels + channel) * sizeof(float)), value);
        }
        eqEngine.Process(tone, tone.Length, channels);
        double energy = 0;
        var count = 0;
        for (var frame = rate / 20; frame < rate / 10; frame++)
        {
            var v = BinaryPrimitives.ReadSingleLittleEndian(
                tone.AsSpan(frame * channels * sizeof(float)));
            energy += v * v;
            count++;
        }
        var level = Math.Sqrt(energy / count);
        if (level < 0.028)
            throw new InvalidOperationException("Managed native 1 kHz EQ response test failed.");
        Console.WriteLine($"Native Windows bridge P/Invoke: gain={sample:F3}, 1kHz EQ RMS={level:F4}; passed");
        return 0;
    }
}
