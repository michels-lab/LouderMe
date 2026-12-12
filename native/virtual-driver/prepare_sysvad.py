#!/usr/bin/env python3
"""Derive a lab-only LouderME virtual render device from the pinned Microsoft SysVAD sample.

Microsoft's original driver sources remain under MS-PL; no driver or certificate
is installed, signed or redistributed by this script. It patches a freshly
checked-out upstream source tree in-place for a reproducible WDK build.
"""
from __future__ import annotations

import argparse
import hashlib
import json
import re
import shutil
import subprocess
from pathlib import Path

PINNED_UPSTREAM = "2dc3fd3a0cc84a2933f2194e7ec0871584979071"
HARDWARE_ID = r"Root\LouderMe_VirtualRender_Lab"
SERVICE_NAME = "louderme_virtualrender_lab"


def replace_exact(value: str, old: str, new: str, path: str) -> str:
    count = value.count(old)
    if count != 1:
        raise ValueError(f"{path}: expected exactly one occurrence of {old!r}, got {count}")
    return value.replace(old, new)


def patch_minipairs(text: str) -> str:
    # Hide all demo capture endpoints and all but one render endpoint.
    render = re.compile(
        r"(PENDPOINT_MINIPAIR\s+g_RenderEndpoints\[\]\s*=\s*\{)"
        r"[^}]*"
        r"(\};)", re.S
    )
    capture = re.compile(
        r"(PENDPOINT_MINIPAIR\s+g_CaptureEndpoints\[\]\s*=\s*\{)"
        r"[^}]*"
        r"(\};)", re.S
    )
    if len(render.findall(text)) != 1 or len(capture.findall(text)) != 1:
        raise ValueError("Upstream SysVAD endpoint array signatures changed")
    text = render.sub(r"\1\n    &SpeakerMiniports,\n\2", text)
    # Keep a 1-element C++ array for valid compilation, with a zero active count.
    text = capture.sub(r"\1\n    nullptr,\n\2", text)
    text = replace_exact(
        text,
        "#define g_cCaptureEndpoints (SIZEOF_ARRAY(g_CaptureEndpoints))",
        "static ULONG g_cCaptureEndpoints = 0; // LouderME lab: no capture devices",
        "minipairs.h"
    )
    # Use loopback-capable render rather than the sample offload option.
    start = text.index("SpeakerMiniports =")
    end = text.index("};", start)
    block = text[start:end]
    if "ENDPOINT_OFFLOAD_SUPPORTED" not in block:
        raise ValueError("Speaker miniport render configuration changed")
    text = text[:start] + block.replace(
        "ENDPOINT_OFFLOAD_SUPPORTED", "ENDPOINT_LOOPBACK_SUPPORTED", 1
    ) + text[end:]
    if "&SpeakerHpMiniports," in text[text.index("g_RenderEndpoints[]"):]:
        raise ValueError("Unexpected secondary render miniport")
    return text


def patch_inf(text: str, extension: bool) -> str:
    old_hwid = r"Root\sysvad_ComponentizedAudioSample"
    if old_hwid not in text:
        raise ValueError("Upstream SysVAD hardware ID changed")
    text = text.replace(old_hwid, HARDWARE_ID)
    if extension:
        # This extension package must NOT be installed in lab; it includes
        # vendor-independent sample APO components. Only keep source consistent.
        text = text.replace(
            'ExtendedFriendlyName = "SYSVAD (with APO Extensions)"',
            'ExtendedFriendlyName = "LouderME Virtual (Lab extension - NOT FOR INSTALL)"'
        )
        return text
    text = text.replace(
        "sysvad_componentizedaudiosample", SERVICE_NAME
    ).replace(
        "sysvad_ComponentizedAudioSample_Service_Inst",
        "LouderMe_VirtualRender_Service_Inst"
    )
    # The only interfaces we actually install are Speaker wave and topology.
    start = text.index("[SYSVAD_SA.NT.Interfaces]")
    end = text.index("[SYSVAD_SA.NT.Services]", start)
    section = text[start:end].splitlines(keepends=True)
    allow = ("%KSNAME_WaveSpeaker%", "%KSNAME_TopologySpeaker%")
    section = [
        line for line in section
        if not line.lstrip().startswith("AddInterface=") or
           any(key in line for key in allow)
    ]
    text = text[:start] + "".join(section) + text[end:]
    replacements = {
        'ProviderName = "TODO-Set-Provider"': 'ProviderName = "Michel\'s Lab"',
        'MfgName      = "TODO-Set-Manufacturer"': 'MfgName      = "Michel\'s Lab"',
        'SYSVAD_SA.DeviceDesc="Virtual Audio Device (WDM) - Tablet Sample"':
            'SYSVAD_SA.DeviceDesc="LouderME Virtual Audio (Lab)"',
        'SYSVAD_ComponentizedAudioSample.SvcDesc="Virtual Audio Device (WDM) - Tablet Sample Driver"':
            'SYSVAD_ComponentizedAudioSample.SvcDesc="LouderME Virtual Audio (Lab Driver)"',
        'SYSVAD.WaveSpeaker.szPname="SYSVAD Wave Speaker"':
            'SYSVAD.WaveSpeaker.szPname="LouderME Virtual Speaker"',
        'SYSVAD.TopologySpeaker.szPname="SYSVAD Topology Speaker"':
            'SYSVAD.TopologySpeaker.szPname="LouderME Virtual Topology Speaker"',
    }
    for old, new in replacements.items():
        text = replace_exact(text, old, new, "ComponentizedAudioSample.inx")
    if "Root\\sysvad_ComponentizedAudioSample" in text:
        raise ValueError("Old SysVAD ID remained")
    return text



