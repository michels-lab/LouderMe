// LouderMe lab-only virtual render -> WaveRT loopback PCM relay.
// This file is deployed only into a pinned, MS-PL SysVAD source checkout.
// It is NOT signed, installed or shipped from GitHub Actions.
#pragma once

class LouderMeLabPcmRelay final
{
    // LCM(2,3,4,6,8,12,16,18,24,32) = 288 bytes. All mono/stereo
    // and 5.1/7.1 16/24/32-bit frames wrap ONLY on whole-frame boundaries.
    // Nonpaged FIFO remains bounded; no per-callback allocation.
    static const ULONG Capacity = 65376; // 227 * 288 bytes
    KSPIN_LOCK m_Lock;
    BYTE* m_Buffer;
    ULONG m_Read;
    ULONG m_Write;
    ULONG m_Count;
    USHORT m_Channels;
    USHORT m_Bits;
    USHORT m_BlockAlign;
    USHORT m_SampleKind;
    USHORT m_ValidBits;
    ULONG m_ChannelMask;
    ULONG m_Rate;
    BOOLEAN m_HaveFormat;

    static BOOLEAN Supported(_In_opt_ const WAVEFORMATEXTENSIBLE* format)
    {
        if (format == NULL ||
            (format->Format.nChannels != 1 &&
             format->Format.nChannels != 2 &&
             format->Format.nChannels != 6 &&
             format->Format.nChannels != 8) ||
            format->Format.nSamplesPerSec < 8000 ||
            format->Format.nSamplesPerSec > 192000 ||
            format->Format.nBlockAlign == 0 ||
            (format->Format.wBitsPerSample != 16 &&
             format->Format.wBitsPerSample != 24 &&
             format->Format.wBitsPerSample != 32) ||
            format->Format.nBlockAlign !=
                format->Format.nChannels * (format->Format.wBitsPerSample / 8))
            return FALSE;
        // WAVEFORMATEXTENSIBLE adds exactly 22 bytes after WAVEFORMATEX.
        // sizeof(struct)-sizeof(WAVEFORMATEX) is NOT a wire-format size:
        // C/C++ padding can make it 20 or 24 depending on ABI.
        const BOOLEAN extended =
            format->Format.wFormatTag == WAVE_FORMAT_EXTENSIBLE &&
            format->Format.cbSize >= 22;
        const BOOLEAN pcm = format->Format.wFormatTag == WAVE_FORMAT_PCM ||
            (extended && IsEqualGUIDAligned(
                format->SubFormat, KSDATAFORMAT_SUBTYPE_PCM));
        const BOOLEAN float32 =
            (format->Format.wFormatTag == WAVE_FORMAT_IEEE_FLOAT ||
             (extended && IsEqualGUIDAligned(
                 format->SubFormat, KSDATAFORMAT_SUBTYPE_IEEE_FLOAT))) &&
            format->Format.wBitsPerSample == 32;
        // Mono/stereo wrappers may omit a mask; 5.1/7.1 MUST name
        // exact speaker positions so virtual->physical downmix is safe.
        // Do not accept arbitrary 6/8-channel layouts or maskless samples.
        const ULONG channels = format->Format.nChannels;
        if (channels > 2)
        {
            if (!extended ||
                (channels == 6 &&
                 format->dwChannelMask != 0x3FUL &&
                 format->dwChannelMask != 0x60FUL) ||
                (channels == 8 && format->dwChannelMask != 0x63FUL))
                return FALSE;
        }
        else if (extended && format->dwChannelMask != 0 &&
                 format->dwChannelMask != (channels == 1 ? 0x4UL : 0x3UL))
            return FALSE;
        // A 24-valid-bit sample in a 32-bit container is supported only
        // when BOTH formats explicitly agree on that nonstandard precision.
        if (extended && format->Samples.wValidBitsPerSample != 0 &&
            format->Samples.wValidBitsPerSample >
                format->Format.wBitsPerSample)
            return FALSE;
        // IEEE 754 float32 has all 32 bits significant; never reinterpret a
        // partially valid 32-bit container as a standard float sample.
        if (float32 && extended &&
            format->Samples.wValidBitsPerSample != 0 &&
            format->Samples.wValidBitsPerSample != 32)
            return FALSE;
        // Unknown GUIDs never qualify. Refuse impossible byte rates.
        return (pcm || float32) &&
            format->Format.nAvgBytesPerSec ==
                format->Format.nSamplesPerSec * format->Format.nBlockAlign;
    }

