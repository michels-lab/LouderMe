namespace LouderMeAudioBridge;

// Independent conservation check. Flush is now measured by the queue owner,
// not inferred as an unexplained residual after stop.
internal readonly record struct PcmTransportReceipt(
    long Enqueued, long Submitted, long Suppressed, long Retained, long Flushed)
{
    internal static PcmTransportReceipt Validate(long enqueued, long submitted,
        long suppressed, long retained, long flushed, long resets)
    {
        if (enqueued < 0 || submitted < 0 || suppressed < 0 || retained < 0 || flushed < 0 ||
            resets < 0 || submitted > enqueued || suppressed > enqueued - submitted ||
            retained > enqueued - submitted - suppressed ||
            flushed != enqueued - submitted - suppressed - retained ||
            (flushed != 0 && resets == 0))
            throw new InvalidDataException("Inconsistent PCM transport conservation receipt.");
        return new(enqueued, submitted, suppressed, retained, flushed);
    }

    internal static void RunSelfTests()
    {
        if (Validate(120, 100, 0, 20, 0, 0).Flushed != 0 ||
            Validate(120, 80, 5, 15, 20, 2).Flushed != 20 ||
            Validate(100, 80, 20, 0, 0, 0).Suppressed != 20)
            throw new InvalidOperationException("Incorrect queue receipt.");
        foreach (var x in new[] {
            (100L, 101L, 0L, 0L, 0L, 0L), (100L, 90L, 11L, 0L, 0L, 0L),
            (100L, 90L, 0L, 11L, 0L, 0L), (100L, 90L, 0L, 0L, 0L, 1L),
            (100L, 90L, 0L, 0L, 10L, 0L), (100L, 90L, 0L, 0L, 9L, 1L),
            (100L, -1L, 0L, 0L, 0L, 0L), (100L, 0L, 0L, 100L, 0L, -1L),
            (long.MaxValue, long.MaxValue, 1L, 0L, 0L, 1L) })
        {
            try { Validate(x.Item1, x.Item2, x.Item3, x.Item4, x.Item5, x.Item6); }
            catch (InvalidDataException) { continue; }
            throw new InvalidOperationException("Impossible or unexplained PCM receipt accepted.");
        }
        Console.WriteLine("PASS: stopped PCM accounting distinguishes submitted, suppressed, retained and flushed frames.");
    }
}