def prune_reference_inf(text: str) -> str:
    """Keep only the render endpoint and kernel service actually used by LouderME.

    The stock TabletAudioSample INF installs Contoso keyword detector DLL,
    microphone category registry entries and dozens of unused interfaces.
    That DLL is not built or shipped in the LouderME package. Its references
    must be removed from source instead of bypassing package verification.
    """
    allowed = {
        "Version", "SourceDisksNames", "SourceDisksFiles",
        "SignatureAttributes", "SignatureAttributes.DRM",
        "Manufacturer", "SYSVAD.NT$ARCH$.10.0...22621",
        "DestinationDirs", "SYSVAD_SA.CopyList", "SYSVAD_SA.AddReg",
        "SYSVAD.I.WaveSpeaker", "SYSVAD.I.WaveSpeaker.AddReg",
        "SYSVAD.I.TopologySpeaker", "SYSVAD.I.TopologySpeaker.AddReg",
        "SYSVAD_SA.NT", "SYSVAD_SA.NT.Interfaces",
        "SYSVAD_SA.NT.Services", "LouderMe_VirtualRender_Service_Inst",
        "SYSVAD_SA.NT.HW", "AUDIOHW.AddReg",
        "SYSVAD_SA.NT.Wdf", "SYSVAD_SA_WdfSect", "Strings",
    }
    matches = list(re.finditer(r"(?m)^\[([^]\r\n]+)\][ \t]*\r?$", text))
    found = {m.group(1) for m in matches}
    if not allowed.issubset(found):
        raise ValueError(f"Missing required INF sections: {sorted(allowed - found)}")
    sections = []
    for index, match in enumerate(matches):
        section = match.group(1)
        if section not in allowed:
            continue
        end = matches[index + 1].start() if index + 1 < len(matches) else len(text)
        block = text[match.start():end]
        kept = [block.splitlines()[0]]
        for line in block.splitlines()[1:]:
            stripped = line.strip()
            low = stripped.lower()
            if section == "SYSVAD_SA.NT.Interfaces":
                # Do not advertise mic, headphone, HDMI or USB/Bluetooth sample endpoints.
                if not low.startswith("addinterface=") or (
                    "%ksname_wavespeaker%" not in low and
                    "%ksname_topologyspeaker%" not in low
                ):
                    continue
            if section == "SourceDisksFiles" and "keyworddetector" in low:
                continue
            if section == "SignatureAttributes" and "keyworddetector" in low:
                continue
            if section == "DestinationDirs" and "keyworddetector" in low:
                continue
            if section == "SYSVAD_SA.AddReg" and (
                "micarray" in low or "micincustom" in low
            ):
                continue
            if section == "SYSVAD.I.TopologySpeaker.AddReg" and (
                low.startswith("hkr,fx") or "capxsampleapo" in low
            ):
                # No Microsoft demo APO registrations in the LouderME driver.
                continue
            if section == "AUDIOHW.AddReg" and "hkr,,security" in low:
                # Do not inherit the reference sample's permissive WORLD_RW SDDL.
                continue
            if section == "SYSVAD_SA.NT" and low.startswith("copyfiles="):
                line = "CopyFiles=SYSVAD_SA.CopyList"
            if section == "SYSVAD_SA.NT" and low.startswith("addreg="):
                line = "AddReg=SYSVAD_SA.AddReg"
            if section == "Version" and low.startswith("catalogfile"):
                line = "CatalogFile = LouderMeVirtualRenderLab.cat"
            if section == "Strings" and (
                "keyworddetector" in low or
                "micarray" in low or "micin" in low
            ):
                continue
            kept.append(line)
        sections.append("\n".join(kept).rstrip() + "\n")

    final = "\n".join(sections)
    # Microsoft's sample uses a StampInf $ARCH$ placeholder, but -a x64
    # on current WDK yields NTx64, which InfVerif rejects. Model sections
    # for Windows x64 are canonically NTamd64.
    final = final.replace("NT$ARCH$.10.0...22621", "NTamd64.10.0...22621")
    if "NT$ARCH$" in final or "NTx64" in final:
        raise ValueError("Invalid unresolved Windows INF architecture decoration")
    required_interface_count = 5
    interfaces = final.split("[SYSVAD_SA.NT.Interfaces]", 1)[1].split("[", 1)[0]
    if interfaces.count("AddInterface=") != required_interface_count:
        raise ValueError("Expected exactly five speaker topology/render interfaces")
    if "keyworddetectorcontosoadapter.dll" in final.lower():
        raise ValueError("Unshipped Contoso keyword detector still referenced")
    if "CopyFiles=SYSVAD_SA.CopyList,KEYWORD" in final:
        raise ValueError("Unexpected keyword detector CopyFiles reference")
    if "HKR,,Security" in final:
        raise ValueError("Broad sample driver object SDDL retained")
    return final