    // Normalize only the wrapper representation, never resample or
    // reinterpret a PCM sample as IEEE float. Samples remain byte-identical.
    static USHORT SampleKind(_In_ const WAVEFORMATEXTENSIBLE* format)
    {
        if (format->Format.wFormatTag == WAVE_FORMAT_PCM ||
            (format->Format.wFormatTag == WAVE_FORMAT_EXTENSIBLE &&
             IsEqualGUIDAligned(format->SubFormat, KSDATAFORMAT_SUBTYPE_PCM)))
            return 1;
        return 2; // Supported() already admitted IEEE float32 only.
    }

    static USHORT ValidBits(_In_ const WAVEFORMATEXTENSIBLE* format)
    {
        if (format->Format.wFormatTag == WAVE_FORMAT_EXTENSIBLE &&
            format->Samples.wValidBitsPerSample != 0)
            return format->Samples.wValidBitsPerSample;
        return format->Format.wBitsPerSample;
    }

    // A legacy mono/stereo wrapper and an equivalent extensible
    // wrapper carry the same canonical speaker map. Surround requires
    // a fully explicit validated mask and may NOT be reinterpreted.
    static ULONG CanonicalMask(_In_ const WAVEFORMATEXTENSIBLE* format)
    {
        if (format->Format.nChannels == 1) return 0x4UL;
        if (format->Format.nChannels == 2) return 0x3UL;
        return format->dwChannelMask; // Supported() demands EXTENSIBLE
    }

    BOOLEAN SameFormat(_In_ const WAVEFORMATEXTENSIBLE* format) const
    {
        return m_HaveFormat && m_Channels == format->Format.nChannels &&
               m_Bits == format->Format.wBitsPerSample &&
               m_BlockAlign == format->Format.nBlockAlign &&
               m_Rate == format->Format.nSamplesPerSec &&
               m_SampleKind == SampleKind(format) &&
               m_ValidBits == ValidBits(format) &&
               m_ChannelMask == CanonicalMask(format);
    }

    VOID Remember(_In_ const WAVEFORMATEXTENSIBLE* format)
    {
        m_Channels = format->Format.nChannels;
        m_Bits = format->Format.wBitsPerSample;
        m_BlockAlign = format->Format.nBlockAlign;
        m_Rate = format->Format.nSamplesPerSec;
        m_SampleKind = SampleKind(format);
        m_ValidBits = ValidBits(format);
        m_ChannelMask = CanonicalMask(format);
        m_HaveFormat = TRUE;
    }

public:
    LouderMeLabPcmRelay() :
        m_Buffer(NULL), m_Read(0), m_Write(0), m_Count(0),
        m_Channels(0), m_Bits(0), m_BlockAlign(0),
        m_SampleKind(0), m_ValidBits(0), m_ChannelMask(0),
        m_Rate(0), m_HaveFormat(FALSE)
    {
        KeInitializeSpinLock(&m_Lock);
    }

    _IRQL_requires_max_(PASSIVE_LEVEL)
    NTSTATUS Initialize()
    {
        // Lifetime management runs at PASSIVE_LEVEL. Publish/Consume
        // access the buffer only under the spin lock, including teardown.
        KIRQL oldIrql;
        KeAcquireSpinLock(&m_Lock, &oldIrql);
        const BOOLEAN alreadyInitialized = m_Buffer != NULL;
        KeReleaseSpinLock(&m_Lock, oldIrql);
        if (alreadyInitialized)
            return STATUS_INVALID_DEVICE_STATE;
        BYTE* fresh = (BYTE*)ExAllocatePool2(
            POOL_FLAG_NON_PAGED, Capacity, MINWAVERT_POOLTAG);
        if (fresh == NULL)
            return STATUS_INSUFFICIENT_RESOURCES;
        RtlZeroMemory(fresh, Capacity);
        KeAcquireSpinLock(&m_Lock, &oldIrql);
        if (m_Buffer != NULL)
        {
            KeReleaseSpinLock(&m_Lock, oldIrql);
            RtlSecureZeroMemory(fresh, Capacity);
            ExFreePoolWithTag(fresh, MINWAVERT_POOLTAG);
            return STATUS_INVALID_DEVICE_STATE;
        }
        m_Read = m_Write = m_Count = 0;
        m_HaveFormat = FALSE;
        m_Buffer = fresh;
        KeReleaseSpinLock(&m_Lock, oldIrql);
        return STATUS_SUCCESS;
    }

