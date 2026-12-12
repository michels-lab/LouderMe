using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace LouderMeAudioBridge;

/// <summary>
/// One owning boundary for fresh shared-mode format observations.
/// NAudio 3.1 creates a new AudioClient on EACH MMDevice.AudioClient
/// property access, and caches MixFormat on that client. Reuse of an
/// old client would hide a changed mixer; abandonment leaks COM objects.
/// The management thread owns each short-lived client, not the DSP callback.
/// The returned managed WaveFormat does not own the native format memory.
/// </summary>
internal static class EndpointMixFormat
{
    internal static WaveFormat Read(MMDevice endpoint)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        return Observe(endpoint.CreateAudioClient, static client => client.MixFormat);
    }

    private static TFormat Observe<TClient, TFormat>(Func<TClient> open, Func<TClient, TFormat> read)
        where TClient : IDisposable
    {
        using var client = open();
        return read(client);
    }

    private sealed class Fixture(int epoch, Action released) : IDisposable
    {
        private bool _disposed;
        internal int Read()
        {
            if (_disposed) throw new ObjectDisposedException(nameof(Fixture));
            return epoch;
        }
        public void Dispose()
        {
            if (_disposed) throw new InvalidOperationException("Format observer disposed twice.");
            _disposed = true;
            released();
        }
    }

    internal static void RunSelfTests()
    {
        int opened = 0, closed = 0, live = 0, epoch = 44100;
        Fixture Open()
        {
            if (live != 0) throw new InvalidOperationException("Prior format client was not released.");
            opened++; live++;
            return new Fixture(epoch, () => { closed++; live--; });
        }
        // A cached format would miss this sequence; the old unmanaged
        // property expression would leave its client live between reads.
        for (int i = 0; i < 2048; i++)
        {
            epoch = i % 2 == 0 ? 44100 : 96000;
            int actual = Observe(Open, static client => client.Read());
            if (actual != epoch || live != 0)
                throw new InvalidOperationException("Format observation was cached or leaked.");
        }
        bool rejected = false;
        try { Observe<Fixture, int>(Open, _ => throw new IOException("Injected format query failure")); }
        catch (IOException) { rejected = true; }
        if (!rejected || live != 0 || opened != closed)
            throw new InvalidOperationException("Failed mix-format read leaked its client.");
        rejected = false;
        try { Observe<Fixture, int>(() => throw new IOException("Injected activation failure"), _ => 0); }
        catch (IOException) { rejected = true; }
        if (!rejected || opened != closed || live != 0)
            throw new InvalidOperationException("Activation failure altered observation ownership.");
        Console.WriteLine("PASS: fresh WASAPI format observer releases each owned client, sees changed formats and unwinds read/activation failures (no hardware).");
    }
}