def patch_adapter(text: str) -> str:
    # Never allow SysVAD's optional render-to-disk recording to be enabled
    # via a Windows registry value, and suppress demo-generated sine tones.
    if "DWORD g_DoNotCreateDataFiles = 1;" not in text:
        raise ValueError("SysVAD recording default unexpectedly changed")
    text = replace_exact(
        text, "DWORD g_DisableToneGenerator = 0;",
        "DWORD g_DisableToneGenerator = 1; // LouderME: no sample-generated audio",
        "adapter.cpp"
    )
    rows = text.splitlines(keepends=True)
    matches = [i for i, row in enumerate(rows) if 'L"DoNotCreateDataFiles"' in row]
    if len(matches) != 1:
        raise ValueError("Unexpected SysVAD recording registry controls")
    old_row = rows[matches[0]]
    ending = "\r\n" if old_row.endswith("\r\n") else "\n"
    rows[matches[0]] = (
        "        // LouderME privacy: recording-to-disk is permanently disabled."
        + ending
    )
    text = "".join(rows)
    if 'L"DoNotCreateDataFiles"' in text:
        raise ValueError("Render audio recording registry override remains")
    return text


def patch_speaker_wavtable(text: str) -> str:
    """Derive coherent host/engine/loopback format and pin-range tables.

    The stock pin advertises stereo PCM16. Add exact mono/stereo/surround
    formats while retaining every stock mode-default index. The loopback pin
    reuses the host table. SysVAD DataRangeIntersection compares exact channel
    maxima, so the pin ranges must enumerate channel counts and subtypes too.
    """
    macro_changes = (
        ("SPEAKER_DEVICE_MAX_CHANNELS", "2", "8"),
        ("SPEAKER_HOST_MAX_CHANNELS", "2", "8"),
        ("SPEAKER_HOST_MAX_BITS_PER_SAMPLE", "16", "32"),
    )
    for symbol, old, new in macro_changes:
        pattern = rf"(?m)^(#define[ \t]+{symbol}[ \t]+){old}(?=[ \t])"
        text, n = re.subn(pattern, rf"\g<1>{new}", text)
        if n != 1:
            raise ValueError(f"Unpinned or already modified {symbol}: {n} matches")

    # A single destructive FIFO is not a mixer or a fan-out. The stock
    # speaker permits six system streams (we previously forwarded only
    # slot zero) and may permit multiple loopbacks (which would divide PCM).
    # Let Windows mix shared-mode applications upstream of ONE LAB render
    # stream. Refuse extra pin instances instead of silently losing audio.
    for symbol, old in (
        ("SPEAKER_MAX_INPUT_SYSTEM_STREAMS", "6"),
        ("SPEAKER_MAX_OUTPUT_LOOPBACK_STREAMS", "MAX_OUTPUT_LOOPBACK_STREAMS"),
    ):
        pattern = rf"(?m)^(#define[ \t]+{symbol}[ \t]+){old}(?=[ \t\r]*$)"
        text, n = re.subn(pattern, r"\g<1>1", text)
        if n != 1:
            raise ValueError(f"Unpinned or already modified {symbol}: {n} matches")

    def new_entry(channels: int, mask: int, rate: int, bits: int,
                  subtype: str, valid: int) -> str:
        align = channels * bits // 8
        bytes_per_second = rate * align
        guid = ( "KSDATAFORMAT_SUBTYPE_IEEE_FLOAT"
                 if subtype == "float32" else "KSDATAFORMAT_SUBTYPE_PCM" )
        return (
            "    {{ // LouderME LAB explicit {channels}ch {rate}Hz {subtype} "
            "{bits}/{valid} mask 0x{mask:X}\n"
            "        {{\n"
            "            sizeof(KSDATAFORMAT_WAVEFORMATEXTENSIBLE),\n"
            "            0, 0, 0,\n"
            "            STATICGUIDOF(KSDATAFORMAT_TYPE_AUDIO),\n"
            "            STATICGUIDOF({guid}),\n"
            "            STATICGUIDOF(KSDATAFORMAT_SPECIFIER_WAVEFORMATEX)\n"
            "        }},\n"
            "        {{\n"
            "            {{ WAVE_FORMAT_EXTENSIBLE, {channels}, {rate}, "
            "{bytes_per_second}, {align}, {bits},\n"
            "              sizeof(WAVEFORMATEXTENSIBLE) - sizeof(WAVEFORMATEX) }},\n"
            "            {valid}, 0x{mask:X}UL, STATICGUIDOF({guid})\n"
            "        }}\n"
            "    }}"
        ).format(
            channels=channels, rate=rate, subtype=subtype, bits=bits,
            valid=valid, mask=mask, bytes_per_second=bytes_per_second,
            align=align, guid=guid
        )

    entries = [
        new_entry(channels, mask, rate, bits, subtype, valid)
        for channels, mask in ((1, 0x4), (2, 0x3), (6, 0x3F), (6, 0x60F), (8, 0x63F))
        for rate in (44100, 48000, 96000)
        for bits, subtype, valid in (
            (16, "pcm16", 16),
            (24, "pcm24", 24),
            (32, "pcm24in32", 24),
            (32, "pcm32", 32),
            (32, "float32", 32),
        )
        # Stock stereo PCM16 already contains these exact rates.
        if not (channels == 2 and bits == 16)
    ]
    for table in ("SpeakerHostPinSupportedDeviceFormats",
                  "SpeakerAudioEngineSupportedDeviceFormats"):
        pattern = (
            rf"(KSDATAFORMAT_WAVEFORMATEXTENSIBLE[ \t]+{table}"
            rf"\[\]\s*=\s*\{{)(.*?)(\n\}};)"
        )
        matches = list(re.finditer(pattern, text, flags=re.S))
        if len(matches) != 1:
            raise ValueError(f"Upstream SysVAD {table} format table changed")
        match = matches[0]
        prior = match.group(2).rstrip()
        if not prior.endswith("}") or prior.endswith(",}"):
            raise ValueError(f"Unrecognized SysVAD format-table boundary in {table}")
        replacement = match.group(1) + prior + ",\n" + ",\n".join(entries) + match.group(3)
        text = text[:match.start()] + replacement + text[match.end():]

    if text.count("LouderME LAB explicit 8ch 96000Hz float32") != 2:
        raise ValueError("Multichannel 96k/float32 format advertisement was not generated")
    if "SpeakerHostPinSupportedDeviceFormats[3].DataFormat" not in text:
        raise ValueError("Default Windows speaker-mode format was lost")
    return patch_speaker_pin_ranges(text)


