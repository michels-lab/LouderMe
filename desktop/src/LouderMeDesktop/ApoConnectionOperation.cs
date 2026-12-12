namespace LouderMeDesktop;

// UI-thread-only lifecycle. The elevated child is deliberately not killed
// or assumed stopped on UAC cancellation/close. Its operation is a
// connection permission only; there is no callback to apply effects.
internal sealed class ApoConnectionOperation
{
    internal enum Outcome { Ineligible, Declined, Failed, Completed }
    internal bool Active { get; private set; }
    internal bool BlocksUserClose => Active;

    internal async Task<Outcome> RunAsync(Func<bool> eligible,
        Func<bool> consent, Func<Task<int>> connect)
    {
        if (Active || !eligible()) return Outcome.Ineligible;
        Active = true;
        try
        {
            if (!consent()) return Outcome.Declined;
            if (!eligible()) return Outcome.Ineligible;
            return await connect() == 0 ? Outcome.Completed : Outcome.Failed;
        }
        finally { Active = false; }
    }

    internal static void RunSelfTests()
    {
        static void Check(bool ok, string error)
        {
            if (!ok) throw new InvalidOperationException(error);
        }
        var op = new ApoConnectionOperation();
        int prompts = 0, starts = 0;
        bool eligible = true;
        bool Deny() { prompts++; Check(op.BlocksUserClose, "Consent not owned."); return false; }
        Task<int> Connect() { starts++; return Task.FromResult(0); }
        Check(op.RunAsync(() => false, Deny, Connect).GetAwaiter().GetResult() == Outcome.Ineligible &&
            prompts == 0 && starts == 0, "Ineligible connection offered a prompt.");
        Check(op.RunAsync(() => true, Deny, Connect).GetAwaiter().GetResult() == Outcome.Declined &&
            prompts == 1 && starts == 0 && !op.Active, "Denied connection launched helper.");
        Check(op.RunAsync(() => eligible, () => { eligible = false; return true; }, Connect)
            .GetAwaiter().GetResult() == Outcome.Ineligible && starts == 0 && !op.Active,
            "Stale consent started elevated helper.");
        var child = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        var active = op.RunAsync(() => true, () =>
        {
            Check(op.Active && op.BlocksUserClose, "Modal consent not reserved.");
            Check(op.RunAsync(() => true, Deny, Connect).GetAwaiter().GetResult() == Outcome.Ineligible,
                "Reentrant modal started second connection.");
            return true;
        }, () => { starts++; return child.Task; });
        Check(op.BlocksUserClose && !active.IsCompleted && starts == 1, "Pending helper not owned.");
        Check(op.RunAsync(() => true, Deny, Connect).GetAwaiter().GetResult() == Outcome.Ineligible,
            "Concurrent elevated helper accepted.");
        child.SetResult(0);
        Check(active.GetAwaiter().GetResult() == Outcome.Completed && !op.BlocksUserClose,
            "Successful exit did not release operation.");
        Check(op.RunAsync(() => true, () => true, () => Task.FromResult(1))
            .GetAwaiter().GetResult() == Outcome.Failed && !op.Active,
            "Failed helper reported successful connection.");
        bool threw = false;
        try { op.RunAsync(() => true, () => true, () => throw new IOException("fixture"))
            .GetAwaiter().GetResult(); }
        catch (IOException) { threw = true; }
        Check(threw && !op.Active, "Launch failure left operation owned.");
        Console.WriteLine("PASS: connection-only UAC lifecycle reserves consent, rejects stale/reentrant starts, blocks user close until child exit and releases on all outcomes.");
    }
}
