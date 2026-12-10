namespace LouderMeDesktop;

// Single UI-thread operation owner shared by Home and every About window.
// Cancellation requests never transfer ownership; only the task's finally
// can release its lease. No network, WinForms, or process access in this gate.
internal sealed class DesktopUpdateSession
{
    private readonly int _ownerThread = Environment.CurrentManagedThreadId;
    private void RequireOwnerThread()
    {
        if (Environment.CurrentManagedThreadId != _ownerThread)
            throw new InvalidOperationException("Desktop update state belongs to its UI dispatcher.");
    }

    private Lease? _active;
    private DesktopUpdateCheck? _current;
    public bool LaunchIssued { get; private set; }
    public bool IsCurrent(DesktopUpdateCheck? check)
    {
        RequireOwnerThread();
        return check is not null && ReferenceEquals(check, _current);
    }

    public Lease? TryBegin()
    {
        RequireOwnerThread();
        if (_active is not null || LaunchIssued) return null;
        return _active = new Lease(this);
    }

    internal sealed class Lease : IDisposable
    {
        private readonly DesktopUpdateSession _session;
        private readonly CancellationTokenSource _source = new();
        private bool _disposed;
        private bool _startedCheck;
        private bool _launching;
        internal Lease(DesktopUpdateSession session)
        {
            _session = session;
            Token = _source.Token;
        }
        public CancellationToken Token { get; }
        public void Cancel()
        {
            _session.RequireOwnerThread();
            if (_disposed || Token.IsCancellationRequested) return;
            if (_startedCheck) _session._current = null;
            try { _source.Cancel(); }
            catch (AggregateException) { /* token remains cancelled; task still owns lease */ }
        }
        private void RequireActive()
        {
            _session.RequireOwnerThread();
            if (_disposed || !ReferenceEquals(_session._active, this))
                throw new InvalidOperationException("Update operation no longer owns the session.");
            Token.ThrowIfCancellationRequested();
        }
        public void StartCheck()
        {
            RequireActive();
            // Failed or cancelled refresh must never authorize a stale install.
            _startedCheck = true;
            _session._current = null;
        }
        public void PublishCheck(DesktopUpdateCheck check)
        {
            RequireActive();
            ArgumentNullException.ThrowIfNull(check);
            if (!_startedCheck) throw new InvalidOperationException("No active refresh.");
            _session._current = check;
        }
        public void RequireInstall(DesktopUpdateCheck check, Func<bool> allowed)
        {
            RequireActive();
            if (!_session.IsCurrent(check) || !check.UpdateAvailable || check.Manifest is null)
                throw new InvalidOperationException("Refresh the stable update before installing.");
            if (_session.LaunchIssued || _launching)
                throw new InvalidOperationException("Installer already opened in this LouderMe session.");
            if (!allowed())
                throw new InvalidOperationException("Finish audio recovery or close the conflicting action before installing.");
        }
        // A failed publisher revalidation revokes this exact consent in
        // both surfaces. Cancellation alone never transfers the lease.
        public void InvalidateInstall(DesktopUpdateCheck check)
        {
            _session.RequireOwnerThread();
            if (_disposed || !ReferenceEquals(_session._active, this))
                throw new InvalidOperationException("Update operation no longer owns the session.");
            if (_session.IsCurrent(check)) _session._current = null;
        }

        public void Launch(DesktopUpdateCheck check, Func<bool> allowed, Action launch)
        {
            RequireInstall(check, allowed);
            // Mark only after Windows accepts the launch. An exception does
            // not lock the user out of a new explicitly requested attempt.
            _launching = true;
            try
            {
                launch();
                _session.LaunchIssued = true;
            }
            finally { _launching = false; }
        }
        public void Dispose()
        {
            _session.RequireOwnerThread();
            if (_disposed) return;
            _disposed = true;
            if (ReferenceEquals(_session._active, this)) _session._active = null;
            _source.Dispose();
        }
    }

    internal static void RunSelfTests(DesktopUpdateManifest manifest)
    {
        static void Check(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }
        static void Reject(Action action)
        {
            try { action(); }
            catch (Exception ex) when (ex is InvalidOperationException or OperationCanceledException) { return; }
            throw new Exception("Unsafe update operation accepted.");
        }
        var session = new DesktopUpdateSession();
        // Cross-thread accidental state access must fail without creating a
        // second owner. This is a deterministic regression, not a timing test.
        Task.Run(() =>
        {
            Reject(() => session.TryBegin());
            Reject(() => session.IsCurrent(null));
        }).GetAwaiter().GetResult();
        var check = new DesktopUpdateCheck(true, new Version(0, 1, 20),
            new Version(0, 1, 21), manifest, "fixture");
        int launches = 0;
        using (var first = session.TryBegin()!)
        {
            first.StartCheck();
            Task.Run(() =>
            {
                Reject(first.Cancel);
                Reject(first.Dispose);
                Reject(() => first.PublishCheck(check));
            }).GetAwaiter().GetResult();
            Check(!first.Token.IsCancellationRequested, "Worker altered active UI ownership.");
            Check(session.TryBegin() is null, "Home/About overlap accepted.");
            first.PublishCheck(check);
            first.Cancel();
            Check(session.TryBegin() is null, "Cancelled lease released before task unwound.");
            Reject(() => first.PublishCheck(check));
            Reject(() => first.Launch(check, () => true, () => launches++));
        }
        Check(!session.IsCurrent(check), "Cancelled refresh retained authorization.");
        using (var refresh = session.TryBegin()!)
        {
            refresh.StartCheck();
            Reject(() => refresh.RequireInstall(check, () => true));
            // A failure after StartCheck cannot resurrect the old manifest.
        }
        Check(!session.IsCurrent(check), "Failed refresh retained stale authorization.");
        var updated = check with { Message = "fresh" };
        using (var fresh = session.TryBegin()!)
        {
            fresh.StartCheck();
            fresh.PublishCheck(updated);
            Reject(() => fresh.RequireInstall(check, () => true));
            Reject(() => fresh.RequireInstall(updated, () => false));
            // Recovery can start while download is in progress.
            fresh.RequireInstall(updated, () => true);
            Reject(() => fresh.Launch(updated, () => false, () => launches++));
            Reject(() => fresh.Launch(updated, () => true,
                () => throw new InvalidOperationException("synthetic Windows launch failure")));
            Check(!session.LaunchIssued, "Launch failure permanently blocked retry.");
        }
        using (var revoke = session.TryBegin()!)
        {
            revoke.RequireInstall(updated, () => true);
            revoke.InvalidateInstall(updated);
            Reject(() => revoke.Launch(updated, () => true, () => launches++));
            Check(session.TryBegin() is null, "Revoked lease released prematurely.");
        }
        Check(!session.IsCurrent(updated), "Revoked manifest remained current.");
        using (var refresh = session.TryBegin()!)
        {
            refresh.StartCheck();
            refresh.PublishCheck(updated);
        }
        using (var install = session.TryBegin()!)
        {
            install.Launch(updated, () => true, () => launches++);
            Reject(() => install.Launch(updated, () => true, () => launches++));
        }
        Check(launches == 1 && session.LaunchIssued && session.TryBegin() is null,
            "Duplicate installer launch accepted.");
        Console.WriteLine("WINDOWS_UPDATE_SESSION_CONTRACT_PASS");
    }
}