def patch_speaker_pin_ranges(text: str) -> str:
    """Keep original PCM/offload ranges; append exact LAB negotiation ranges.

    Upstream DataRangeIntersection requires equal MaximumChannels. A single
    max=8 PCM range cannot negotiate 1/2/6 and does not advertise IEEE float.
    Host float ranges need their own processing-mode attribute pointer.
    Loopback ranges deliberately have no attributes. Offload stays unchanged.
    """
    pattern = r"(KSDATARANGE_AUDIO SpeakerPinDataRangesStream\[\]\s*=\s*\{)(.*?)(\n\};)"
    matches = list(re.finditer(pattern, text, flags=re.S))
    if len(matches) != 1:
        raise ValueError("Upstream speaker data-range table changed")
    match = matches[0]
    prior = match.group(2).rstrip()
    if not prior.endswith("}") or prior.count("sizeof(KSDATARANGE_AUDIO)") != 3:
        raise ValueError("Expected exactly three original speaker data ranges")
    entries = []
    host_indices = []
    loop_indices = []
    for host in (True, False):
        indices = host_indices if host else loop_indices
        for channels in (1, 2, 6, 8):
            for subtype in ("PCM", "IEEE_FLOAT"):
                # The original host and loopback PCM ranges already cover 8.
                if channels == 8 and subtype == "PCM":
                    continue
                index = 3 + len(entries)
                indices.append(index)
                flags = "KSDATARANGE_ATTRIBUTES" if host else "0"
                minimum = 32 if subtype == "IEEE_FLOAT" else 16
                lane = "host" if host else "loopback"
                entries.append(
                    f"    {{ // LouderME LAB range {lane} {channels}ch {subtype}\n"
                    "        {\n"
                    f"            sizeof(KSDATARANGE_AUDIO), {flags}, 0, 0,\n"
                    "            STATICGUIDOF(KSDATAFORMAT_TYPE_AUDIO),\n"
                    f"            STATICGUIDOF(KSDATAFORMAT_SUBTYPE_{subtype}),\n"
                    "            STATICGUIDOF(KSDATAFORMAT_SPECIFIER_WAVEFORMATEX)\n"
                    "        },\n"
                    f"        {channels}, {minimum}, 32, 44100, 96000\n"
                    "    }"
                )
    text = text[:match.start()] + match.group(1) + prior + ",\n" + ",\n".join(entries) + match.group(3) + text[match.end():]
    for table, indices, host in (
        ("SpeakerPinDataRangePointersStream", host_indices, True),
        ("SpeakerPinDataRangePointersLoopbackStream", loop_indices, False),
    ):
        pointer_pattern = rf"(PKSDATARANGE {table}\[\]\s*=\s*\{{)(.*?)(\n\}};)"
        matches = list(re.finditer(pointer_pattern, text, flags=re.S))
        if len(matches) != 1:
            raise ValueError(f"Upstream speaker range pointers changed: {table}")
        match = matches[0]
        prior = match.group(2).rstrip().rstrip(",")
        expected = "SpeakerPinDataRangesStream[0]" if host else "SpeakerPinDataRangesStream[2]"
        if expected not in prior or ("PinDataRangeAttributeList" in prior) != host:
            raise ValueError(f"Unexpected original pointer contract: {table}")
        additions = []
        for index in indices:
            additions.append(f"    PKSDATARANGE(&SpeakerPinDataRangesStream[{index}])")
            if host:
                additions.append("    PKSDATARANGE(&PinDataRangeAttributeList)")
        text = text[:match.start()] + match.group(1) + prior + ",\n" + ",\n".join(additions) + match.group(3) + text[match.end():]
    return text


