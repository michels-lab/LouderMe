using System.Buffers.Binary;

namespace LouderMeAudioBridge;

/// <summary>
/// Stateful, finite windowed-sinc anti-aliasing FIR for the experimental
/// Windows WASAPI bridge. Only enabled when output sample rate is lower
/// than the input sample rate. All history and coefficients are allocated
/// once at construction. The caller owns the PCM packet; this modifies it
/// in place before the streaming interpolation stage.
/// </summary>
internal sealed class StreamingDownsampleLowPass
{
    private readonly float[] _coefficients;
    private readonly float[] _history;
    private readonly int _channels;
    private readonly int _taps;
    private int _position;

    public int TapCount => _taps;

    public StreamingDownsampleLowPass(int inputRate, int outputRate, int channels)
    {
        if (inputRate is < 8000 or > 192000 ||
            outputRate is < 8000 or > 192000 ||
            outputRate >= inputRate || channels is < 1 or > 8)
            throw new ArgumentOutOfRangeException(nameof(outputRate),
                "Anti-alias FIR requires a valid downsampling ratio and 1–8 channels.");

        double ratio = (double)outputRate / inputRate;
        if (ratio < .25) throw new NotSupportedException("Downsampling ratio exceeds the supported 4:1.");
        // Transition width in input-normalized Hz SHRINKS with the output
        // rate. The old 47-tap 4:1 bank attenuated output-Nyquist only ~13 dB
        // and even damaged the passband. Scale the tap budget with the
        // actual ratio, keeping the established 127-tap near-unity design.
        _taps = Math.Max(127, (int)Math.Ceiling(40.0 / ratio) | 1);
        _channels = channels;
        // Per-channel mirrored history: contiguous reads without a modulo
        // or wrap branch per tap. Symmetric taps halve multiplications.
        _history = new float[checked(2 * _taps * channels)];
        _coefficients = new float[_taps];
        double cutoff = 0.45 * ratio; // cycles per input frame; output Nyquist is 0.5*ratio
        int midpoint = (_taps - 1) / 2;
        double sum = 0;
        for (int tap = 0; tap < _taps; tap++)
        {
            int offset = tap - midpoint;
            double sinc = offset == 0
                ? 2 * cutoff
                : Math.Sin(2 * Math.PI * cutoff * offset) / (Math.PI * offset);
            double hamming = 0.54 - 0.46 *
                Math.Cos(2 * Math.PI * tap / (_taps - 1));
            double value = sinc * hamming;
            _coefficients[tap] = (float)value;
            sum += value;
        }
        for (int tap = 0; tap < _taps; tap++)
            _coefficients[tap] = (float)(_coefficients[tap] / sum);
    }

    // Verify the implemented FIR's measured response, not just its
    // coefficient count. Keep tests independent of WASAPI and interpolation.
    internal static void RunResponseSelfTests()
    {
        foreach (var (input, output) in new[] {
            (192000, 48000), (48000, 16000), (96000, 48000), (48000, 44100)
        })
        {
            static double Measure(int source, int sink, double frequency)
            {
                var filter = new StreamingDownsampleLowPass(source, sink, 2);
                if (filter.TapCount is < 127 or > 161)
                    throw new InvalidOperationException("Unbounded FIR tap budget.");
                const int frames = 12288;
                byte[] packet = new byte[frames * 8];
                double inputPower = 0, outputPower = 0;
                // Process uneven packets through the actual in-place path.
                for (int f = 0; f < frames; f++)
                    BinaryPrimitives.WriteSingleLittleEndian(packet.AsSpan(f * 8),
                        (float)(.2 * Math.Sin(2 * Math.PI * frequency * f / source)));
                for (int f = 0; f < frames;)
                {
                    int count = Math.Min(frames - f, 1 + f % 251);
                    filter.ProcessInPlace(packet.AsSpan(f * 8, count * 8));
                    f += count;
                }
                for (int f = 1024; f < frames; f++)
                {
                    double original = .2 * Math.Sin(2 * Math.PI * frequency * (f - filter.TapCount / 2) / source);
                    double actual = BinaryPrimitives.ReadSingleLittleEndian(packet.AsSpan(f * 8));
                    if (!double.IsFinite(actual) ||
                        BinaryPrimitives.ReadSingleLittleEndian(packet.AsSpan(f * 8 + 4)) != 0f)
                        throw new InvalidOperationException("FIR corrupted PCM or leaked channels.");
                    inputPower += original * original;
                    outputPower += actual * actual;
                }
                return Math.Sqrt(outputPower / inputPower);
            }
            double pass = Measure(input, output, .40 * output);
            double stop = Measure(input, output, .50 * output);
            if (pass < .97 || pass > 1.03 || stop > .01)
                throw new InvalidOperationException($"FIR response out of bounds {input}->{output}: pass={pass:F5}, stop={stop:F5}.");
        }
        Console.WriteLine("PASS: measured FIR response at four rate ratios, passband within 3%, output-Nyquist rejection >=40 dB; isolated channels.");
    }

    public void ProcessInPlace(byte[] packet, int byteCount)
    {
        if (packet is null || byteCount < 0 || byteCount > packet.Length)
            throw new ArgumentException("Invalid interleaved PCM packet length.");
        ProcessInPlace(packet.AsSpan(0, byteCount));
    }

    // Caller-owned reusable scratch. The FIR keeps channel history in
    // construction-time arrays, with NO per-callback managed allocation.
    public void ProcessInPlace(Span<byte> packet)
    {
        if (packet.Length % (_channels * sizeof(float)) != 0)
            throw new ArgumentException("Expected complete interleaved float32 frames.");
        int frames = packet.Length / (_channels * sizeof(float));
        for (int frame = 0; frame < frames; frame++)
        {
            int packetFrame = frame * _channels * sizeof(float);
            // Store the complete original input frame before replacing any
            // sample so channel history cannot depend on write order.
            for (int channel = 0; channel < _channels; channel++)
            {
                float sample = BinaryPrimitives.ReadSingleLittleEndian(
                    packet.Slice(packetFrame + channel * sizeof(float)));
                if (!float.IsFinite(sample))
                    throw new InvalidDataException("Nonfinite PCM before anti-alias filtering.");
                int index = channel * (2 * _taps) + _position;
                _history[index] = _history[index + _taps] = sample;
            }

            int half = _taps / 2;
            for (int channel = 0; channel < _channels; channel++)
            {
                int newest = channel * (2 * _taps) + _position + _taps;
                int oldest = newest - _taps + 1;
                double filtered = (double)_coefficients[half] * _history[newest - half];
                for (int tap = 0; tap < half; tap++)
                    filtered += _coefficients[tap] *
                        ((double)_history[newest - tap] + _history[oldest + tap]);
                BinaryPrimitives.WriteSingleLittleEndian(
                    packet.Slice(packetFrame + channel * sizeof(float)),
                    (float)filtered);
            }
            if (++_position == _taps) _position = 0;
        }
    }
}