    _IRQL_requires_max_(PASSIVE_LEVEL)
    VOID Shutdown()
    {
        // Detach under the SAME lock used by all PCM copies. After
        // detachment, no new callback can dereference the retired buffer.
        // Wipe/free at PASSIVE_LEVEL outside the spin lock.
        KIRQL oldIrql;
        KeAcquireSpinLock(&m_Lock, &oldIrql);
        BYTE* retired = m_Buffer;
        m_Buffer = NULL;
        m_Read = m_Write = m_Count = 0;
        m_HaveFormat = FALSE;
        KeReleaseSpinLock(&m_Lock, oldIrql);
        if (retired != NULL)
        {
            RtlSecureZeroMemory(retired, Capacity);
            ExFreePoolWithTag(retired, MINWAVERT_POOLTAG);
        }
    }

    VOID Reset()
    {
        KIRQL oldIrql;
        KeAcquireSpinLock(&m_Lock, &oldIrql);
        m_Read = m_Write = m_Count = 0;
        m_HaveFormat = FALSE;
        KeReleaseSpinLock(&m_Lock, oldIrql);
    }

    // Publish bytes actually consumed from the system-render DMA, rather than
    // bytes merely queued by a user process. No allocations or file IO at DPC.
    VOID Publish(
        _In_reads_bytes_(bytes) const BYTE* data,
        _In_ ULONG bytes,
        _In_ const WAVEFORMATEXTENSIBLE* format)
    {
        if (bytes == 0)
            return;
        if (data == NULL || !Supported(format) ||
            bytes % format->Format.nBlockAlign != 0)
        {
            // Unaligned DMA packet would irreversibly shift sample boundaries.
            Reset();
            return;
        }
        if (bytes > Capacity)
        {
            data += bytes - Capacity;
            bytes = Capacity;
        }
        KIRQL oldIrql;
        KeAcquireSpinLock(&m_Lock, &oldIrql);
        if (m_Buffer == NULL)
        {
            KeReleaseSpinLock(&m_Lock, oldIrql);
            return;
        }
        if (!SameFormat(format))
        {
            m_Read = m_Write = m_Count = 0;
            Remember(format);
        }
        // Never deliver stale overwritten content. Older unconsumed PCM is
        // dropped if the capture stream has fallen behind.
        ULONG discard = bytes > Capacity - m_Count ?
            bytes - (Capacity - m_Count) : 0;
        if (discard != 0)
        {
            m_Read = (m_Read + discard) % Capacity;
            m_Count -= discard;
        }
        ULONG first = min(bytes, Capacity - m_Write);
        RtlCopyMemory(m_Buffer + m_Write, data, first);
        if (bytes > first)
            RtlCopyMemory(m_Buffer, data + first, bytes - first);
        m_Write = (m_Write + bytes) % Capacity;
        m_Count += bytes;
        KeReleaseSpinLock(&m_Lock, oldIrql);
    }

    // Capture stream receives silence when source is absent or incompatible.
    // Never revive synthetic SysVAD 440-Hz tones, even on ring underrun.
    VOID Consume(
        _Out_writes_bytes_(bytes) BYTE* output,
        _In_ ULONG bytes,
        _In_ const WAVEFORMATEXTENSIBLE* format)
    {
        if (output == NULL || bytes == 0)
            return;
        RtlZeroMemory(output, bytes);
        if (!Supported(format) ||
            bytes % format->Format.nBlockAlign != 0)
        {
            Reset();
            return;
        }
        KIRQL oldIrql;
        KeAcquireSpinLock(&m_Lock, &oldIrql);
        if (m_Buffer == NULL)
        {
            KeReleaseSpinLock(&m_Lock, oldIrql);
            return;
        }
        if (!SameFormat(format))
        {
            // Do not release old frames if render/capture negotiated
            // incompatible formats or if capture changes mid-session.
            m_Read = m_Write = m_Count = 0;
            m_HaveFormat = FALSE;
        }
        else
        {
            ULONG take = min(bytes, m_Count);
            ULONG first = min(take, Capacity - m_Read);
            if (first > 0)
                RtlCopyMemory(output, m_Buffer + m_Read, first);
            if (take > first)
                RtlCopyMemory(output + first, m_Buffer, take - first);
            m_Read = (m_Read + take) % Capacity;
            m_Count -= take;
        }
        KeReleaseSpinLock(&m_Lock, oldIrql);
    }
};