def patch_minwavert_header(text: str) -> str:
    """Attach a per-miniport, nonpaged PCM FIFO; never use a global ring."""
    # The pinned WDK source may be CRLF; exact source anchors use LF.
    text = text.replace("\r\n", "\n")
    text = replace_exact(
        text,
        "#define _SYSVAD_MINWAVERT_H_\n",
        '#define _SYSVAD_MINWAVERT_H_\n#include "LouderMeLabPcmRelay.h"\n',
        "minwavert.h"
    )
    text = replace_exact(
        text,
        "    CONSTRICTOR_OPTION                  m_LoopbackProtection;\n",
        "    CONSTRICTOR_OPTION                  m_LoopbackProtection;\n"
        "    LouderMeLabPcmRelay                 m_LouderMeRelay;\n",
        "minwavert.h"
    )
    methods = """    // LAB only: one system-render source, one bounded virtual loopback sink.
    // No kernel global ring; if DRM prohibits copy, produce silence instead.
    VOID PublishLouderMeRender(
        _In_ PCMiniportWaveRTStream stream,
        _In_reads_bytes_(bytes) const BYTE* pcm,
        _In_ ULONG bytes,
        _In_ const WAVEFORMATEXTENSIBLE* format)
    {
        if (!IsRenderDevice() || m_SystemStreams == NULL ||
            m_SystemStreams[0] != stream)
            return;
        // Revocation (or no active listener) invalidates the *whole* audio
        // epoch, not just the current callback. Never replay queued samples
        // after a protected stream returns to an unrestricted state.
        if (m_ulLoopbackAllocated == 0 ||
            m_MixDrmRights.CopyProtect ||
            m_LoopbackProtection != CONSTRICTOR_OPTION_DISABLE)
        {
            m_LouderMeRelay.Reset();
            return;
        }
        m_LouderMeRelay.Publish(pcm, bytes, format);
    }

    VOID FillLouderMeLoopback(
        _Out_writes_bytes_(bytes) BYTE* pcm,
        _In_ ULONG bytes,
        _In_ const WAVEFORMATEXTENSIBLE* format)
    {
        if (m_MixDrmRights.CopyProtect ||
            m_LoopbackProtection != CONSTRICTOR_OPTION_DISABLE)
        {
            // A failed content-policy check kills previously buffered PCM.
            // A later unprotected capture must begin with a fresh render.
            m_LouderMeRelay.Reset();
            RtlZeroMemory(pcm, bytes);
            return;
        }
        m_LouderMeRelay.Consume(pcm, bytes, format);
    }

"""
    text = replace_exact(
        text,
        "public:\n    DECLARE_PROPERTYHANDLER(Get_SoundDetectorSupportedPatterns);",
        "public:\n" + methods +
        "    DECLARE_PROPERTYHANDLER(Get_SoundDetectorSupportedPatterns);",
        "minwavert.h"
    )
    return text


