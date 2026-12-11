using System.Buffers.Binary;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace LouderMeAudioBridge;

internal sealed class NativeDsp : IDisposable
{
    // SafeHandle's P/Invoke reference protects a native operation already in
    // flight when route cleanup disposes the engine. The audio callback still
    // exclusively owns setters and processing; this is not concurrent DSP.
    private sealed class DspHandle : SafeHandleZeroOrMinusOneIsInvalid
    {
        internal DspHandle(IntPtr value) : base(true) => SetHandle(value);
        protected override bool ReleaseHandle()
        {
            louderme_engine_destroy(handle);
            return true;
        }
    }

    private readonly DspHandle _handle;
    private readonly int _channels;
    internal uint SupportedEqMask { get; }

    internal static bool SupportsEqGains(uint mask, float[] gains)
    {
        if (mask == 0 || (mask & ~0x7fu) != 0 || gains.Length != 7) return false;
        for (int i = 0; i < gains.Length; ++i)
            if (gains[i] != 0f && (mask & (1u << i)) == 0) return false;
        return true;
    }

    [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.SafeDirectories)]
    [DllImport("louderme_audio_c", CallingConvention = CallingConvention.Cdecl)]
    private static extern uint louderme_abi_version();

    [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.SafeDirectories)]
    [DllImport("louderme_audio_c", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr louderme_engine_create(int sampleRate, int channels);

    [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.SafeDirectories)]
    [DllImport("louderme_audio_c", CallingConvention = CallingConvention.Cdecl)]
    private static extern void louderme_engine_destroy(IntPtr handle);

    [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.SafeDirectories)]
    [DllImport("louderme_audio_c", CallingConvention = CallingConvention.Cdecl)]
    private static extern int louderme_engine_set_boost(DspHandle handle, int enabled, int percent);

    [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.SafeDirectories)]
    [DllImport("louderme_audio_c", CallingConvention = CallingConvention.Cdecl)]
    private static extern int louderme_engine_set_eq(DspHandle handle, int enabled, float[] gains);

    [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.SafeDirectories)]
    [DllImport("louderme_audio_c", CallingConvention = CallingConvention.Cdecl)]
    private static extern uint louderme_engine_supported_eq_mask(DspHandle handle);

    [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.SafeDirectories)]
    [DllImport("louderme_audio_c", CallingConvention = CallingConvention.Cdecl)]
    private static extern unsafe int louderme_engine_process_checked(
        DspHandle handle, float* pcm, nuint sampleCount, int channels);

    public NativeDsp(int rate, int channels, int boostPercent)
    {
        if (rate is < 8000 or > 384000 || channels is < 1 or > 8 || boostPercent is < 100 or > 300)
            throw new ArgumentOutOfRangeException(nameof(channels), "Unsupported DSP configuration.");
        if (louderme_abi_version() != 1)
            throw new NotSupportedException("Native DSP ABI mismatch.");
        _channels = channels;
        _handle = new DspHandle(louderme_engine_create(rate, channels));
        if (_handle.IsInvalid)
        {
            _handle.Dispose();
            throw new InvalidOperationException("Native DSP engine creation failed.");
        }
        try
        {
            // Query the actual loaded native implementation; never infer
            // capabilities from a second independently maintained band table.
            SupportedEqMask = louderme_engine_supported_eq_mask(_handle);
            if (!SupportsEqGains(SupportedEqMask, new float[7]))
                throw new InvalidOperationException("Native exact EQ capability contract unavailable.");
            ConfigureBoost(boostPercent);
            ConfigureEqualizer(false, new float[7]);
            // Reject a stale v1 DLL without the additive checked symbol
            // before starting a route; never fall back to the unbounded call.
            unsafe
            {
                if (louderme_engine_process_checked(_handle, null, 0, _channels) != 0)
                    throw new InvalidOperationException("Native checked PCM contract unavailable.");
            }
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    private void EnsureOpen()
    {
        if (_handle.IsClosed || _handle.IsInvalid)
            throw new ObjectDisposedException(nameof(NativeDsp));
    }

    // Called only by the owning capture callback after initialization.
    public void ConfigureBoost(int percent)
    {
        EnsureOpen();
        if (percent is < 100 or > 300)
            throw new ArgumentOutOfRangeException(nameof(percent));
        if (louderme_engine_set_boost(_handle, 1, percent) != 0)
            throw new InvalidOperationException("Native boost configuration failed.");
    }

    public void ConfigureEqualizer(bool enabled, float[] gainsDb)
    {
        EnsureOpen();
        ArgumentNullException.ThrowIfNull(gainsDb);
        if (gainsDb.Length != 7)
            throw new ArgumentException("EQ needs exactly seven finite gains in [-10,+10] dB.");
        foreach (var gain in gainsDb)
            if (!float.IsFinite(gain) || gain is < -10 or > 10)
                throw new ArgumentException("EQ needs exactly seven finite gains in [-10,+10] dB.");
        if (!SupportsEqGains(SupportedEqMask, gainsDb))
            throw new ArgumentException("Nonzero EQ band unavailable at this source sample rate.", nameof(gainsDb));
        if (louderme_engine_set_eq(_handle, enabled ? 1 : 0, gainsDb) != 0)
            throw new InvalidOperationException("Native EQ configuration failed.");
    }

    public unsafe void Process(byte[] pcm, int byteCount, int channelCount)
    {
        EnsureOpen();
        ArgumentNullException.ThrowIfNull(pcm);
        if (channelCount != _channels || byteCount < 0 || byteCount > pcm.Length ||
            byteCount % (sizeof(float) * _channels) != 0)
            throw new ArgumentException("PCM packet must match the immutable native channel layout and complete frames.");
        fixed (byte* bytes = pcm)
        {
            if (louderme_engine_process_checked(_handle, (float*)bytes,
                (nuint)(byteCount / sizeof(float)), _channels) != 0)
                throw new InvalidOperationException("Native audio processing failed.");
        }
    }

    public void Dispose() => _handle.Dispose();

    internal static void RunSelfTests()
    {
        static void Reject<T>(Action action) where T : Exception
        {
            try { action(); }
            catch (T) { return; }
            throw new InvalidOperationException("Invalid native DSP call was accepted: " + typeof(T).Name);
        }
        foreach (int channels in new[] { 1, 2, 6, 8 })
        {
            using var dsp = new NativeDsp(48000, channels, 100);
            var bytes = new byte[4 * channels * sizeof(float) + sizeof(float)];
            Array.Fill(bytes, (byte)0x23);
            var original = (byte[])bytes.Clone();
            foreach (int invalid in new[] { 0, -1, channels == 1 ? 2 : 1, int.MaxValue })
                Reject<ArgumentException>(() => dsp.Process(bytes, bytes.Length - 4, invalid));
            Reject<ArgumentException>(() => dsp.Process(bytes, bytes.Length - 5, channels));
            Reject<ArgumentException>(() => dsp.Process(bytes, bytes.Length + 1, channels));
            Reject<ArgumentException>(() => dsp.Process(bytes, -1, channels));
            Reject<ArgumentNullException>(() => dsp.Process(null!, 0, channels));
            if (!bytes.SequenceEqual(original))
                throw new InvalidOperationException("Rejected packet changed caller memory.");
            dsp.Process(Array.Empty<byte>(), 0, channels);
            dsp.Process(bytes, bytes.Length - 4, channels);
            if (!bytes.AsSpan(bytes.Length - 4).SequenceEqual(original.AsSpan(original.Length - 4)))
                throw new InvalidOperationException("Native DSP overwrote packet canary.");
            dsp.Dispose();
            dsp.Dispose();
            Reject<ObjectDisposedException>(() => dsp.Process(bytes, bytes.Length - 4, channels));
            Reject<ObjectDisposedException>(() => dsp.ConfigureBoost(100));
        }
        // No concurrent setters: only teardown may race a single consumer.
        for (int attempt = 0; attempt < 20; ++attempt)
        {
            using var dsp = new NativeDsp(48000, 2, 300);
            var buffer = new byte[48000 * 2 * sizeof(float)];
            using var begin = new ManualResetEventSlim(false);
            var worker = Task.Run(() =>
            {
                begin.Set();
                try
                {
                    for (int pass = 0; pass < 4; ++pass)
                        dsp.Process(buffer, buffer.Length, 2);
                }
                catch (ObjectDisposedException) { }
            });
            if (!begin.Wait(TimeSpan.FromSeconds(10)))
                throw new InvalidOperationException("DSP worker did not start.");
            dsp.Dispose();
            if (!worker.Wait(TimeSpan.FromSeconds(10)))
                throw new InvalidOperationException("DSP cleanup failed to complete.");
        }
        using (var low = new NativeDsp(8000, 1, 100))
        using (var normal = new NativeDsp(48000, 1, 100))
        {
            if (low.SupportedEqMask != 0x1f || normal.SupportedEqMask != 0x7f)
                throw new InvalidOperationException("Loaded DSP returned incorrect EQ capabilities.");
            var valid = new float[7]; valid[0] = 4;
            low.ConfigureEqualizer(true, valid);
            var invalid = (float[])valid.Clone(); invalid[6] = 4;
            Reject<ArgumentException>(() => low.ConfigureEqualizer(false, invalid));
            normal.ConfigureEqualizer(true, invalid);
        }
        Console.WriteLine("PASS: checked PCM layouts, packet canaries, exact native EQ capability, stale/disposed handle rejection and concurrent teardown.");
    }
}
