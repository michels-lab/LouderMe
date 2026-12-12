"""Fail-closed static contract for independent-source virtual-to-physical VM proof.

Unit checks are not device evidence: real proof requires a locally trusted
installed LAB driver and an isolated VM with actual WASAPI endpoints.
"""
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[3]
BRIDGE = ROOT / "native/windows-bridge/Program.cs"
APP = ROOT / "native/independent-tone/Program.cs"
RUNNER = ROOT / "native/virtual-driver/probe_independent_app_route.ps1"
LAB = ROOT / "native/virtual-driver/run_disposable_lab.ps1"
WORKFLOW = ROOT / ".github/workflows/native-physical-lab-manual.yml"

class IndependentSourceBoundaryTests(unittest.TestCase):
    def test_bridge_does_not_generate_stimulus_in_external_mode(self):
        text = BRIDGE.read_text()
        for fragment in (
            'bool proveExternalAppRoute = args.Contains("--probe-app-route")',
            'bool ownTone = args.Contains("--probe-route")',
            'using var toneStream = ownTone',
            'using var sourceToneOutput = ownTone',
            'if (proveExternalAppRoute)',
            'Console.WriteLine("EXTERNAL_SOURCE_READY")',
            'PASS: LAB independent source Windows process'
        ):
            self.assertIn(fragment, text)

    def test_standalone_source_is_not_the_audio_bridge_or_an_installer(self):
        text = APP.read_text()
        self.assertIn('class Program', text)
        self.assertIn('new WasapiOut(device, AudioClientShareMode.Shared', text)
        self.assertIn('OwnedVirtualEndpoint.RequireSource(device)', text)
        self.assertIn('OwnedVirtualEndpoint.RequireSameSource(current, sourceIdentity)', text)
        self.assertIn('EXTERNAL_APP_TONE_FINISHED', text)
        self.assertIn('CreateTone(WaveFormat format)', text)
        # A notification guard may explicitly ignore capture-device events.
        # Disallow actual capture activation, not the enum in that guard.
        for forbidden in ('AudioEngine', 'NativeDsp', 'WasapiCapture',
                          'WasapiLoopbackCapture', 'WaveInEvent',
                          'GetDefaultAudioEndpoint(DataFlow.Capture',
                          'EnumerateAudioEndPoints(DataFlow.Capture',
                          'SetDefault', 'pnputil', 'devcon', 'HttpClient'):
            self.assertNotIn(forbidden, text)
        self.assertIn('if (useDefault && flow != DataFlow.Capture) Fault()', text)
        self.assertIn('RequireCompletedPlayback(complete.IsSet,', text)
        self.assertIn('reader.Position, pcm.LongLength, format.BlockAlign', text)
        self.assertIn('frames={completedFrames}', text)

    def test_owned_virtual_identity_is_not_a_display_name(self):
        bridge = BRIDGE.read_text()
        app = APP.read_text()
        lab = LAB.read_text()
        identity = (ROOT / "native/windows-bridge/OwnedVirtualEndpoint.cs").read_text()
        preflight = (ROOT / "native/windows-bridge/RoutePreflight.cs").read_text()
        for marker in ("CM_Locate_DevNodeW", "CM_Get_Parent", "CM_Get_DevNode_PropertyW",
                       "endpoint.Properties.TryGetValue", "HashRoot", "HardwareId", "Service",
                       "Kind.Unknown", "RunSelfTests"):
            self.assertIn(marker, identity)
        self.assertIn("OwnedVirtualEndpoint.Inspect(device)", bridge)
        # Both selected identities now belong to the cross-attempt
        # continuity owner, rather than two freshly captured local values.
        self.assertIn("routeGuard.VerifyOrPinIdentity(sourceIdentity, sinkIdentity)", bridge)
        self.assertIn("OwnedVirtualEndpoint.Inspect(source), OwnedVirtualEndpoint.Inspect(physical)", bridge)
        self.assertLess(bridge.index("routeGuard.VerifyOrPinIdentity(sourceIdentity, sinkIdentity)"),
                        bridge.index("using var capture = new WasapiLoopbackCapture(source)"))
        self.assertLess(bridge.index("routeGuard.VerifyOrPinFormats("),
                        bridge.index("playback.Play();"))
        guard = (ROOT / "native/windows-bridge/RouteContinuityGuard.cs").read_text()
        for marker in ("_pinnedIdentity is { } pinned && pinned != observed",
                       "_pinnedIdentity ??= observed",
                       "CheckFormat(_pinnedMix, sourceMix, sinkMix)",
                       "CheckFormat(_pinnedCapture, actualCapture, sinkMix)",
                       "Replacement PnP path accepted on retry.",
                       "Changed mix/capture format accepted on retry.",
                       "Initial unactivated session allowed automatic retry."):
            self.assertIn(marker, guard)
        self.assertIn("continuity?.CanRetry != true", bridge)
        self.assertIn("routeGuard.MarkAttemptActivated()", bridge)
        self.assertLess(bridge.index("capture.StartRecording();"), bridge.index("routeGuard.MarkAttemptActivated()"))
        self.assertIn("OwnedVirtualEndpoint.RequireSameSource(endpoint, ownedIdentity)", bridge)
        self.assertIn("source.Identity.Type != OwnedVirtualEndpoint.Kind.OwnedLab", preflight)
        self.assertNotIn('!source.Name.Contains("LouderMe Virtual"', preflight)
        self.assertNotIn('!endpoint.FriendlyName.Contains("LouderMe Virtual"', bridge)
        self.assertIn("OwnedVirtualEndpoint.RequireSameSource(device, sourceIdentity)", app)
        self.assertIn("$createdInstance.ToUpperInvariant()", lab)
        self.assertIn("--resolve-owned-lab-endpoint", lab)
        self.assertNotIn("$friendly -match '(?i)LouderMe Virtual'", lab)
        self.assertLess(lab.index("--resolve-owned-lab-endpoint"), lab.index("'--probe-virtual'"))

    def test_runner_waits_for_bridge_ready_and_exact_app_exit(self):
        text = RUNNER.read_text()
        parser = (ROOT / "native/virtual-driver/PositiveSourceCheck.ps1").read_text()
        for marker in ('EXTERNAL_SOURCE_READY', 'independent-source-result-',
                       'physical_matched440_amplitude', '--probe-app-route',
                       'Test-LouderMePositiveSourceRoute', '-StdOut $all',
                       '-ExitCode $bridgeResult.ExitCode', '-SourceExitCode $sourceResult.ExitCode',
                       '-SourceStdOut $sourceOutput', 'separate'):
            self.assertIn(marker, text)
        for marker in ('EXTERNAL_APP_TONE_FINISHED', 'Physical LAB proof:',
                       'virtualProcessed=', 'physicalQueued=', 'renderConsumed=',
                       'starvedRenderReads=', 'dropped=',
                       'Test-LouderMePositiveSourceRoute'):
            self.assertIn(marker, parser)
        # A WASAPI source queue write is not physical output. The bridge
        # must meter real callback reads, while physical loopback validates
        # the signal separately (still not acoustic/SPL proof).
        bridge = BRIDGE.read_text()
        monitor = (ROOT / "native/windows-bridge/AudioQueueRecovery.cs").read_text()
        self.assertIn('physicalQueued=', bridge)
        self.assertIn('renderConsumed=', bridge)
        self.assertIn('var finalQueue = playbackReader.Observe()', bridge)
        self.assertIn('renderConsumed={finalQueue.Submitted}', bridge)
        self.assertIn('finalQueue.Submitted < outputFormat.SampleRate', bridge)
        self.assertIn('finalQueue.Suppressed != 0', bridge)
        self.assertIn('finalQueue.Retained, finalQueue.Flushed, finalQueue.Resets', bridge)
        self.assertIn('int read = Math.Min(data.Length, _count)', monitor)
        self.assertIn('_submitted += read / WaveFormat.BlockAlign', monitor)
        self.assertIn('_suppressed += read / WaveFormat.BlockAlign', monitor)
        self.assertIn('_flushed += _count / WaveFormat.BlockAlign', monitor)
        self.assertIn('snap.Submitted == observed', monitor)
        self.assertNotIn('flushSnapshotEstimate=', bridge)
        self.assertNotIn('physicalEmitted=', bridge)
        self.assertIn('$bridge.Process.HasExited', text)
        self.assertIn('$sourceResult.ExitCode -ne 0', text)
        self.assertIn('Get-CimInstance -ClassName Win32_ComputerSystem', text)
        self.assertIn('Stop-LouderMeLabChild -Child $child', text)
        helper = (ROOT / 'native/virtual-driver/LabProcessGuard.ps1').read_text()
        self.assertIn('$process.Kill($true)', helper)
        self.assertIn('$child.StandardError.ReadToEndAsync()', helper)
        self.assertIn('Receive-LouderMeLabChildOutput', text)
        self.assertIn('EXTERNAL_SOURCE_READY', text)
        self.assertNotIn('Stop-Process -Name', text)

    def test_live_control_receipt_follows_actual_render_payload(self):
        bridge = BRIDGE.read_text()
        ring = (ROOT / "native/windows-bridge/AudioQueueRecovery.cs").read_text()
        mailbox = (ROOT / "native/windows-bridge/DspLiveControls.cs").read_text()
        wire = (ROOT / "native/windows-bridge/NativeRouteCapabilityWire.cs").read_text()
        protocol = (ROOT / "desktop/src/LouderMeDesktop/NativeRouteControlProtocol.cs").read_text()
        self.assertIn("liveControlQueue.LastAppliedRequestId", bridge)
        self.assertNotIn("ConfirmPacketQueued", bridge)
        self.assertNotIn("LastQueuedRequestId", mailbox)
        self.assertNotIn("ConfirmPacketQueued", mailbox)
        self.assertIn("queue.SubmittedControlId > lastNotifiedControlId", bridge)
        self.assertIn("NATIVE_CONTROL_SUBMITTED id={queue.SubmittedControlId}", bridge)
        self.assertNotIn("NATIVE_CONTROL_APPLIED id=", bridge)
        self.assertIn("protocol=4 eqMask=", wire)
        self.assertIn("NATIVE_CONTROL_SUBMITTED id=", protocol)
        # The render-read path is the only writer of the receipt. Suppressed
        # payload returns before the receipt can advance; padding is not read.
        read = ring[ring.index("public int Read(Span<byte> data)"):ring.index("internal static void RunSelfTests()", ring.index("public int Read(Span<byte> data)"))]
        self.assertLess(read.index("_suppressed += read"), read.index("_submittedControlId = Math.Max"))
        self.assertLess(read.index("_submittedControlId = Math.Max"), read.index("_submitted += read"))
        self.assertIn("firstFrames = first / align", read)
        self.assertIn("wrappedFrames = (read - first) / align", read)
        enqueue = ring[ring.index("internal Admission Enqueue"):ring.index("public int Read(byte[]")]
        self.assertNotIn("_submittedControlId =", enqueue)
        self.assertIn(".Fill(controlId)", enqueue)
        # Executable .NET tests separately prove wrap, discard, suppression
        # and the actual C ABI native DSP -> ring -> render chain.
        for fixture in ("Admission forged render receipt", "Drop/flush acknowledged unrendered command",
                        "Suppressed payload acknowledged a command"):
            self.assertIn(fixture, ring)
        self.assertIn("Dropped native packet acknowledged control", mailbox)

    def test_silence_control_is_distinct_full_window_and_fail_closed(self):
        control = (ROOT / "native/virtual-driver/NoSourceControlCheck.ps1").read_text()
        runner = RUNNER.read_text()
        fixture = (ROOT / "native/virtual-driver/test_NoSourceControlCheck.ps1").read_text()
        for fragment in ("EXTERNAL_SOURCE_READY", "Physical LAB proof:",
                         "FAIL: no matching lab tone reached", "matched440",
                         "virtual", "physical", "stimulus_launched"):
            self.assertIn(fragment, control)
        self.assertIn("if ($ExpectNoSource)", runner)
        self.assertIn("Test-LouderMeNoSourceControl", runner)
        self.assertIn("return", runner)
        self.assertIn("Assert-Rejected", fixture)
        self.assertEqual(fixture.count("\nAssert-Rejected "), 25)
        self.assertIn("25 adversarial", fixture)
        self.assertIn("non-440 physical background RMS", fixture)
        self.assertIn("non-440 high transient peak", fixture)
        self.assertIn("impossible RMS versus peak", fixture)
        self.assertIn("second malformed physical measurement", fixture)
        self.assertIn("coherence above mathematical maximum", fixture)

    def test_separate_app_pcm_proven_at_virtual_endpoint_before_physical_audio(self):
        bridge = BRIDGE.read_text()
        script = (ROOT / "native/virtual-driver/probe_independent_virtual_pcm.ps1").read_text()
        lab = LAB.read_text()
        for token in (
            'if (args.Contains("--probe-virtual-external"))',
            'ProbeVirtualEndpoint(devices, args, externalSource: true)',
            'if (!externalSource)',
            'EXTERNAL_VIRTUAL_READY',
            'VIRTUAL_EXTERNAL_PROOF frames=',
            'PASS: independent Windows process -> LouderMe virtual WASAPI loopback',
            'Console.Out.Flush()',
            'recordingStopped.Wait(TimeSpan.FromSeconds(3))',
        ):
            self.assertIn(token, bridge)
        for token in (
            'Start-LouderMeLabChild -Executable',
            'DeferStdOutDrain',
            'EXTERNAL_VIRTUAL_READY',
            "'--probe-virtual-external'",
            "'--external-app-source'",
            'Receive-LouderMeLabChildOutput',
            'VIRTUAL_EXTERNAL_PROOF frames=',
            'virtual_endpoint_sha256',
            'source_binary_sha256',
            'physical_output_verified = $false',
            'global_windows_audio_verified = $false',
            'lab-session.lock',
            'Stop-LouderMeLabChild -Child $child',
        ):
            self.assertIn(token, script)
        for forbidden in ('--probe-app-route', '--probe-direct-gain',
                          'pnputil', 'devcon.exe', 'SetDefaultEndpoint',
                          "'--output-id'", 'RawSourceWaveStream'):
            self.assertNotIn(forbidden, script)
        self.assertIn("probe_independent_virtual_pcm.ps1", lab)
        virtual_ready = lab.index("probe_independent_virtual_pcm.ps1")
        physical_tone = lab.index("before physical tone")
        independent_route = lab.index("probe_independent_app_route.ps1")
        self.assertLess(virtual_ready, physical_tone)
        self.assertLess(virtual_ready, independent_route)
        self.assertIn("after independent virtual PCM", lab)
        self.assertIn("independent-virtual-source-proof.json", lab)
        native_ci=(ROOT / ".github/workflows/native-audio-engine-ci.yml").read_text()
        self.assertIn("probe_independent_virtual_pcm.ps1", native_ci)

    def test_virtual_surround_source_and_lane_integrity_are_required(self):
        root = ROOT / "native/virtual-driver"
        runner = (root / "probe_independent_virtual_pcm.ps1").read_text()
        parser = (root / "VirtualSourceCompletionCheck.ps1").read_text()
        fixture = (root / "test_VirtualSourceCompletionCheck.ps1").read_text()
        native = (ROOT / ".github/workflows/native-audio-engine-ci.yml").read_text()
        virtual = (ROOT / "native/windows-bridge/VirtualLoopbackProbePcm.cs").read_text()
        verifier = (ROOT / "native/windows-bridge/LoopbackToneVerifier.cs").read_text()
        bridge = BRIDGE.read_text()
        for token in ("VirtualSourceCompletionCheck.ps1",
                      "Test-LouderMeVirtualSourceCompletion",
                      "independent_source_channels = $sourceEvidence.channels",
                      "independent_source_frames = $sourceEvidence.frames"):
            self.assertIn(token, runner)
        for token in ("channels=(?<channels>1|2|6|8)",
                      "$markers.Count -ne 1", "$frames -gt 384000"):
            self.assertIn(token, parser)
        for token in ("@(1,2,6,8)", "ambiguous channels",
                      "invalid second completion", "odd frames"):
            self.assertIn(token, fixture)
        self.assertIn("test_VirtualSourceCompletionCheck.ps1", native)
        self.assertIn("requireEverySpeakerLane: true", bridge)
        self.assertIn("requireEverySpeakerLane: true", virtual)
        self.assertIn("0x60f", virtual)
        self.assertIn("0x63f", virtual)
        self.assertIn("mutedLane: silent", verifier)
        self.assertIn("_laneSine[channel]", verifier)

    def test_virtual_5_1_7_1_spatial_identity_is_enforced_before_physical_gain(self):
        source = (ROOT / "native/independent-tone/Program.cs").read_text()
        bridge = BRIDGE.read_text()
        positional = (ROOT / "native/windows-bridge/VirtualSpeakerMapVerifier.cs").read_text()
        vm = (ROOT / "native/virtual-driver/probe_independent_virtual_pcm.ps1").read_text()
        gate = (ROOT / "native/virtual-driver/IndependentGainCheck.ps1").read_text()
        parser = (ROOT / "native/virtual-driver/VirtualSpeakerMapCheck.ps1").read_text()
        fixture = (ROOT / "native/virtual-driver/test_VirtualSpeakerMapCheck.ps1").read_text()
        native_ci = (ROOT / ".github/workflows/native-audio-engine-ci.yml").read_text()
        for token in ('--speaker-map', 'SpeakerFrequency(channel)',
                      'EXTERNAL_APP_SPEAKER_MAP_FINISHED'):
            self.assertIn(token, source)
        self.assertIn('--probe-virtual-speaker-map', bridge)
        self.assertIn('mapVerifier.Evaluate()', bridge)
        for token in ('_sines', '_cosines', 'strongestAlien > own * 0.30',
                      'mutedLane: badLane', 'swappedLane: badLane'):
            self.assertIn(token, positional)
        for token in ('--probe-virtual-speaker-map', 'Test-LouderMeSpeakerMapSource',
                      'Test-LouderMeSpeakerMapReceiver', 'speaker_map_verified',
                      'Invoke-VirtualNoSourceControl after'):
            self.assertIn(token, vm)
        self.assertLess(vm.index('Test-LouderMeSpeakerMapReceiver'),
                        vm.index('Invoke-VirtualNoSourceControl after'))
        for token in ('speaker_map_verified -cne $true',
                      'speaker_map_max_leakage_amplitude'):
            self.assertIn(token, gate)
        for token in ('VIRTUAL_SPEAKER_MAP_PROOF', 'EXTERNAL_VIRTUAL_READY'):
            self.assertIn(token, parser)
        self.assertIn('speaker swap or full crossmix', fixture)
        self.assertIn('test_VirtualSpeakerMapCheck.ps1', native_ci)

    def test_virtual_only_positive_requires_no_source_windows_before_and_after(self):
        root = ROOT / "native/virtual-driver"
        runner = (root / "probe_independent_virtual_pcm.ps1").read_text()
        checker = (root / "VirtualSourceSilenceCheck.ps1").read_text()
        validator = (root / "IndependentGainCheck.ps1").read_text()
        harness = (root / "test_VirtualSourceSilenceCheck.ps1").read_text()
        for fragment in (
            'Invoke-VirtualNoSourceControl before',
            'Invoke-VirtualNoSourceControl after',
            "VirtualSourceSilenceCheck.ps1",
            "'--probe-virtual-external'",
            'virtual-no-source-$phase.json',
            'Write-LouderMeLabJsonOnce -Path $controlFile',
            '-TimeoutMs 16000',
        ):
            self.assertIn(fragment, runner)
        self.assertLess(runner.index("Invoke-VirtualNoSourceControl before"),
                        runner.index("$source = Start-LouderMeLabChild"))
        self.assertLess(runner.index("Invoke-VirtualNoSourceControl after"),
                        runner.index("$record = [ordered]@{"))
        for token in ("if ($ExitCode -ne 3)",
                      "EXTERNAL_VIRTUAL_READY",
                      "VIRTUAL_EXTERNAL_PROOF",
                      "'FAIL: no matching 440 Hz tone in the virtual WASAPI loopback.",
                      "$amplitude -gt 0.003"):
            self.assertIn(token, checker)
        self.assertIn("virtual-no-source-$controlPhase.json", validator)
        self.assertIn("if ($RequireVirtualProof)", validator)
        self.assertIn("bridge_rejected_for_no_tone", validator)
        self.assertIn("Test-LouderMeVirtualNoSource", harness)
        self.assertIn("Assert-Rejected 'lingering 440 Hz above silence threshold'", harness)
        ci = (ROOT / ".github/workflows/native-audio-engine-ci.yml").read_text()
        self.assertIn("test_VirtualSourceSilenceCheck.ps1", ci)
        self.assertIn("Assert-LouderMeVirtualPcmMetrics -Record $negative -Silence", validator)
        self.assertIn("Test-LouderMeVirtualPositiveSource", runner)
        self.assertIn("virtual_rms = $metrics.virtual_rms", runner)
        self.assertIn("virtual_peak = $metrics.virtual_peak", runner)
        self.assertIn("non-440 background energy", harness)
        self.assertIn("legacy missing energy proof", harness)

    def test_opt_in_default_source_binds_real_os_selection_and_manual_restore(self):
        source, bridge, probe, lab = (p.read_text() for p in (APP, BRIDGE, RUNNER, LAB))
        for token in ('--expected-default-id',
                      'GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia)',
                      'RequireRouteUnchanged()', 'EXTERNAL_APP_DEFAULT_MULTIMEDIA_SHA256=',
                      'RequireSameFormat(format, EndpointMixFormat.Read(device))',
                      'continuity.RequireSafe()', 'TestFormatContinuity()',
                      'TestPlaybackCompletion()',
                      'TestDefaultSelection()', 'CreateNotificationClient(useSynchronizationContext: false)'):
            self.assertIn(token, source)
        for token in ('--expected-default-roles', 'ReadDefaultRoleHashes(enumerator) != expectedDefaultRoles',
                      'Approved default role tuple is not active; no audio opened'):
            self.assertIn(token, bridge)
        self.assertIn('ExpectedDefaultSourceHash', probe)
        self.assertIn('--expected-default-roles', probe)
        self.assertIn('windows-default-multimedia', probe)
        self.assertIn('I_WILL_MANUALLY_SELECT_AND_RESTORE_VM_DEFAULT_PLAYBACK', lab)
        self.assertLess(lab.index("before manual default route selection"),
                        lab.index("-ExpectNoSource -ControlPhase before"))
        self.assertLess(lab.index("after final silence control"),
                        lab.index("after manual default restoration"))
        self.assertLess(lab.index("after manual default restoration"),
                        lab.index("before cleanup endpoint query"))
        self.assertGreater(lab.index("LAB_DEFAULT_SELECTED_MULTIMEDIA_SOURCE_100_150_GAIN=PASS"),
                           lab.index("if ($cleanupFailure) { throw $cleanupFailure }"))
        self.assertGreater(lab.index("default-route-session-proof.json"),
                           lab.index("if ($cleanupFailure) { throw $cleanupFailure }"))
        self.assertIn("-Restored $restoredDefaultRoles -AfterCleanup $afterCleanupRoles", lab)
        self.assertNotIn("I_WILL_MANUALLY_SELECT_AND_RESTORE_VM_DEFAULT_PLAYBACK", WORKFLOW.read_text())
        for text in (source, bridge, lab, probe):
            self.assertNotIn("SetDefaultEndpoint(", text)
            self.assertNotIn("SetDefaultAudioEndpoint(", text)

    def test_fresh_format_observations_have_one_disposing_owner(self):
        helper = (ROOT / "native/windows-bridge/EndpointMixFormat.cs").read_text()
        for marker in ("Observe(endpoint.CreateAudioClient, static client => client.MixFormat)",
                       "using var client = open();", "return read(client);",
                       "Injected format query failure", "opened != closed"):
            self.assertIn(marker, helper)
        for path in (BRIDGE, APP,
                     ROOT / "native/windows-bridge/DirectPhysicalRouteFence.cs",
                     ROOT / "native/windows-bridge/DirectPhysicalDspProbe.cs",
                     ROOT / "desktop/src/LouderMeDesktop/NativeDirectAudio.cs"):
            source = path.read_text()
            self.assertNotIn(".AudioClient.MixFormat", source)
            self.assertIn("EndpointMixFormat.Read(", source)
        self.assertIn("EndpointMixFormat.RunSelfTests()", BRIDGE.read_text())
        self.assertIn("EndpointMixFormat.RunSelfTests()", APP.read_text())
        self.assertIn('Link="EndpointMixFormat.cs"',
                      (APP.parent / "LouderMeIndependentTone.csproj").read_text())

    def test_render_endpoint_collection_and_all_materialized_wrappers_are_owned(self):
        helper = (ROOT / "native/windows-bridge/RenderEndpointSnapshot.cs").read_text()
        for marker in ("using var collection = open();", "items.Add(at(collection, i));",
                       "ReleaseAll(items)", "for (int i = items.Count - 1; i >= 0; i--)",
                       "Injected endpoint materialization failure"):
            self.assertIn(marker, helper)
        for path in (BRIDGE, APP,
                     ROOT / "desktop/src/LouderMeDesktop/AudioDeviceController.cs",
                     ROOT / "desktop/src/LouderMeDesktop/NativeRouteSession.cs"):
            source = path.read_text()
            self.assertNotIn(".EnumerateAudioEndPoints(", source)
            self.assertIn("RenderEndpointSnapshot.ReadActive(", source)
        self.assertIn('using var endpoint = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, role)', BRIDGE.read_text())
        self.assertIn("RenderEndpointSnapshot.RunSelfTests()", BRIDGE.read_text())
        self.assertIn("RenderEndpointSnapshot.RunSelfTests()", APP.read_text())

    def test_final_default_route_bundle_is_bound_and_revalidated_after_cleanup(self):
        root = ROOT / "native/virtual-driver"
        lab = LAB.read_text()
        gate = (root / "IndependentGainCheck.ps1").read_text()
        evidence = (root / "LabEvidenceDirectory.ps1").read_text()
        tests = (root / "test_IndependentGainCheck.ps1").read_text()
        self.assertLess(lab.index("$measurementDigests = Get-LouderMeLabEvidenceDigests"),
                        lab.index("$ratio = Test-LouderMeIndependentGain"))
        after_cleanup = lab.index("if ($cleanupFailure) { throw $cleanupFailure }")
        verify_bundle = lab.index("[void](Test-LouderMeDefaultRouteBundle")
        self.assertLess(after_cleanup, verify_bundle)
        self.assertLess(verify_bundle, lab.index("default-route-session-proof.json"))
        self.assertLess(verify_bundle, lab.index("LAB_ROUTE_INDEPENDENT_APP_100_150_GAIN=PASS"))
        for token in ("-RequireVirtualProof", "Receipt.evidence_sha256",
                      "ExpectedKitSourceSha", "Stored gain ratio differs",
                      "Default cleanup fingerprint mismatch"):
            self.assertIn(token, gate)
        for token in ("[IO.FileShare]::Read", "[IO.FileAttributes]::ReparsePoint",
                      "virtual-no-source-before.json", "virtual-no-source-after.json"):
            self.assertIn(token, evidence)
        self.assertIn("rehashing ineffective gain cannot bypass numeric gate", tests)
        self.assertIn("duplicate case-alias intake field despite new digests", tests)

    def test_disposable_vm_and_explicit_manual_audio_proof_mandatory(self):
        text = LAB.read_text()
        self.assertIn('probe_independent_app_route.ps1', text)
        self.assertIn('-ExpectNoSource -ControlPhase before', text)
        self.assertIn('-ExpectNoSource -ControlPhase after', text)
        self.assertIn('no-source-control-before.json', text)
        self.assertIn('no-source-control-after.json', text)
        self.assertIn('IndependentToneDll', text)
        self.assertIn('IndependentGainCheck.ps1', text)
        self.assertIn('Test-LouderMeIndependentGain -EvidenceDir $evidence', text)
        self.assertIn('independent-app-boost-ratio.txt', text)
        gain = (ROOT / 'native/virtual-driver/IndependentGainCheck.ps1').read_text()
        self.assertIn('independent-source-result-$boost.json', gain)
        self.assertIn('$ratio -lt 1.30 -or', gain)
        self.assertIn('$ratio -gt 1.70', gain)
        y = WORKFLOW.read_text()
        self.assertIn('independent_tone_dll:', y)
        self.assertIn('self-hosted, Windows, X64, louderme-isolated-audio-lab', y)
        self.assertIn('I_ACCEPT_DISPOSABLE_WINDOWS_VM_DRIVER_TEST', y)
        self.assertNotIn('runs-on: windows-latest', y)

if __name__ == "__main__":
    unittest.main()