def patch_minwavert_cpp(text: str) -> str:
    """Initialize, wipe and reset relay with WaveRT miniport lifetime."""
    # The pinned WDK source may be CRLF; exact source anchors use LF.
    text = text.replace("\r\n", "\n")
    text = replace_exact(
        text,
        "    m_LoopbackProtection                = CONSTRICTOR_OPTION_DISABLE;",
        "    m_LoopbackProtection                = CONSTRICTOR_OPTION_DISABLE;\n"
        "    ntStatus = m_LouderMeRelay.Initialize();\n"
        "    if (!NT_SUCCESS(ntStatus)) return ntStatus;",
        "minwavert.cpp"
    )
    destructor_start = text.index("CMiniportWaveRT::~CMiniportWaveRT")
    init_start = text.index("CMiniportWaveRT::Init", destructor_start)
    destructor = text[destructor_start:init_start]
    destructor = replace_exact(
        destructor,
        "    if (m_LoopbackStreams)\n",
        "    m_LouderMeRelay.Shutdown();\n\n"
        "    if (m_LoopbackStreams)\n",
        "CMiniportWaveRT destructor"
    )
    text = text[:destructor_start] + destructor + text[init_start:]

    closed_start = text.index("CMiniportWaveRT::StreamClosed")
    closed_end = text.index("//=============================================================================", closed_start)
    closed = text[closed_start:closed_end]
    closed = replace_exact(
        closed,
        "        FREE_PIN_INSTANCE_RESOURCES(m_ulLoopbackAllocated);",
        "        FREE_PIN_INSTANCE_RESOURCES(m_ulLoopbackAllocated);\n"
        "        m_LouderMeRelay.Reset();",
        "minwavert.cpp StreamClosed"
    )
    closed = replace_exact(
        closed,
        "    else if (IsSystemRenderPin(_Pin))\n"
        "    {\n"
        "        FREE_PIN_INSTANCE_RESOURCES(m_ulSystemAllocated);",
        "    else if (IsSystemRenderPin(_Pin))\n"
        "    {\n"
        "        FREE_PIN_INSTANCE_RESOURCES(m_ulSystemAllocated);\n"
        "        m_LouderMeRelay.Reset();",
        "minwavert.cpp StreamClosed"
    )
    return text[:closed_start] + closed + text[closed_end:]


