"""Fast source-derivation guards; real Microsoft sample integration runs in CI."""
import importlib.util
import pathlib
import unittest

HERE = pathlib.Path(__file__).resolve().parent
SPEC = importlib.util.spec_from_file_location(
    "prepare_sysvad", HERE.parent / "prepare_sysvad.py"
)
MODULE = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(MODULE)


class DriverSourceDerivationTests(unittest.TestCase):
    def test_only_one_render_and_no_capture(self):
        sample = (
            "SpeakerMiniports =\n{\n"
            "    ENDPOINT_OFFLOAD_SUPPORTED,\n};\n"
            "PENDPOINT_MINIPAIR  g_RenderEndpoints[] = {\n"
            " &SpeakerMiniports,\n &SpeakerHpMiniports,\n};\n"
            "#define g_cRenderEndpoints (SIZEOF_ARRAY(g_RenderEndpoints))\n"
            "PENDPOINT_MINIPAIR  g_CaptureEndpoints[] = {\n"
            " &MicInMiniports,\n &MicArray1Miniports,\n};\n"
            "#define g_cCaptureEndpoints (SIZEOF_ARRAY(g_CaptureEndpoints))\n"
        )
        actual = MODULE.patch_minipairs(sample)
        self.assertIn("ENDPOINT_LOOPBACK_SUPPORTED", actual)
        render = actual.split("g_RenderEndpoints[]", 1)[1].split("};", 1)[0]
        self.assertEqual(render.count("&SpeakerMiniports"), 1)
        self.assertNotIn("SpeakerHp", render)
        self.assertIn("g_cCaptureEndpoints = 0", actual)
        self.assertIn("nullptr", actual)

    def test_reject_upstream_endpoint_drift(self):
        with self.assertRaises(ValueError):
            MODULE.patch_minipairs("g_RenderEndpoints[] = {unknown};")

    def test_inf_keeps_only_speaker_interfaces_and_unique_hwid(self):
        sample = r'''%SYSVAD_SA.DeviceDesc%=SYSVAD_SA, Root\sysvad_ComponentizedAudioSample
[SYSVAD_SA.NT.Interfaces]
AddInterface=%KSCATEGORY_AUDIO%,%KSNAME_WaveSpeaker%,SYSVAD.I.WaveSpeaker
AddInterface=%KSCATEGORY_AUDIO%,%KSNAME_TopologySpeaker%,SYSVAD.I.TopologySpeaker
AddInterface=%KSCATEGORY_CAPTURE%,%KSNAME_WaveMicIn%,SYSVAD.I.WaveMicIn
[SYSVAD_SA.NT.Services]
AddService=sysvad_componentizedaudiosample,0x00000002,sysvad_ComponentizedAudioSample_Service_Inst
[sysvad_ComponentizedAudioSample_Service_Inst]
[Strings]
ProviderName = "TODO-Set-Provider"
MfgName      = "TODO-Set-Manufacturer"
SYSVAD_SA.DeviceDesc="Virtual Audio Device (WDM) - Tablet Sample"
SYSVAD_ComponentizedAudioSample.SvcDesc="Virtual Audio Device (WDM) - Tablet Sample Driver"
SYSVAD.WaveSpeaker.szPname="SYSVAD Wave Speaker"
SYSVAD.TopologySpeaker.szPname="SYSVAD Topology Speaker"
'''
        actual = MODULE.patch_inf(sample, False)
        self.assertIn(MODULE.HARDWARE_ID, actual)
        self.assertIn(MODULE.SERVICE_NAME, actual)
        self.assertIn("LouderME Virtual Speaker", actual)
        interfaces = actual.split("[SYSVAD_SA.NT.Interfaces]", 1)[1].split(
            "[SYSVAD_SA.NT.Services]", 1
        )[0]
        self.assertEqual(interfaces.count("AddInterface="), 2)
        self.assertNotIn("WaveMicIn", interfaces)

    def test_extension_is_explicitly_not_for_installation(self):
        sample = (
            r"Root\sysvad_ComponentizedAudioSample" + "\n"
            'ExtendedFriendlyName = "SYSVAD (with APO Extensions)"'
        )
        result = MODULE.patch_inf(sample, True)
        self.assertIn("NOT FOR INSTALL", result)
        self.assertIn(MODULE.HARDWARE_ID, result)

    def test_no_disk_recording_or_demo_generated_tone(self):
        sample = (
            "DWORD g_DoNotCreateDataFiles = 1;\n"
            "DWORD g_DisableToneGenerator = 0;\n"
            '    { NULL, L"DoNotCreateDataFiles", &g_DoNotCreateDataFiles },\n'
        )
        actual = MODULE.patch_adapter(sample)
        self.assertIn("g_DoNotCreateDataFiles = 1", actual)
        self.assertIn("g_DisableToneGenerator = 1", actual)
        self.assertNotIn('L"DoNotCreateDataFiles"', actual)

    def test_louderme_speaker_pin_advertises_actual_51_71_mix_formats(self):
        # The real pinned speakerwavtable is exercised by the source-derivation
        # CI. A minimal table fixture protects the exact patch contract here.
        source = """
#define SPEAKER_DEVICE_MAX_CHANNELS                 2       // Max Channels.
#define SPEAKER_HOST_MAX_CHANNELS                   2       // Max Channels.
#define SPEAKER_HOST_MAX_BITS_PER_SAMPLE            16      // Max Bits Per Sample
#define SPEAKER_MAX_INPUT_SYSTEM_STREAMS            6
#define SPEAKER_MAX_OUTPUT_LOOPBACK_STREAMS         MAX_OUTPUT_LOOPBACK_STREAMS
KSDATAFORMAT_WAVEFORMATEXTENSIBLE SpeakerAudioEngineSupportedDeviceFormats[] =
{
    { // original
        { 0 }
    }
};
KSDATAFORMAT_WAVEFORMATEXTENSIBLE SpeakerHostPinSupportedDeviceFormats[] =
{
    { // original stereo 48k
        { 0 }
    }
};
MODE_AND_DEFAULT_FORMAT SpeakerHostPinSupportedDeviceModes[] =
{
    { STATIC_AUDIO_SIGNALPROCESSINGMODE_DEFAULT,
      &SpeakerHostPinSupportedDeviceFormats[3].DataFormat }
};
KSDATARANGE_AUDIO SpeakerPinDataRangesStream[] =
{
    { sizeof(KSDATARANGE_AUDIO) },
    { sizeof(KSDATARANGE_AUDIO) },
    { sizeof(KSDATARANGE_AUDIO) }
};
PKSDATARANGE SpeakerPinDataRangePointersStream[] =
{
    PKSDATARANGE(&SpeakerPinDataRangesStream[0]),
    PKSDATARANGE(&PinDataRangeAttributeList),
};
PKSDATARANGE SpeakerPinDataRangePointersOffloadStream[] =
{
    PKSDATARANGE(&SpeakerPinDataRangesStream[1]),
    PKSDATARANGE(&PinDataRangeAttributeList),
};
PKSDATARANGE SpeakerPinDataRangePointersLoopbackStream[] =
{
    PKSDATARANGE(&SpeakerPinDataRangesStream[2])
};
"""
        patched = MODULE.patch_speaker_wavtable(source)
        self.assertIn("SPEAKER_HOST_MAX_CHANNELS                   8", patched)
        self.assertIn("SPEAKER_HOST_MAX_BITS_PER_SAMPLE            32", patched)
        self.assertIn("SPEAKER_MAX_INPUT_SYSTEM_STREAMS            1", patched)
        self.assertIn("SPEAKER_MAX_OUTPUT_LOOPBACK_STREAMS         1", patched)
        with self.assertRaises(ValueError):
            MODULE.patch_speaker_wavtable(source.replace("SPEAKER_MAX_INPUT_SYSTEM_STREAMS            6",
                                                       "SPEAKER_MAX_INPUT_SYSTEM_STREAMS            2"))
        import re
        # Each table gets 72 new exact formats; stereo16 stock entries
        # remain untouched. Check every combination, not just a count.
        self.assertEqual(patched.count("LouderME LAB explicit"), 144)
        for channels, mask in ((1, 4), (2, 3), (6, 0x3F), (6, 0x60F), (8, 0x63F)):
            for rate in (44100, 48000, 96000):
                for subtype, bits, valid in (("pcm16", 16, 16), ("pcm24", 24, 24),
                                             ("pcm24in32", 32, 24), ("pcm32", 32, 32),
                                             ("float32", 32, 32)):
                    marker = f"LouderME LAB explicit {channels}ch {rate}Hz {subtype} {bits}/{valid} mask 0x{mask:X}"
                    self.assertEqual(patched.count(marker), 0 if channels == 2 and bits == 16 else 2)
        self.assertEqual(patched.count("LouderME LAB range "), 14)
        for lane in ("host", "loopback"):
            for channels in (1, 2, 6, 8):
                self.assertIn(f"LouderME LAB range {lane} {channels}ch IEEE_FLOAT", patched)
                if channels != 8:
                    self.assertIn(f"LouderME LAB range {lane} {channels}ch PCM", patched)
        def pointers(name):
            return patched.split(name + "[]", 1)[1].split("};", 1)[0]
        host = pointers("SpeakerPinDataRangePointersStream")
        loop = pointers("SpeakerPinDataRangePointersLoopbackStream")
        offload = pointers("SpeakerPinDataRangePointersOffloadStream")
        self.assertEqual(re.findall(r"SpeakerPinDataRangesStream\[(\d+)\]", host), ["0", *map(str, range(3, 10))])
        self.assertEqual(host.count("PinDataRangeAttributeList"), 8)
        self.assertEqual(re.findall(r"SpeakerPinDataRangesStream\[(\d+)\]", loop), ["2", *map(str, range(10, 17))])
        self.assertNotIn("PinDataRangeAttributeList", loop)
        self.assertEqual(re.findall(r"SpeakerPinDataRangesStream\[(\d+)\]", offload), ["1"])
        self.assertEqual(offload.count("PinDataRangeAttributeList"), 1)
        with self.assertRaises(ValueError):
            MODULE.patch_speaker_wavtable(source.replace("SpeakerPinDataRangePointersLoopbackStream", "UnexpectedPin"))
        self.assertIn("&SpeakerHostPinSupportedDeviceFormats[3].DataFormat", patched)
        with self.assertRaises(ValueError):
            MODULE.patch_speaker_wavtable(patched)
        with self.assertRaises(ValueError):
            MODULE.patch_speaker_wavtable(source.replace(
                "SPEAKER_HOST_MAX_CHANNELS                   2",
                "SPEAKER_HOST_MAX_CHANNELS                   3"))
        parser = (HERE.parent / "prepare_sysvad.py").read_text()
        self.assertIn('"EndpointsCommon/speakerwavtable.h": patch_speaker_wavtable', parser)
        self.assertIn('"lab_speaker_surround_format_table_source": True', parser)

    def test_frame_clock_helper_is_bounded_and_pinned(self):
        source = (HERE.parent / "LouderMeLabFrameClock.h").read_text()
        self.assertIn("class LouderMeLabFrameClock final", source)
        self.assertIn("averageBytesPerSecond / blockAlign", source)
        self.assertIn("scaledFrames / 1000ULL", source)
        self.assertIn("wholeFrames > maxWholeFrames", source)
        self.assertIn("framesPerSecond / 4ULL", source)
        self.assertIn("*fractionalFrameMillis = 0;", source)
        self.assertIn("fractionalFrameMillis", source)
        self.assertNotIn("new ", source)
        self.assertNotIn("ExAllocatePool", source)
        parser = (HERE.parent / "prepare_sysvad.py").read_text()
        self.assertIn('"LouderMeLabFrameClock.h": (b"fractionalFrameMillis"', parser)
        self.assertIn('"lab_frame_accurate_dma_clock": True', parser)

    def test_relay_uses_bounded_per_miniport_nonpaged_fifo(self):
        header = (HERE.parent / "LouderMeLabPcmRelay.h").read_text()
        self.assertIn("KSPIN_LOCK m_Lock", header)
        self.assertIn("Capacity = 65376", header)
        self.assertIn("m_ChannelMask == CanonicalMask(format)", header)
        self.assertIn("m_ChannelMask = CanonicalMask(format)", header)
        self.assertIn("channels == 6", header)
        self.assertIn("channels == 8", header)
        self.assertIn("format->Format.cbSize >= 22", header)
        self.assertNotIn("sizeof(WAVEFORMATEXTENSIBLE) -", header)
        self.assertIn("KSDATAFORMAT_SUBTYPE_IEEE_FLOAT", header)
        self.assertIn("KSDATAFORMAT_SUBTYPE_PCM", header)
        self.assertIn("bytes % format->Format.nBlockAlign != 0", header)
        self.assertIn("m_HaveFormat = FALSE", header)
        self.assertIn("nAvgBytesPerSec", header)
        self.assertIn("POOL_FLAG_NON_PAGED", header)
        self.assertIn("KeAcquireSpinLock", header)
        self.assertIn("RtlSecureZeroMemory", header)
        self.assertIn("RtlZeroMemory(output, bytes)", header)
        self.assertIn("m_Count -= take", header)
        self.assertIn("m_Count += bytes", header)
        self.assertIn("SameFormat(format)", header)
        self.assertIn("m_SampleKind == SampleKind(format)", header)
        self.assertIn("m_ValidBits == ValidBits(format)", header)
        self.assertIn("format->dwChannelMask", header)
        self.assertIn("format->Samples.wValidBitsPerSample", header)
        # The common full-width guard now covers float AND integer PCM;
        # only integer 24-in-32 may differ. Runtime C++ negative vectors
        # independently exercise malformed float and partial integer widths.
        self.assertIn("format->Samples.wValidBitsPerSample != format->Format.wBitsPerSample", header)
        self.assertIn("!(pcm && format->Format.wBitsPerSample == 32 &&", header)
        self.assertIn("format->Samples.wValidBitsPerSample == 24", header)
        self.assertNotIn("m_Tag != format->Format.wFormatTag", header)
        self.assertNotIn("CreateFile", header)
        self.assertNotIn("KeWaitFor", header)
        self.assertNotIn("GenerateSine", header)

    def test_relay_kernel_derivation_rejects_upstream_drift(self):
        sample_header = (
            "#define _SYSVAD_MINWAVERT_H_\n"
            "    CONSTRICTOR_OPTION                  m_LoopbackProtection;\n"
            "public:\n    DECLARE_PROPERTYHANDLER(Get_SoundDetectorSupportedPatterns);"
        )
        result = MODULE.patch_minwavert_header(sample_header)
        self.assertIn('#include "LouderMeLabPcmRelay.h"', result)
        self.assertIn("LouderMeLabPcmRelay                 m_LouderMeRelay", result)
        self.assertIn("m_LoopbackProtection != CONSTRICTOR_OPTION_DISABLE", result)
        self.assertIn("m_MixDrmRights.CopyProtect", result)
        self.assertIn("m_ulLoopbackAllocated == 0", result)
        self.assertIn("m_LouderMeRelay.Reset();", result)
        self.assertEqual(result.count("m_LouderMeRelay.Reset();"), 2)
        self.assertIn("m_LouderMeRelay.Publish(pcm, bytes, format);", result)
        self.assertIn("m_LouderMeRelay.Consume(pcm, bytes, format);", result)
        self.assertIn("m_SystemStreams[0] != stream", result)
        self.assertIn("RtlZeroMemory(pcm, bytes)", result)
        with self.assertRaises(ValueError):
            MODULE.patch_minwavert_header(sample_header.replace(
                "m_LoopbackProtection;", "m_InvalidLoopbackProtection;"
            ))

    def test_kernel_stream_publishes_only_consumed_render_and_reads_loopback(self):
        before = (
            '#include "minwavertstream.h"\n'
            "NTSTATUS CMiniportWaveRTStream::Init\n{\n"
            "            ntStatus = m_ToneGenerator.Init(toneFrequency, toneAmplitudeDouble, toneDCOffsetDouble, toneInitialPhaseDouble, m_pWfExt);\n"
            "}\n"
            "VOID CMiniportWaveRTStream::SetState\n{\n"
            "            m_ullLinearPosition = 0;\n"
            "}\n"
            "VOID CMiniportWaveRTStream::UpdatePosition\n{\n"
            "    ULONG ByteDisplacement = ((m_ulDmaMovementRate * TimeElapsedInMS) + m_byteDisplacementCarryForward) / 1000 ;\n"
            "    m_byteDisplacementCarryForward = ((m_ulDmaMovementRate * TimeElapsedInMS) + m_byteDisplacementCarryForward) % 1000;\n"
            "        if (!g_DoNotCreateDataFiles)\n"
            "}\n"
            "VOID CMiniportWaveRTStream::WriteBytes\n{\n"
            "            m_ToneGenerator.GenerateSine(m_pDmaBuffer + bufferOffset, runWrite);"
            "}\n"
        )
        actual = MODULE.patch_minwavertstream_cpp(before)
        self.assertIn("PublishLouderMeRender(", actual)
        self.assertIn("FillLouderMeLoopback(", actual)
        self.assertIn("if (!m_pMiniport->IsLoopbackPin(Pin_))", actual)
        self.assertIn("ntStatus = m_ToneGenerator.Init(", actual)
        self.assertEqual(actual.count("ntStatus = m_ToneGenerator.Init("), 1)
        self.assertLess(actual.index("if (!m_pMiniport->IsLoopbackPin(Pin_))"),
                        actual.index("ntStatus = m_ToneGenerator.Init("))
        self.assertIn("m_pMiniport->IsSystemRenderPin(m_ulPin)", actual)
        self.assertIn("m_pMiniport->IsLoopbackPin(m_ulPin)", actual)
        self.assertIn("ByteDisplacement - remaining", actual)
        self.assertIn('#include "LouderMeLabFrameClock.h"', actual)
        self.assertIn("ByteDisplacement = LouderMeLabFrameClock::Advance(", actual)
        self.assertIn("m_ulDmaMovementRate, m_pWfExt->Format.nBlockAlign", actual)
        self.assertIn("m_byteDisplacementCarryForward = 0; // new stream epoch", actual)
        self.assertIn("m_pMiniport->IsLoopbackPin(m_ulPin)", actual)
        self.assertEqual(actual.count("LouderMeLabFrameClock::Advance("), 1)
        self.assertIn("m_ulDmaBufferSize != 0", actual)
        self.assertIn("m_ulDmaBufferSize % m_pWfExt->Format.nBlockAlign == 0", actual)
        self.assertIn("m_ullLinearPosition % m_pWfExt->Format.nBlockAlign == 0", actual)
        self.assertIn("ByteDisplacement % m_pWfExt->Format.nBlockAlign == 0", actual)
        with self.assertRaises(ValueError):
            MODULE.patch_minwavertstream_cpp(before.replace(
                "m_ToneGenerator.GenerateSine", "m_UnknownGenerator"
            ))
        with self.assertRaises(ValueError):
            MODULE.patch_minwavertstream_cpp(before.replace(
                "m_ToneGenerator.Init", "m_UnknownCaptureInit"
            ))
        with self.assertRaises(ValueError):
            MODULE.patch_minwavertstream_cpp(before.replace(
                "m_byteDisplacementCarryForward", "m_UnknownTimeCarry"
            ))
        with self.assertRaises(ValueError):
            MODULE.patch_minwavertstream_cpp(before.replace(
                '#include "minwavertstream.h"', '#include "unknownstream.h"'
            ))

    def test_relay_is_lifetime_managed_and_not_global(self):
        before = (
            "CMiniportWaveRT::~CMiniportWaveRT\n{\n"
            "    if (m_LoopbackStreams)\n{}\n"
            "CMiniportWaveRT::Init\n{\n"
            "    m_LoopbackProtection                = CONSTRICTOR_OPTION_DISABLE;\n"
            "}\n"
            "CMiniportWaveRT::StreamClosed\n{\n"
            "        FREE_PIN_INSTANCE_RESOURCES(m_ulLoopbackAllocated);\n"
            "    else if (IsSystemRenderPin(_Pin))\n"
            "    {\n"
            "        FREE_PIN_INSTANCE_RESOURCES(m_ulSystemAllocated);\n"
            "}\n//=============================================================================\n"
        )
        result = MODULE.patch_minwavert_cpp(before)
        self.assertIn("m_LouderMeRelay.Initialize()", result)
        self.assertIn("m_LouderMeRelay.Shutdown()", result)
        self.assertEqual(result.count("m_LouderMeRelay.Reset()"), 2)
        self.assertLess(result.index("m_LouderMeRelay.Shutdown()"),
                        result.index("CMiniportWaveRT::Init"))
        with self.assertRaises(ValueError):
            MODULE.patch_minwavert_cpp(before.replace(
                "FREE_PIN_INSTANCE_RESOURCES(m_ulLoopbackAllocated)",
                "FREE_PIN_INSTANCE_RESOURCES(m_ulOffloadAllocated)"
            ))

    def test_target_platform_is_explicitly_desktop(self):
        sample = "<DriverTargetPlatform>Universal</DriverTargetPlatform>" * 4
        updated = MODULE.patch_project_for_desktop(sample)
        self.assertEqual(updated.count("<DriverTargetPlatform>Desktop</DriverTargetPlatform>"), 4)
        self.assertNotIn("Universal</DriverTargetPlatform>", updated)
        with self.assertRaises(ValueError):
            MODULE.patch_project_for_desktop(sample[:-1])

    def test_reference_inf_removed_unshipped_demo_components(self):
        # Keep the structural contract covered even without WDK tooling.
        src = (HERE.parent / "prepare_sysvad.py").read_text()
        self.assertIn("prune_reference_inf", src)
        self.assertIn('"package_file_references": ["tabletaudiosample.sys"]', src)
        self.assertIn("keyworddetectorcontosoadapter.dll", src.lower())
        self.assertIn("required_interface_count = 5", src)

    def test_mspl_text_is_required(self):
        source = (HERE.parent / "prepare_sysvad.py").read_text()
        self.assertIn("The Microsoft Public License (MS-PL)", source)
        self.assertIn("PINNED_UPSTREAM", source)


if __name__ == "__main__":
    unittest.main()
