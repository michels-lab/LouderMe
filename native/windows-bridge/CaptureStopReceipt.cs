namespace LouderMeAudioBridge;

// Capture processing failure and actual RecordingStopped receipt are
// independent. No fake success or automatic retry after an unconfirmed stop.
internal sealed class CaptureStopReceipt
{
    private readonly TaskCompletionSource<Exception?> _receipt =
        new(TaskCreationOptions.RunContinuationsAsynchronously);
    public bool IsStopped => _receipt.Task.IsCompleted;
    public void MarkStopped(Exception? error) => _receipt.TrySetResult(error);

    public void RequireStopped(TimeSpan timeout)
    {
        if (!_receipt.Task.Wait(timeout))
            throw new IOException("WASAPI stop acknowledgement timed out; route teardown unconfirmed.");
        if (_receipt.Task.GetAwaiter().GetResult() is Exception fault)
            throw new IOException("WASAPI stopped with an error; route proof invalid.", fault);
    }

    public static void StopAll(params Action?[] stops)
    {
        var errors = new List<Exception>();
        foreach (var stop in stops)
        {
            try { stop?.Invoke(); }
            catch (Exception ex) { errors.Add(ex); }
        }
        if (errors.Count > 0)
            throw new IOException("One or more owned audio streams did not stop cleanly.",
                new AggregateException(errors));
    }

    public static void RunSelfTests()
    {
        var receipt = new CaptureStopReceipt();
        if (receipt.IsStopped) throw new InvalidOperationException("False stop receipt.");
        static void Reject(Action action)
        {
            try { action(); }
            catch (IOException) { return; }
            throw new InvalidOperationException("Unconfirmed or failed shutdown accepted.");
        }
        Reject(() => receipt.RequireStopped(TimeSpan.Zero));
        receipt.MarkStopped(null);
        receipt.RequireStopped(TimeSpan.Zero);
        var failed = new CaptureStopReceipt();
        failed.MarkStopped(new IOException("synthetic WASAPI failure"));
        Reject(() => failed.RequireStopped(TimeSpan.Zero));
        int stopped = 0;
        Reject(() => StopAll(() => throw new IOException("synthetic stop failure"),
            () => stopped++, null, () => stopped++));
        if (stopped != 2) throw new InvalidOperationException("Cleanup skipped other streams.");
        Console.WriteLine("PASS: genuine capture stop receipt, timeout/fault rejection and complete owned cleanup.");
    }
}
