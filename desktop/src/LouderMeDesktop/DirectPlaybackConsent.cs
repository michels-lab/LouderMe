namespace LouderMeDesktop;

/// <summary>One worker-to-UI consent handoff. Only immutable output labels
/// and a one-shot decision cross threads; the route fence remains with the
/// worker that owns the endpoint. Timeout and rejection authorize nothing.</summary>
internal sealed class DirectPlaybackConsent
{
    private readonly TaskCompletionSource<string> _ready =
        new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource<bool> _decision =
        new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int _used;
    internal Task<string> Ready => _ready.Task;
    internal bool Decide(bool approved) => _decision.TrySetResult(approved);

    internal void AwaitApproval(string name, Action verifyRoute, CancellationToken token,
        TimeSpan? timeout = null)
    {
        if (Interlocked.Exchange(ref _used, 1) != 0)
            throw new InvalidOperationException("Direct playback consent is single-use.");
        token.ThrowIfCancellationRequested();
        verifyRoute();
        token.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(name))
            throw new IOException("Output name unavailable before consent.");
        _ready.SetResult(name);
        // A cancelled/expired UI operation cannot approve a later route.
        bool approved = _decision.Task.WaitAsync(timeout ?? TimeSpan.FromMinutes(2), token)
            .GetAwaiter().GetResult();
        token.ThrowIfCancellationRequested();
        if (!approved) throw new OperationCanceledException("Direct playback not approved.", token);
        verifyRoute();
        token.ThrowIfCancellationRequested();
    }

    internal static void RunSelfTests()
    {
        static void Require(bool result, string message)
        {
            if (!result) throw new InvalidOperationException(message);
        }
        static void Reject<T>(Action action) where T : Exception
        {
            try { action(); }
            catch (T) { return; }
            throw new InvalidOperationException("Invalid direct consent was accepted.");
        }
        var ok = new DirectPlaybackConsent();
        int verifications = 0;
        var worker = Task.Run(() => ok.AwaitApproval("Speaker A", () => verifications++,
            CancellationToken.None, TimeSpan.FromSeconds(5)));
        Require(ok.Ready.Wait(TimeSpan.FromSeconds(5)) && ok.Ready.Result == "Speaker A" &&
            !worker.IsCompleted && verifications == 1, "Direct route was not preflighted before consent.");
        Require(ok.Decide(true) && !ok.Decide(false), "Consent was not one-shot.");
        worker.GetAwaiter().GetResult();
        Require(verifications == 2, "Accepted consent omitted the second route check.");
        Reject<InvalidOperationException>(() => ok.AwaitApproval("A", () => {}, CancellationToken.None));
        var denied = new DirectPlaybackConsent();
        denied.Decide(false);
        verifications = 0;
        Reject<OperationCanceledException>(() => denied.AwaitApproval("A", () => verifications++, CancellationToken.None));
        Require(verifications == 1, "Denied consent advanced to playback.");
        var stale = new DirectPlaybackConsent();
        stale.Decide(true);
        verifications = 0;
        Reject<IOException>(() => stale.AwaitApproval("A", () =>
        {
            if (++verifications == 2) throw new IOException("Route changed while the dialog was open.");
        }, CancellationToken.None));
        using var cancelled = new CancellationTokenSource();
        var stopped = new DirectPlaybackConsent();
        stopped.Decide(true);
        Reject<OperationCanceledException>(() => stopped.AwaitApproval("A", cancelled.Cancel, cancelled.Token));
        Require(!stopped.Ready.IsCompleted, "Cancelled preflight offered consent.");
        var expired = new DirectPlaybackConsent();
        Reject<TimeoutException>(() => expired.AwaitApproval("A", () => {}, CancellationToken.None, TimeSpan.Zero));
        Reject<InvalidOperationException>(() => expired.AwaitApproval("A", () => {}, CancellationToken.None));
        var failed = new DirectPlaybackConsent();
        Reject<IOException>(() => failed.AwaitApproval("A", () => throw new IOException("Preflight failed."), CancellationToken.None));
        Require(!failed.Ready.IsCompleted, "Failed route preflight offered consent.");
        Console.WriteLine("PASS: direct native consent is one-shot, before/after exact route verification, denial, timeout, cancellation and failed preflight.");
    }
}
