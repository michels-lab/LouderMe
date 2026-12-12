using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using LouderMeAudioBridge;

namespace LouderMeIndependentTone;

/// <summary>
/// Intentionally separate Windows process and project from LouderMeAudioBridge.
/// Plays a low-level, exact 440 Hz signal to an explicitly approved virtual endpoint.
/// Optional default mode resolves the OS Multimedia default, never an override.
/// This tool contains NO DSP, no physical speaker output, no default-device
/// switch, no driver installation, microphone capture, files or networking.
/// </summary>
internal static class Program
{
    private static readonly Guid FloatSubtype =
        new("00000003-0000-0010-8000-00aa00389b71");
    private static readonly Guid PcmSubtype =
        new("00000001-0000-0010-8000-00aa00389b71");

    internal const int Frequency = 440;
    private static readonly int[] EqFrequencies = [60, 150, 400, 1000, 2500, 6000, 12000];
    internal static int ParseFrequency(string[] args)
    {
        int index = Array.IndexOf(args, "--frequency-hz");
        if (index < 0) return Frequency;
        if (index != args.Length - 2 || args.Contains("--speaker-map") ||
            !int.TryParse(args[index + 1], System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture, out int hz) ||
            args[index + 1] != hz.ToString(System.Globalization.CultureInfo.InvariantCulture) ||
            !EqFrequencies.Contains(hz))
            throw new ArgumentException("Only the seven exact EQ frequencies are supported.");
        return hz;
    }
    internal const float Amplitude = 0.025f;
    internal const int DurationSeconds = 2;
    // Distinct integral-Hz speaker identities, never used in physical Boost A/B.
    internal static int SpeakerFrequency(int lane) => Frequency + lane * 53;