def patch_minwavertstream_cpp(text: str) -> str:
    """Move consumed system-render DMA bytes into the virtual loopback, no tone."""
    # The pinned WDK source may be CRLF; exact source anchors use LF.
    text = text.replace("\r\n", "\n")
    text = replace_exact(
        text,
        '#include "minwavertstream.h"\n',
        '#include "minwavertstream.h"\n#include "LouderMeLabFrameClock.h"\n',
        "minwavertstream.cpp frame-clock include"
    )
    # The original SysVAD always initializes its demo ToneGenerator for
    # capture pins, including render loopback. ToneGenerator::Init accepts
    # PCM ONLY and rejects IEEE float32, even if g_DisableToneGenerator=1.
    # Our real loopback captures PCM supplied by the render DMA FIFO instead:
    # NEVER initialize a synthetic generator on the loopback pin.
    text = replace_exact(
        text,
        "            ntStatus = m_ToneGenerator.Init(toneFrequency, toneAmplitudeDouble, toneDCOffsetDouble, toneInitialPhaseDouble, m_pWfExt);",
        """            if (!m_pMiniport->IsLoopbackPin(Pin_))
                ntStatus = m_ToneGenerator.Init(
                    toneFrequency, toneAmplitudeDouble, toneDCOffsetDouble,
                    toneInitialPhaseDouble, m_pWfExt);""",
        "minwavertstream.cpp Init: loopback PCM/IEEE float32"
    )
    text = replace_exact(
        text,
        "            m_ToneGenerator.GenerateSine(m_pDmaBuffer + bufferOffset, runWrite);",
        """            if (m_pMiniport->IsLoopbackPin(m_ulPin))
                m_pMiniport->FillLouderMeLoopback(
                    m_pDmaBuffer + bufferOffset, runWrite, m_pWfExt);
            else
                m_ToneGenerator.GenerateSine(
                    m_pDmaBuffer + bufferOffset, runWrite);""",
        "minwavertstream.cpp WriteBytes"
    )
    # SysVAD computes BYTE counts from whole milliseconds; at 44.1 kHz
    # the remainder often yields a fractional *frame*, so our DMA relay
    # safely rejects it and emits periodic silence. Convert time to full
    # frames with a fractional-frame carry before any DMA state advances.
    text = replace_exact(
        text,
        """    ULONG ByteDisplacement = ((m_ulDmaMovementRate * TimeElapsedInMS) + m_byteDisplacementCarryForward) / 1000 ;
    m_byteDisplacementCarryForward = ((m_ulDmaMovementRate * TimeElapsedInMS) + m_byteDisplacementCarryForward) % 1000;""",
        """    ULONG ByteDisplacement = 0;
    if (m_pWfExt != NULL &&
        (m_pMiniport->IsSystemRenderPin(m_ulPin) ||
         m_pMiniport->IsLoopbackPin(m_ulPin)))
    {
        ByteDisplacement = LouderMeLabFrameClock::Advance(
            m_ulDmaMovementRate, m_pWfExt->Format.nBlockAlign,
            TimeElapsedInMS, &m_byteDisplacementCarryForward);
    }
    else
    {
        // Preserve the SysVAD sample's upstream timing for unrelated pins.
        ByteDisplacement = ((m_ulDmaMovementRate * TimeElapsedInMS) +
            m_byteDisplacementCarryForward) / 1000;
        m_byteDisplacementCarryForward = ((m_ulDmaMovementRate * TimeElapsedInMS) +
            m_byteDisplacementCarryForward) % 1000;
    }""",
        "minwavertstream.cpp UpdatePosition frame-accurate DMA clock"
    )
    text = replace_exact(
        text,
        "            m_ullLinearPosition = 0;\n",
        "            m_ullLinearPosition = 0;\n"
        "            m_byteDisplacementCarryForward = 0; // new stream epoch\n",
        "minwavertstream.cpp SetState(STOP) clock reset"
    )
    start = text.index("VOID CMiniportWaveRTStream::UpdatePosition")
    end = text.index("VOID CMiniportWaveRTStream::WriteBytes", start)
    section = text[start:end]
    section = replace_exact(
        section,
        "        if (!g_DoNotCreateDataFiles)\n",
        """        // Publish DMA bytes actually consumed by the lab's sole system
        // render stream. Bounded by its WaveRT buffer, no heap or file I/O.
        // Never use queued source bytes as proof of playback.
        if (m_pMiniport->IsSystemRenderPin(m_ulPin) &&
            m_pDmaBuffer != NULL && m_pWfExt != NULL &&
            m_pWfExt->Format.nBlockAlign != 0 &&
            m_ulDmaBufferSize != 0 &&
            m_ulDmaBufferSize % m_pWfExt->Format.nBlockAlign == 0 &&
            m_ullLinearPosition % m_pWfExt->Format.nBlockAlign == 0 &&
            ByteDisplacement != 0 &&
            ByteDisplacement % m_pWfExt->Format.nBlockAlign == 0)
        {
            ULONG remaining = min(ByteDisplacement, m_ulDmaBufferSize);
            ULONG offset = (ULONG)((m_ullLinearPosition +
                ByteDisplacement - remaining) % m_ulDmaBufferSize);
            while (remaining != 0)
            {
                ULONG chunk = min(remaining, m_ulDmaBufferSize - offset);
                m_pMiniport->PublishLouderMeRender(
                    this, m_pDmaBuffer + offset, chunk, m_pWfExt);
                remaining -= chunk;
                offset = (offset + chunk) % m_ulDmaBufferSize;
            }
        }

        if (!g_DoNotCreateDataFiles)
""",
        "minwavertstream.cpp UpdatePosition"
    )
    return text[:start] + section + text[end:]


def patch_project_for_desktop(text: str) -> str:
    # LouderME is explicitly a Windows desktop application; it does not
    # target Windows IoT/Core, mobile, or other Universal-driver platforms.
    # Microsoft's Desktop-driver model has its own INF/signing requirements
    # and is NOT a substitute for those installation validation gates.
    old = "<DriverTargetPlatform>Universal</DriverTargetPlatform>"
    found = text.count(old)
    if found != 4:
        raise ValueError(f"Expected four SysVAD project platform configs, found {found}")
    return text.replace(old, "<DriverTargetPlatform>Desktop</DriverTargetPlatform>")


def patch_resource(text: str) -> str:
    return replace_exact(
        text, '"Microsoft Virtual Audio Tablet Sample Driver"',
        '"LouderME Virtual Audio Lab Driver"', "TabletAudioSample.rc"
    )


