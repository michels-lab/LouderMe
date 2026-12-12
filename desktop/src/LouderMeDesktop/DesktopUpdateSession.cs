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
    private bool _launching;
    // Exclusive handoff begins BEFORE the shell call, even if that call
    // pumps messages. Success stays latched until this app restarts.
    internal bool InstallationHandoffActive
    {
        get { RequireOwnerThread(); return _launching || LaunchIssued; }
    }
    internal event Action? StateChanged;
    internal bool Busy
    {
        get { RequireOwnerThread(); return _active is not null; }
    }

    // The operation owner is also the source of truth for BOTH views.
    // Observers are only presentation; a disposed/broken view must not
    // revoke a lease, change authorization or turn a launch into a failure.
    private void NotifyStateChanged()
    {
        RequireOwnerThread();
        if (StateChanged is not { } listeners) return;
        foreach (Action listener in listeners.GetInvocationList())
        {
            try { listener(); }
            catch (Exception ex)
            { System.Diagnostics.Debug.WriteLine("LouderMe update view notification failed: " + ex.GetType().Name); }
        }
    }
    public bool IsCurrent(DesktopUpdateCheck? check)
    {
        RequireOwnerThread();
        return check is not null && ReferenceEquals(check, _current);
    }

    public Lease? TryBegin()
    {
        RequireOwnerThread();
        if (_active is not null || InstallationHandoffActive) return null;
        var lease = new Lease(this);
        _active = lease;
        NotifyStateChanged();
        return lease;
    }

    internal sealed class Lease : IDisposable
    {
        private readonly DesktopUpdateSession _session;
        private readonly CancellationTokenSource _source = new();
        private bool _disposed;
        private bool _startedCheck;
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
            _session.NotifyStateChanged();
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
            _session.NotifyStateChanged();
        }
        public void PublishCheck(DesktopUpdateCheck check)
        {
            RequireActive();
            ArgumentNullException.ThrowIfNull(check);
            if (!_startedCheck) throw new InvalidOperationException("No active refresh.");
            _session._current = check;
            _session.NotifyStateChanged();
        }
        public void RequireInstall(DesktopUpdateCheck check, Func<bool> allowed)
        {
            RequireActive();
            if (!_session.IsCurrent(check) || !check.UpdateAvailable || check.Manifest is null)
                throw new InvalidOperationException("Refresh the stable update before installing.");
            if (_session.InstallationHandoffActive)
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
            if (_session.IsCurrent(check))
            {
                _session._current = null;
                _session.NotifyStateChanged();
            }
        }

        public void Launch(DesktopUpdateCheck check, Func<bool> allowed, Action launch)
        {
            RequireInstall(check, allowed);
            // Mark only after Windows accepts the launch. An exception does
            // not lock the user out of a new explicitly requested attempt.
            _session._launching = true;
            try
            {
                _session.NotifyStateChanged();
                // A nested UI observer may request cancellation. Do not
                // call the shell after a revoked lease/selection.
                RequireActive();
                if (!_session.IsCurrent(check))
                    throw new InvalidOperationException("Installer selection changed during handoff.");
                // StateChanged is synchronous and may re-enter WinForms
                // (including a closing window or an audio-state observer).
                // The earlier eligibility result cannot authorize the shell
                // after those callbacks ran. The predicate excludes this
                // lease's OWN installation fence, not unrelated blockers.
                if (!allowed())
                    throw new InvalidOperationException("Audio or window state changed during installer handoff.");
                RequireActive();
                if (!_session.IsCurrent(check))
                    throw new InvalidOperationException("Installer selection changed during final eligibility check.");
                launch();
                _session.LaunchIssued = true;
            }
            finally
            {
                _session._launching = false;
                _session.NotifyStateChanged();
            }
        }
        public void Dispose()
        {
            _session.RequireOwnerThread();
            if (_disposed) return;
            _disposed = true;
            bool owned = ReferenceEquals(_session._active, this);
            if (owned) _session._active = null;
            _source.Dispose();
            if (owned) _session.NotifyStateChanged();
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
        int notifications = 0;
        // One failed view must not deprive the other of state notification,
        // or leave the operation permanently acquired.
        session.StateChanged += () => throw new InvalidOperationException("synthetic disposed view");
        session.StateChanged += () => notifications++;
        // Cross-thread accidental state access must fail without creating a
        // second owner. This is a deterministic regression, not a timing test.
        Task.Run(() =>
        {
            Reject(() => session.TryBegin());
            Reject(() => session.IsCurrent(null));
            Reject(() => { _ = session.Busy; });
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
            Reject(() => fresh.Launch(updated, () => true, () =>
            {
                Check(session.InstallationHandoffActive && !session.LaunchIssued,
                    "Mutating audio work was not fenced before the shell call.");
                throw new InvalidOperationException("synthetic Windows launch failure");
            }));
            Check(!session.LaunchIssued && !session.InstallationHandoffActive,
                "Launch failure permanently blocked retry or audio editing.");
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
        // A nested notification that cancels before the shell call cannot
        // launch; the handoff must unwind and not permanently block audio.
        using (var cancelHandoff = session.TryBegin()!)
        {
            void CancelBeforeShell()
            {
                if (session.InstallationHandoffActive && !session.LaunchIssued)
                    cancelHandoff.Cancel();
            }
            session.StateChanged += CancelBeforeShell;
            try { Reject(() => cancelHandoff.Launch(updated, () => true, () => launches++)); }
            finally { session.StateChanged -= CancelBeforeShell; }
            Check(launches == 0 && !session.InstallationHandoffActive,
                "Cancelled shell handoff launched or retained its audio fence.");
        }
        // Reproduce a synchronous observer that changes eligibility
        // without cancelling the lease or replacing its checked manifest.
        // The old path proceeded directly from NotifyStateChanged to launch.
        using (var changedHandoff = session.TryBegin()!)
        {
            bool allowed = true;
            void ChangeEligibility()
            {
                if (session.InstallationHandoffActive && !session.LaunchIssued)
                    allowed = false;
            }
            session.StateChanged += ChangeEligibility;
            try { Reject(() => changedHandoff.Launch(updated, () => allowed, () => launches++)); }
            finally { session.StateChanged -= ChangeEligibility; }
            Check(!allowed && launches == 0 && !session.InstallationHandoffActive &&
                session.IsCurrent(updated),
                "Eligibility changed by handoff observer was ignored or invalidated unrelated selection.");
        }
        using (var install = session.TryBegin()!)
        {
            install.Launch(updated, () => true, () =>
            {
                Check(session.InstallationHandoffActive && !session.LaunchIssued,
                    "Shell callback had no audio/registry handoff fence.");
                Reject(() => install.Launch(updated, () => true, () => launches++));
                launches++;
            });
            Check(session.InstallationHandoffActive && session.LaunchIssued,
                "Successful shell handoff released audio edits too early.");
            Reject(() => install.Launch(updated, () => true, () => launches++));
        }
        Check(notifications > 10 && !session.Busy, "State observers or lease release failed.");
        Check(launches == 1 && session.LaunchIssued && session.InstallationHandoffActive &&
            session.TryBegin() is null,
            "Duplicate installer launch accepted.");
        Console.WriteLine("WINDOWS_UPDATE_SESSION_CONTRACT_PASS");
    }
}