    private static int Main(string[] args)
    {
        try
        {
            if (args.Contains("--check-tone"))
            {
                TestTone();
                TestSpeakerMap();
                OwnedVirtualEndpoint.RunSelfTests();
            EndpointMixFormat.RunSelfTests();
            RenderEndpointSnapshot.RunSelfTests();
                TestDefaultSelection();
                TestPlaybackCompletion();
                TestFormatContinuity();
                TestEqFrequencies();
                return 0;
            }
            if (!args.Contains("--confirm-experimental") ||
                !args.Contains("--external-app-source"))
                throw new ArgumentException(
                    "Use --device-id <EXACT_VIRTUAL_RENDER_ID> " +
                    "--external-app-source --confirm-experimental (isolated VM only).");
            bool useDefault = args.Contains("--expected-default-id");
            bool explicitId = args.Contains("--device-id");
            bool speakerMap = args.Contains("--speaker-map");
            int frequency = ParseFrequency(args);
            if (useDefault == explicitId || (useDefault && speakerMap) ||
                args.Length != (speakerMap ? 5 : 4) + (frequency != Frequency ? 2 : 0) ||
                args.Distinct(StringComparer.Ordinal).Count() != args.Length)
                throw new ArgumentException("Use exactly one approved endpoint selection mode.");
            var index = Array.IndexOf(args, useDefault ? "--expected-default-id" : "--device-id");
            if (index < 0 || index + 1 >= args.Length ||
                string.IsNullOrWhiteSpace(args[index + 1]))
                throw new ArgumentException("An exact approved virtual endpoint ID is required.");
            var id = args[index + 1];
            using var enumerator = new MMDeviceEnumerator();
            // Default mode never opens the approved ID by enumeration. It
            // opens the actual OS-selected Multimedia endpoint and rejects
            // any mismatch with the independently approved virtual ID.
            using var active = useDefault ? null : RenderEndpointSnapshot.ReadActive(enumerator);
            using var defaultDevice = useDefault
                ? enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia) : null;
            // Borrow exactly one wrapper from its owning snapshot, or own
            // the real default directly. Never dispose the borrowed wrapper
            // twice or abandon unselected endpoints on SingleOrDefault.
            var device = (useDefault ? defaultDevice : active!.Items.SingleOrDefault(x => x.ID == id))
                ?? throw new InvalidOperationException("Selected virtual endpoint is not active.");
            var sourceIdentity = OwnedVirtualEndpoint.RequireSource(device);
            ValidateSelection(id, device.ID, sourceIdentity.Type, device.State);
            // The independent process must itself fail closed, rather than
            // depending on the bridge to observe every source interruption.
            var continuity = new SourceRouteEpoch(id, useDefault);
            using var notifications = enumerator.CreateNotificationClient(useSynchronizationContext: false);
            notifications.DefaultDeviceChanged += (_, e) => continuity.OnDefaultChanged(e.Flow);
            notifications.DeviceStateChanged += (_, e) => continuity.OnStateChanged(e.DeviceId, e.NewState);
            notifications.DeviceRemoved += (_, e) => continuity.OnDeviceChanged(e.DeviceId);
            notifications.DeviceAdded += (_, e) => continuity.OnDeviceChanged(e.DeviceId);
            notifications.PropertyValueChanged += (_, e) =>
                continuity.OnPropertyChanged(e.DeviceId, e.PropertyKey.formatId, e.PropertyKey.propertyId);

            var format = EndpointMixFormat.Read(device);
            void RequireRouteUnchanged()
            {
                continuity.RequireSafe();
                OwnedVirtualEndpoint.RequireSameSource(device, sourceIdentity);
                ValidateSelection(id, device.ID, sourceIdentity.Type, device.State);
                RequireSameFormat(format, EndpointMixFormat.Read(device));
                if (useDefault)
                {
                    using var current = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
                    OwnedVirtualEndpoint.RequireSameSource(current, sourceIdentity);
                    ValidateSelection(id, current.ID, sourceIdentity.Type, current.State);
                }
                continuity.RequireSafe();
            }
            RequireRouteUnchanged();
            var pcm = CreateTone(format, speakerMap, frequency);
            using var reader = new RawSourceWaveStream(
                new MemoryStream(pcm, writable: false), format);
            // Keep the callback signal alive until playback has been disposed,
            // including failures during initialization or a route disconnect.
            using var complete = new ManualResetEventSlim(false);
            using var playback = new WasapiOut(device, AudioClientShareMode.Shared, true, 75);
            Exception? playbackError = null;
            playback.PlaybackStopped += (_, e) =>
            {
                playbackError = e.Exception;
                complete.Set();
            };
            playback.Init(reader);
            RequireRouteUnchanged();
            playback.Play();
            var deadline = Environment.TickCount64 + 5000;
            while (!complete.Wait(50))
            {
                RequireRouteUnchanged();
                if (Environment.TickCount64 >= deadline)
                    throw new TimeoutException("Separate application did not finish the 2 s tone.");
            }
            RequireRouteUnchanged();
            if (playbackError is not null)
                throw new IOException("Independent application audio endpoint failed.", playbackError);
            // PlaybackStopped with no exception can still mean premature stop.
            // Do not emit planned frame counts as a completed real stimulus.
            long completedFrames = RequireCompletedPlayback(complete.IsSet,
                reader.Position, pcm.LongLength, format.BlockAlign);
            RequireRouteUnchanged();
            if (useDefault)
                Console.WriteLine($"EXTERNAL_APP_DEFAULT_MULTIMEDIA_SHA256={HashId(device.ID)}");
            if (speakerMap)
                Console.WriteLine(
                    $"EXTERNAL_APP_SPEAKER_MAP_FINISHED frames={completedFrames} " +
                    $"channels={format.Channels}; virtual speaker mapping is verified only by the separate bridge.");
            else
                Console.WriteLine(
                    $"EXTERNAL_APP_TONE_FINISHED {frequency}Hz frames={completedFrames} " +
                    $"channels={format.Channels}; physical loopback is verified only by the separate bridge.");
            return 0;
        }
        catch (Exception e)
        {
            Console.Error.WriteLine("EXTERNAL_APP_TONE_FAILED " + e.Message);
            return 4;
        }
    }

    internal static long RequireCompletedPlayback(bool stopped, long bytesRead,
        long expectedBytes, int blockAlign)
    {
        if (!stopped || blockAlign <= 0 || expectedBytes <= 0 ||
            expectedBytes % blockAlign != 0 || bytesRead != expectedBytes)
            throw new IOException("Independent source stopped without consuming its entire planned PCM.");
        return bytesRead / blockAlign;
    }

    // Windows may keep the same endpoint ID while changing its actual mix
    // format or speaker mask. All of these fields matter to the PCM payload.
    internal static void RequireSameFormat(WaveFormat before, WaveFormat current)
    {
        if (before.SampleRate != current.SampleRate ||
            before.Channels != current.Channels ||
            before.BitsPerSample != current.BitsPerSample ||
            before.BlockAlign != current.BlockAlign || before.Encoding != current.Encoding ||
            (before is WaveFormatExtensible) != (current is WaveFormatExtensible))
            throw new InvalidOperationException("Independent source mix format changed.");
        if (before is WaveFormatExtensible a && current is WaveFormatExtensible b &&
            (a.SubFormat != b.SubFormat || a.ValidBitsPerSample != b.ValidBitsPerSample ||
             a.ChannelMask != b.ChannelMask))
            throw new InvalidOperationException("Independent source speaker layout or PCM subtype changed.");
    }

    // Notifications only latch; no COM calls or synchronous blocking in the
    // event handler. An A-B-A default/format/hotplug transition remains unsafe.
    internal sealed class SourceRouteEpoch(string id, bool useDefault)
    {
        private int _fault;
        private static readonly Guid DeviceFormat = new("f19f064d-082c-4e27-bc73-6882a1bb8e4c");
        private static readonly Guid OemFormat = new("e4870e26-3cc5-4cd2-ba46-ca0a9a70ed04");
        private static readonly Guid EndpointProperties = new("1da5d803-d492-4edd-8c23-e0c0ffee7f0e");
        private bool Selected(string? value) => string.Equals(value, id, StringComparison.Ordinal);
        private void Fault() => Interlocked.Exchange(ref _fault, 1);
        internal void OnDefaultChanged(DataFlow flow)
        {
            // The explicit-device source may retain its selected device;
            // the bridge independently fences all system render roles.
            if (useDefault && flow != DataFlow.Capture) Fault();
        }
        internal void OnDeviceChanged(string? value) { if (Selected(value)) Fault(); }
        internal void OnStateChanged(string? value, DeviceState state)
        {
            if (state != DeviceState.Active) OnDeviceChanged(value);
        }
        internal void OnPropertyChanged(string? value, Guid formatId, int propertyId)
        {
            if (Selected(value) && ((formatId == DeviceFormat && propertyId == 0) ||
                (formatId == OemFormat && propertyId == 3) ||
                (formatId == EndpointProperties && propertyId == 3))) Fault();
        }
        internal void RequireSafe()
        {
            if (Volatile.Read(ref _fault) != 0)
                throw new InvalidOperationException("Independent source route changed; fresh consent required.");
        }
    }

    private static void TestPlaybackCompletion()
    {
        if (RequireCompletedPlayback(true, 768000, 768000, 8) != 96000)
            throw new InvalidOperationException("Completed source count incorrect.");
        foreach (var (stopped, read, expected, align) in new[] {
            (false,768000L,768000L,8), (true,767992L,768000L,8),
            (true,768008L,768000L,8), (true,0L,0L,8),
            (true,767999L,767999L,8), (true,10L,10L,0) })
        {
            try { RequireCompletedPlayback(stopped,read,expected,align); }
            catch (IOException) { continue; }
            throw new InvalidOperationException("Partial or invalid independent playback accepted.");
        }
        Console.WriteLine("PASS: source completion requires actual full aligned PCM consumption; no device.");
    }

    private static void TestFormatContinuity()
    {
        var before = new WaveFormatExtensible(48000, 32, 6, true, 32, 0x3f);
        RequireSameFormat(before, new WaveFormatExtensible(48000, 32, 6, true, 32, 0x3f));
        foreach (var changed in new WaveFormat[] {
            new WaveFormatExtensible(44100,32,6,true,32,0x3f),
            new WaveFormatExtensible(48000,32,6,true,32,0x60f),
            new WaveFormatExtensible(48000,32,6,false,24,0x3f),
            WaveFormat.CreateIeeeFloatWaveFormat(48000,2)
        })
        {
            try { RequireSameFormat(before, changed); }
            catch (InvalidOperationException) { continue; }
            throw new Exception("Changed source mix format was accepted.");
        }
        var clean = new SourceRouteEpoch("virtual", true);
        clean.OnDefaultChanged(DataFlow.Capture);
        clean.OnDeviceChanged("other");
        clean.OnStateChanged("virtual", DeviceState.Active);
        clean.OnPropertyChanged("virtual", Guid.Empty, 0);
        clean.RequireSafe();
        var explicitRoute = new SourceRouteEpoch("virtual", false);
        explicitRoute.OnDefaultChanged(DataFlow.Render);
        explicitRoute.RequireSafe();
        void Reject(SourceRouteEpoch epoch)
        {
            try { epoch.RequireSafe(); }
            catch (InvalidOperationException) { return; }
            throw new Exception("Transient source route change escaped latch.");
        }
        clean.OnDefaultChanged(DataFlow.Render);
        clean.OnDefaultChanged(DataFlow.Render);
        Reject(clean);
        explicitRoute.OnStateChanged("virtual", DeviceState.Unplugged);
        explicitRoute.OnStateChanged("virtual", DeviceState.Active);
        Reject(explicitRoute);
        var layout = new SourceRouteEpoch("virtual", false);
        layout.OnPropertyChanged("virtual", new Guid("1da5d803-d492-4edd-8c23-e0c0ffee7f0e"), 3);
        Reject(layout);
        Console.WriteLine("PASS: independent source exact format/layout and sticky route continuity, no devices.");
    }

    private static string HashId(string id) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(id)));

    private static void ValidateSelection(string expected, string observed, OwnedVirtualEndpoint.Kind identity, DeviceState state)
    {
        if (string.IsNullOrWhiteSpace(expected) || observed != expected ||
            state != DeviceState.Active ||
            identity != OwnedVirtualEndpoint.Kind.OwnedLab)
            throw new InvalidOperationException("Approved virtual render identity is missing or changed.");
    }

    private static void TestDefaultSelection()
    {
        var own = OwnedVirtualEndpoint.Kind.OwnedLab;
        ValidateSelection("virtual-A", "virtual-A", own, DeviceState.Active);
        foreach (var (id, identity, state) in new[] {
            ("virtual-B", own, DeviceState.Active),
            ("VIRTUAL-A", own, DeviceState.Active),
            ("virtual-A", OwnedVirtualEndpoint.Kind.Other, DeviceState.Active),
            ("virtual-A", OwnedVirtualEndpoint.Kind.Unknown, DeviceState.Active),
            ("virtual-A", own, DeviceState.Unplugged)
        })
        {
            try { ValidateSelection("virtual-A", id, identity, state); }
            catch (InvalidOperationException) { continue; }
            throw new Exception("Unapproved default selection accepted.");
        }
        Console.WriteLine("PASS: independent Multimedia default selection refuses mismatched, unowned and inactive routes (no devices).");
    }

    // Preserve the original normal 440-Hz standalone test/signal API.
    internal static byte[] CreateTone(WaveFormat format) =>
        CreateTone(format, speakerMap: false);

    internal static byte[] CreateTone(WaveFormat format, bool speakerMap,
        int frequency = Frequency)
    {
        ArgumentNullException.ThrowIfNull(format);
        if (frequency != Frequency &&
            (!EqFrequencies.Contains(frequency) || speakerMap || format.Channels is < 1 or > 2 ||
             frequency >= format.SampleRate * 0.45))
            throw new NotSupportedException("Selective EQ stimulus requires a supported mono/stereo frequency.");
        // Five-second physical monitor includes silence. A quiet 0.035 FS
        // EQ tone leaves enough measurable headroom after the -4 dB cut.
        float amplitude = frequency == Frequency ? Amplitude : 0.035f;
        bool isPcm16 = format.BitsPerSample == 16 &&
            (format.Encoding == WaveFormatEncoding.Pcm ||
             format is WaveFormatExtensible e1 && e1.SubFormat == PcmSubtype);
        bool isPcm24 = format.BitsPerSample == 24 &&
            (format.Encoding == WaveFormatEncoding.Pcm ||
             format is WaveFormatExtensible e3 && e3.SubFormat == PcmSubtype);
        bool isFloat32 = format.BitsPerSample == 32 &&
            (format.Encoding == WaveFormatEncoding.IeeeFloat ||
             format is WaveFormatExtensible e2 && e2.SubFormat == FloatSubtype);
        bool isPcm32 = format.BitsPerSample == 32 &&
            (format.Encoding == WaveFormatEncoding.Pcm ||
             format is WaveFormatExtensible integer && integer.SubFormat == PcmSubtype &&
             integer.ValidBitsPerSample == 32);
        bool isPcm24In32 = format is WaveFormatExtensible aligned &&
            format.BitsPerSample == 32 && aligned.ValidBitsPerSample == 24 &&
            aligned.SubFormat == PcmSubtype;
        if (format is WaveFormatExtensible ext &&
            ((ext.ValidBitsPerSample != format.BitsPerSample && !isPcm24In32) ||
             (ext.ChannelMask != 0 &&
              System.Numerics.BitOperations.PopCount(unchecked((uint)ext.ChannelMask)) != format.Channels) ||
             (format.Channels <= 2 && ext.ChannelMask != 0 &&
              ext.ChannelMask != (format.Channels == 1 ? 0x4 : 0x3))))
            throw new NotSupportedException(
                "Independent app tone cannot encode partial-valid-bit or invalid-layout samples.");
        if (format.Channels is 6 or 8 &&
            (format is not WaveFormatExtensible surround ||
             (format.Channels == 6 &&
              surround.ChannelMask != 0x3f && surround.ChannelMask != 0x60f) ||
             (format.Channels == 8 && surround.ChannelMask != 0x63f)))
            throw new NotSupportedException(
                "External multichannel source needs standard explicit 5.1/7.1 speaker positions.");
        if ((!isPcm16 && !isPcm24 && !isPcm24In32 && !isPcm32 && !isFloat32) ||
            format.SampleRate is < 8000 or > 192000 ||
            format.Channels is not (1 or 2 or 6 or 8) ||
            format.BlockAlign != format.Channels * format.BitsPerSample / 8 ||
            format.AverageBytesPerSecond != format.SampleRate * format.BlockAlign)
            throw new NotSupportedException(
                "External lab tone requires PCM16/PCM24/PCM24-in-32/PCM32/float32 with 1/2/6/8 channels at 8–192 kHz.");
        var frames = checked(format.SampleRate * DurationSeconds);
        var pcm = new byte[checked(frames * format.BlockAlign)];
        for (int frame = 0; frame < frames; frame++)
        {
            for (int channel = 0; channel < format.Channels; channel++)
            {
                // Channel-map mode gives each Windows speaker position a
                // different 440+53*n Hz signature. The default mode keeps
                // every lane at 440 Hz for the existing physical Boost A/B.
                float v = (float)(amplitude * Math.Sin(
                    2.0 * Math.PI *
                    (speakerMap ? SpeakerFrequency(channel) : frequency) *
                    frame / format.SampleRate));
                var dest = pcm.AsSpan(frame * format.BlockAlign +
                    channel * (format.BitsPerSample / 8));
                if (isFloat32)
                    BinaryPrimitives.WriteSingleLittleEndian(dest, v);
                else if (isPcm16)
                    BinaryPrimitives.WriteInt16LittleEndian(
                        dest, (short)MathF.Round(v * 32767f));
                else if (isPcm32)
                    // Independent generator: full-width signed data, not
                    // an aligned 24-bit code or a float bit pattern.
                    BinaryPrimitives.WriteInt32LittleEndian(dest,
                        (int)Math.Clamp((long)Math.Round(v * 2147483648.0,
                            MidpointRounding.ToEven), (long)int.MinValue, (long)int.MaxValue));
                else
                {
                    int signed24 = (int)MathF.Round(v * 8388607f);
                    if (isPcm24In32)
                        BinaryPrimitives.WriteInt32LittleEndian(dest, signed24 << 8);
                    else
                    {
                        dest[0] = (byte)signed24;
                        dest[1] = (byte)(signed24 >> 8);
                        dest[2] = (byte)(signed24 >> 16);
                    }
                }
            }
        }
        return pcm;
    }

    private static void TestEqFrequencies()
    {
        var mix = WaveFormat.CreateIeeeFloatWaveFormat(48000, 2);
        foreach (int hz in EqFrequencies)
        {
            if (ParseFrequency(["--frequency-hz", hz.ToString()]) != hz)
                throw new Exception("Frequency argument changed.");
            var pcm = CreateTone(mix, false, hz);
            double sine = 0, cosine = 0, other = 0;
            int frames = pcm.Length / mix.BlockAlign;
            for (int frame = 0; frame < frames; frame++)
            {
                float sample = BinaryPrimitives.ReadSingleLittleEndian(pcm.AsSpan(frame * mix.BlockAlign));
                if (!float.IsFinite(sample) || Math.Abs(sample) > 0.0351)
                    throw new Exception("EQ source peak exceeded bound.");
                sine += sample * Math.Sin(2 * Math.PI * hz * frame / mix.SampleRate);
                cosine += sample * Math.Cos(2 * Math.PI * hz * frame / mix.SampleRate);
                other += sample * Math.Sin(2 * Math.PI * Frequency * frame / mix.SampleRate);
            }
            if (Math.Abs(2 * Math.Sqrt(sine*sine + cosine*cosine) / frames - 0.035) > 0.0001 ||
                Math.Abs(2 * other / frames) > 0.0001)
                throw new Exception("EQ stimulus frequency is not the independently requested one.");
        }
        foreach (string[] bad in new string[][] {
            ["--frequency-hz", "440"], ["--frequency-hz", "060"], ["--frequency-hz", "123"],
            ["--frequency-hz"], ["--speaker-map", "--frequency-hz", "60"],
            ["--frequency-hz", "60", "--frequency-hz", "150"] })
        {
            try { ParseFrequency(bad); }
            catch (ArgumentException) { continue; }
            throw new Exception("Invalid EQ frequency CLI accepted.");
        }
        Console.WriteLine("PASS: seven independent selective-EQ frequencies, exact spectral projections and quiet peak.");
    }

    private static void TestSpeakerMap()
    {
        foreach (int rate in new[] { 44100, 48000, 96000 })
        foreach (int mask in new[] { 0x3, 0x3f, 0x60f, 0x63f })
        foreach (int bits in new[] { 16, 24, 32, 132, 232 })
        {
            int channels = mask == 0x3 ? 2 : mask == 0x63f ? 8 : 6;
            int width = bits is 132 or 232 ? 32 : bits;
            var fmt = new WaveFormatExtensible(rate, width,
                channels, bits == 32, bits == 132 ? 24 : width, mask);
            var bytes = CreateTone(fmt, speakerMap: true);
            int sampleWidth = fmt.BitsPerSample / 8;
            // Spot-check each distinct speaker's own projection against
            // other lanes. Avoid conflating source synthesis with physical
            // proof or silently falling back to 440Hz in every speaker.
            foreach (int lane in Enumerable.Range(0, channels))
            {
                double own = 0, foreign = 0;
                int count = Math.Min(4096, rate * DurationSeconds);
                for (int frame = 0; frame < count; frame++)
                {
                    int at = frame * fmt.BlockAlign + lane * sampleWidth;
                    double value;
                    if (bits == 16)
                        value = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(at)) / 32768.0;
                    else if (bits == 24)
                    {
                        int raw = bytes[at] | bytes[at + 1] << 8 | bytes[at + 2] << 16;
                        if ((raw & 0x800000) != 0) raw |= unchecked((int)0xff000000);
                        value = raw / 8388608.0;
                    }
                    else if (bits == 132)
                    {
                        int raw = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(at));
                        if ((raw & 255) != 0)
                            throw new InvalidOperationException("Speaker-map PCM24-in-32 padding lost.");
                        value = (raw >> 8) / 8388608.0;
                    }
                    else if (bits == 232)
                        value = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(at)) / 2147483648.0;
                    else
                        value = BinaryPrimitives.ReadSingleLittleEndian(bytes.AsSpan(at));
                    own += value * Math.Sin(2.0 * Math.PI * SpeakerFrequency(lane) * frame / rate);
                    foreign += value * Math.Sin(2.0 * Math.PI *
                        SpeakerFrequency((lane + 1) % channels) * frame / rate);
                }
                double ownAmp = Math.Abs(own * 2 / count);
                double foreignAmp = Math.Abs(foreign * 2 / count);
                if (ownAmp < 0.017 || foreignAmp > ownAmp * 0.25)
                    throw new InvalidOperationException(
                        $"Speaker-map synthesis identity failed lane={lane} mask={mask:x} bits={bits}.");
            }
        }
        Console.WriteLine("PASS: each independent speaker lane emits its own 440+53*n Hz signature (2/5.1 back/5.1 side/7.1; PCM16/24/24-in-32/32/float32).");
    }

    private static void TestTone()
    {
        foreach (int rate in new[] { 44100, 48000, 96000 })
        foreach (int channels in new[] { 1, 2, 6, 8 })
        foreach (int bits in new[] { 16, 24, 32, 132, 232 })
        {
            int mask = channels == 1 ? 0x4 : channels == 2 ? 0x3 :
                channels == 6 ? 0x3f : 0x63f;
            int width = bits is 132 or 232 ? 32 : bits;
            var format = channels > 2 || bits == 132
                ? new WaveFormatExtensible(rate, width,
                    channels, bits == 32, bits == 132 ? 24 : width, mask)
                : bits == 32 ? WaveFormat.CreateIeeeFloatWaveFormat(rate, channels)
                    : new WaveFormat(rate, width, channels);
            byte[] pcm = CreateTone(format);
            if (pcm.Length != rate * DurationSeconds * format.BlockAlign)
                throw new Exception("Independent application tone has invalid frame count.");
            int sampleBytes = format.BitsPerSample / 8;
            foreach (int frame in new[] { 0, rate / 2, rate * DurationSeconds - 1 })
            {
                var first = pcm.AsSpan(frame * format.BlockAlign, sampleBytes);
                for (int channel = 1; channel < channels; channel++)
                    if (!first.SequenceEqual(pcm.AsSpan(
                        frame * format.BlockAlign + channel * sampleBytes,
                        sampleBytes)))
                        throw new Exception("Independent multichannel sample alignment was lost.");
            }
            double energy = 0, projectionSin = 0, projectionCos = 0;
            for (int frame = 0; frame < rate * DurationSeconds; frame++)
            {
                int at = frame * format.BlockAlign;
                double sample;
                if (bits == 16)
                    sample = BinaryPrimitives.ReadInt16LittleEndian(pcm.AsSpan(at)) / 32768.0;
                else if (bits == 24)
                {
                    int packed24 = pcm[at] | (pcm[at + 1] << 8) |
                        (pcm[at + 2] << 16);
                    if ((packed24 & 0x800000) != 0)
                        packed24 |= unchecked((int)0xFF000000);
                    sample = packed24 / 8388608.0;
                }
                else if (bits == 132)
                {
                    int raw = BinaryPrimitives.ReadInt32LittleEndian(pcm.AsSpan(at));
                    if ((raw & 0xff) != 0)
                        throw new Exception("Independent PCM24/32 source emitted nonzero padding.");
                    sample = (raw >> 8) / 8388608.0;
                }
                else if (bits == 232)
                    sample = BinaryPrimitives.ReadInt32LittleEndian(pcm.AsSpan(at)) / 2147483648.0;
                else
                    sample = BinaryPrimitives.ReadSingleLittleEndian(pcm.AsSpan(at));
                if (!double.IsFinite(sample) || Math.Abs(sample) > 0.03)
                    throw new Exception("Independent application tone amplitude invalid.");
                var angle = 2 * Math.PI * Frequency * frame / rate;
                projectionSin += sample * Math.Sin(angle);
                projectionCos += sample * Math.Cos(angle);
                energy += sample * sample;
            }
            var amplitude = 2 * Math.Sqrt(
                projectionSin * projectionSin + projectionCos * projectionCos) /
                (rate * DurationSeconds);
            var rms = Math.Sqrt(energy / (rate * DurationSeconds));
            if (amplitude is < .024 or > .026 || rms is < .016 or > .019)
                throw new Exception("Independent application lab tone frequency/RMS invalid.");
        }
        foreach (WaveFormat bad in new[] {
            new WaveFormat(48000, 8, 2),
            WaveFormat.CreateIeeeFloatWaveFormat(48000, 3),
            new WaveFormatExtensible(48000, 24, 2, false, 20, 0x3),
            new WaveFormatExtensible(48000, 32, 2, false, 20, 0x3),
            new WaveFormatExtensible(48000, 32, 2, true, 24, 0x3),
            new WaveFormatExtensible(48000, 24, 2, false, 24, 0x1),
            new WaveFormatExtensible(48000, 32, 2, false, 32, 0x30),
            new WaveFormatExtensible(48000, 32, 1, true, 32, 0x8),
            new WaveFormatExtensible(48000, 32, 2, false, 0, 0x3),
            new WaveFormat(48000, 24, 6),
            new WaveFormatExtensible(48000, 24, 6, false, 24, 0),
            new WaveFormatExtensible(48000, 24, 6, false, 24, 0x63f),
            new WaveFormatExtensible(48000, 24, 8, false, 24, 0x3f),
        })
        {
            try { CreateTone(bad); }
            catch (NotSupportedException) { continue; }
            throw new Exception("Unsupported independent app audio format accepted.");
        }
        var side51 = new WaveFormatExtensible(48000, 32, 6, true, 32, 0x60f);
        if (CreateTone(side51).Length != side51.SampleRate * DurationSeconds *
            side51.BlockAlign)
            throw new Exception("5.1 side speaker position source lost PCM frames.");
        Console.WriteLine("PASS: independent Windows PCM16/PCM24/PCM24-in-32/PCM32/float32 " +
            "mono/stereo/5.1 back+side/7.1 440Hz, 44.1/48/96k, exact sample lanes; no devices.");
    }
}