def prepare(repo: Path, dry_run: bool = False) -> dict:
    repo = repo.resolve()
    root = repo / "audio" / "sysvad"
    if not (root / "sysvad.sln").is_file() or not (repo / "LICENSE").is_file():
        raise FileNotFoundError("Expected full Microsoft Windows-driver-samples checkout")
    sha = subprocess.check_output(
        ["git", "-C", str(repo), "rev-parse", "HEAD"], text=True
    ).strip()
    if sha != PINNED_UPSTREAM:
        raise ValueError(f"Unpinned upstream revision {sha}; require {PINNED_UPSTREAM}")
    license_text = (repo / "LICENSE").read_text(encoding="utf-8")
    if "The Microsoft Public License (MS-PL)" not in license_text:
        raise ValueError("Expected original MS-PL license in source tree")

    work = {
        "TabletAudioSample/minipairs.h": patch_minipairs,
        "TabletAudioSample/ComponentizedAudioSample.inx": lambda s: prune_reference_inf(patch_inf(s, False)),
        "TabletAudioSample/ComponentizedAudioSampleExtension.inx": lambda s: patch_inf(s, True),
        "TabletAudioSample/TabletAudioSample.rc": patch_resource,
        "adapter.cpp": patch_adapter,
        "EndpointsCommon/minwavert.h": patch_minwavert_header,
        "EndpointsCommon/speakerwavtable.h": patch_speaker_wavtable,
        "EndpointsCommon/minwavert.cpp": patch_minwavert_cpp,
        "EndpointsCommon/minwavertstream.cpp": patch_minwavertstream_cpp,
        "TabletAudioSample/TabletAudioSample.vcxproj": patch_project_for_desktop
    }
    # Copy both bounded, host-testable C++ building blocks into the
    # pinned Microsoft checkout. Never rely on ambient machine headers.
    patched = {}
    for name, required_tokens in {
        "LouderMeLabPcmRelay.h": (b"KeAcquireSpinLock", b"RtlZeroMemory"),
        "LouderMeLabFrameClock.h": (b"fractionalFrameMillis", b"wholeFrames"),
    }.items():
        source = Path(__file__).with_name(name)
        dest = root / "EndpointsCommon" / name
        if not source.is_file():
            raise FileNotFoundError(f"Missing LAB kernel helper: {name}")
        source_bytes = source.read_bytes()
        if any(token not in source_bytes for token in required_tokens):
            raise ValueError(f"LAB kernel helper lost mandatory behavior: {name}")
        patched["EndpointsCommon/" + name] = {
            "sha256": hashlib.sha256(source_bytes).hexdigest(), "encoding": "utf-8"
        }
        if not dry_run:
            dest.write_bytes(source_bytes)
    for rel, patch in work.items():
        target = root / rel
        raw = target.read_bytes()
        # Some SysVAD INF templates use UTF-16 LE with BOM, not UTF-8.
        # Preserve their original encoding so Inf2Cat/StampInf can read them.
        if raw.startswith((b"\xff\xfe", b"\xfe\xff")):
            encoding = "utf-16"
        elif raw.startswith(b"\xef\xbb\xbf"):
            encoding = "utf-8-sig"
        else:
            encoding = "utf-8"
        original = raw.decode(encoding)
        updated = patch(original)
        if updated == original:
            raise ValueError(f"No patch applied for {rel}")
        encoded = updated.encode(encoding)
        patched[rel] = {"sha256": hashlib.sha256(encoded).hexdigest(), "encoding": encoding}
        if not dry_run:
            target.write_bytes(encoded)
    manifest = {
        "lab_only": True,
        "upstream_repository": "microsoft/Windows-driver-samples",
        "upstream_commit": sha,
        "hardware_id": HARDWARE_ID,
        "service": SERVICE_NAME,
        "driver_target_platform": "Desktop",
        "render_endpoints": 1,
        "capture_endpoints": 0,
        "package_file_references": ["tabletaudiosample.sys"],
        "sample_keyword_detector_included": False,
        "recording_to_file_enabled": False,
        "sample_tone_generator_enabled": False,
        "lab_render_loopback_relay_source": True,
        "lab_speaker_surround_format_table_source": True,
        "lab_frame_accurate_dma_clock": True,
        "render_loopback_relay_installed_or_verified": False,
        "driver_signed": False,
        "driver_installed": False,
        "real_audio_verified": False,
        "patched_files": patched
    }
    if not dry_run:
        (root / "LICENSE-MS-PL.txt").write_text(license_text, encoding="utf-8")
        (root / "LOUDERME_LAB_MANIFEST.json").write_text(
            json.dumps(manifest, indent=2) + "\n", encoding="utf-8"
        )
    return manifest


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--upstream-root", required=True, type=Path)
    parser.add_argument("--dry-run", action="store_true")
    args = parser.parse_args()
    print(json.dumps(prepare(args.upstream_root, args.dry_run), indent=2))


if __name__ == "__main__":
    main()
