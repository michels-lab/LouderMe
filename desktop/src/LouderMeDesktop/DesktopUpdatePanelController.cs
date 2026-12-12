namespace LouderMeDesktop;

// The same controller drives the existing Home and About controls. Only
// the window that owns a lease can cancel it or publish progress/results.
internal sealed class DesktopUpdatePanelController
{
    private readonly DesktopUpdateSession _session;
    private readonly Button _button;
    private readonly Label _status;
    private readonly Func<bool> _alive;
    private readonly Func<bool> _allowed;
    private readonly Func<CancellationToken, Task<DesktopUpdateCheck>> _check;
    private readonly Func<DesktopUpdateManifest, IProgress<int>?, CancellationToken, Task<string>> _download;
    private readonly Func<DesktopUpdateManifest, CancellationToken, Task> _verifySelection;
    private readonly Func<string, DesktopUpdateManifest, CancellationToken, Task<DesktopUpdateService.PreparedInstaller>> _prepare;
    private DesktopUpdateSession.Lease? _lease;
    private DesktopUpdateCheck? _shownCheck;
    private bool _closed;

    public DesktopUpdatePanelController(DesktopUpdateService service, Button button,
        Label status, Func<bool> alive, Func<bool> allowed)
        : this(service.Session, button, status, alive, allowed,
            service.CheckAsync, service.DownloadInstallerAsync, service.VerifySelectedManifestAsync,
            service.PrepareInstallerAsync) { }

    private DesktopUpdatePanelController(DesktopUpdateSession session, Button button,
        Label status, Func<bool> alive, Func<bool> allowed,
        Func<CancellationToken, Task<DesktopUpdateCheck>> check,
        Func<DesktopUpdateManifest, IProgress<int>?, CancellationToken, Task<string>> download,
        Func<DesktopUpdateManifest, CancellationToken, Task> verifySelection,
        Func<string, DesktopUpdateManifest, CancellationToken, Task<DesktopUpdateService.PreparedInstaller>> prepare)
    {
        _session = session;
        _button = button;
        _status = status;
        _alive = alive;
        _allowed = allowed;
        _check = check;
        _download = download;
        _verifySelection = verifySelection;
        _prepare = prepare;
        _session.StateChanged += SynchronizeView;
    }

    private bool Alive => !_closed && _alive() && !_button.IsDisposed && !_status.IsDisposed;
    private bool CanInstall => Alive && !StorePackageContext.IsPackaged &&
        !DeveloperMode.Enabled && _allowed();

    public void Close()
    {
        if (_closed) return;
        _closed = true;
        _session.StateChanged -= SynchronizeView;
        _lease?.Cancel(); // retains lease until the awaited operation unwinds
    }

    // A newly opened About view must see the current busy/launch state
    // after its controls have been built. Existing views receive synchronous
    // state changes even if they never click again.
    internal void SynchronizeView()
    {
        if (!Alive || StorePackageContext.IsPackaged || DeveloperMode.Enabled) return;
        if (_shownCheck is { } shown && !_session.IsCurrent(shown))
        {
            _shownCheck = null;
            if (_lease is null && !_session.LaunchIssued)
                ShowStatus("Stable selection refreshed elsewhere · check again", BrandColors.Muted);
        }
        RefreshButton();
    }

    public Task CheckOnStartupAsync() => RunAsync(forceCheck: true, silent: true);
    public Task HandleActionAsync() => RunAsync(forceCheck: false, silent: false);

    private void ShowStatus(string message, Color color)
    {
        if (!Alive) return;
        _status.Text = message;
        _status.ForeColor = color;
    }

    private void RefreshButton()
    {
        if (!Alive || StorePackageContext.IsPackaged || DeveloperMode.Enabled) return;
        if (_session.LaunchIssued)
        {
            _button.Enabled = false;
            _button.Text = "Installer opened";
            ShowStatus("Installer opened · restart LouderMe to check again", BrandColors.Cyan);
            return;
        }
        if (_lease is { } owned)
        {
            _button.Enabled = !owned.Token.IsCancellationRequested;
            _button.Text = owned.Token.IsCancellationRequested ? "Cancelling…" : "Cancel";
            return;
        }
        if (_session.Busy)
        {
            _button.Enabled = false;
            _button.Text = "Update in progress";
            return;
        }
        _button.Enabled = true;
        _button.Text = _shownCheck is { UpdateAvailable: true } shown &&
            _session.IsCurrent(shown) ? $"Install v{shown.LatestVersion}" : "Check updates";
    }

    private async Task VerifyConsentAsync(DesktopUpdateSession.Lease lease,
        DesktopUpdateCheck selected, DesktopUpdateManifest manifest)
    {
        try
        {
            await _verifySelection(manifest, lease.Token);
            lease.Token.ThrowIfCancellationRequested();
        }
        catch
        {
            // A network failure is not evidence the release is still offered.
            // Never silently swap to the newest manifest or keep stale consent.
            lease.InvalidateInstall(selected);
            _shownCheck = null;
            throw;
        }
    }

    private async Task RunAsync(bool forceCheck, bool silent)
    {
        if (!Alive || StorePackageContext.IsPackaged || DeveloperMode.Enabled) return;
        if (_lease is { } owned)
        {
            if (!forceCheck)
            {
                owned.Cancel();
                ShowStatus("Cancelling update…", BrandColors.Muted);
                _button.Enabled = false;
                _button.Text = "Cancelling…";
            }
            return;
        }
        if (_session.LaunchIssued)
        {
            ShowStatus("Installer already opened · restart LouderMe to check again", BrandColors.Muted);
            RefreshButton();
            return;
        }
        using var lease = _session.TryBegin();
        if (lease is null)
        {
            if (!silent)
                ShowStatus("Another LouderMe update operation is active · retry", BrandColors.Gold);
            return;
        }
        _lease = lease;
        bool downloading = false;
        try
        {
            RefreshButton();
            if (!forceCheck && _shownCheck is { UpdateAvailable: true, Manifest: { } manifest } selected &&
                _session.IsCurrent(selected))
            {
                if (!CanInstall)
                {
                    ShowStatus("Finish audio recovery before installing", BrandColors.Gold);
                    return;
                }
                lease.RequireInstall(selected, () => CanInstall);
                ShowStatus("Rechecking selected stable release…", BrandColors.Gold);
                await VerifyConsentAsync(lease, selected, manifest);
                lease.RequireInstall(selected, () => CanInstall);
                downloading = true;
                ShowStatus("Downloading verified installer…", BrandColors.Gold);
                var progress = new Progress<int>(percent =>
                {
                    // Progress<T> posts to the UI queue; stale callbacks may
                    // arrive after cancellation, completion or disposal.
                    if (downloading && ReferenceEquals(_lease, lease) &&
                        !lease.Token.IsCancellationRequested && Alive)
                        ShowStatus($"Downloading · {percent}%", BrandColors.Gold);
                });
                string path = await _download(manifest, progress, lease.Token);
                downloading = false;
                lease.Token.ThrowIfCancellationRequested();
                if (!CanInstall)
                {
                    ShowStatus("Installer verified · finish audio recovery, then retry", BrandColors.Gold);
                    return;
                }
                ShowStatus("Verifying downloaded installer…", BrandColors.Gold);
                using var prepared = await _prepare(path, manifest, lease.Token);
                lease.RequireInstall(selected, () => CanInstall);
                ShowStatus("Rechecking stable release before opening installer…", BrandColors.Gold);
                await VerifyConsentAsync(lease, selected, manifest);
                // The file remains protected through this last UI-thread
                // consent gate. No expensive hash or await follows it.
                lease.Launch(selected, () => CanInstall, prepared.Launch);
                ShowStatus("Installer opened · restart LouderMe to check again", BrandColors.Cyan);
            }
            else
            {
                // A different surface may have refreshed or invalidated the
                // displayed manifest. Never convert a Check button into an
                // implicit installation; require a subsequent explicit click.
                lease.StartCheck();
                _shownCheck = null;
                if (!silent) ShowStatus("Checking stable channel…", BrandColors.Muted);
                var result = await _check(lease.Token);
                lease.Token.ThrowIfCancellationRequested();
                if (!Alive) return;
                lease.PublishCheck(result);
                _shownCheck = result;
                ShowStatus(result.UpdateAvailable
                    ? $"v{result.LatestVersion} available"
                    : $"v{result.CurrentVersion} · current",
                    result.UpdateAvailable ? BrandColors.Gold : BrandColors.Cyan);
            }
        }
        catch (OperationCanceledException)
        {
            if (!silent)
                ShowStatus(lease.Token.IsCancellationRequested
                    ? "Update cancelled" : "Update timed out · retry", BrandColors.Muted);
        }
        catch (Exception ex)
        {
            // Keep raw response/redirect URLs and local paths out of the UI.
            // A failed install can be retried; a failed check invalidated the
            // shared selection before doing I/O.
            if (!silent)
                ShowStatus(ex is InvalidDataException
                    ? "Update integrity check failed · retry"
                    : "Update failed · retry", BrandColors.Red);
        }
        finally
        {
            downloading = false;
            _lease = null;
            // Dispose publishes the shared idle/launch state AFTER the
            // owner's local lease is cleared. No premature enabled button.
            lease.Dispose();
        }
    }

    private sealed class FixtureHold(Action release) : IDisposable
    {
        public void Dispose() => release();
    }

    internal static void RunSelfTests(DesktopUpdateManifest manifest)
    {
        // The normal controller requires a live UI dispatcher. Previously
        // tests simulated a message loop with DoEvents + sleeps; a racing
        // continuation could be observed before its "prior" marker was read.
        // Run the same real UI event loop as Home/About and await named
        // task handshakes. No elapsed-time assumption controls test ordering.
        using var host = new Form { ShowInTaskbar = false, Text = "LouderMe update contract" };
        Exception? failure = null;
        bool completed = false;
        host.Shown += async (_, _) =>
        {
            try
            {
                if (SynchronizationContext.Current is not WindowsFormsSynchronizationContext)
                    throw new InvalidOperationException("Real WinForms update dispatcher not installed.");
                await RunUiSelfTestsAsync(host, manifest).WaitAsync(TimeSpan.FromSeconds(45));
                completed = true;
            }
            catch (Exception ex) { failure = ex; }
            finally { host.Close(); }
        };
        Application.Run(host);
        if (failure is not null)
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
        if (!completed) throw new InvalidOperationException("Update UI contract exited before completion.");
    }

    private static async Task RunUiSelfTestsAsync(Form host, DesktopUpdateManifest manifest)
    {
        // Actual WinForms Button/Label and the production controller; only
        // transport and shell-launch callbacks are injected. No network,
        // installer, persistent settings or audio endpoint is used.
        using var homeButton = new Button();
        using var homeStatus = new Label();
        using var aboutButton = new Button();
        using var aboutStatus = new Label();
        host.Controls.AddRange([homeButton, homeStatus, aboutButton, aboutStatus]);
        var session = new DesktopUpdateSession();
        var check = new DesktopUpdateCheck(true, new Version(0, 1, 20),
            new Version(0, 1, 21), manifest, "fixture");
        int checks = 0, downloads = 0, launches = 0, verifies = 0;
        bool allowed = true, rejectFeed = false, waitFeed = false;
        TaskCompletionSource? pendingVerify = null;
        TaskCompletionSource? verificationEntered = null;
        CancellationToken verifyToken = default;
        Task Verify(DesktopUpdateManifest selected, CancellationToken token)
        {
            verifies++;
            verifyToken = token;
            token.ThrowIfCancellationRequested();
            if (selected != manifest || rejectFeed)
                throw new InvalidDataException("synthetic feed withdrawal or replacement");
            if (!waitFeed) return Task.CompletedTask;
            pendingVerify = new(TaskCreationOptions.RunContinuationsAsynchronously);
            verificationEntered?.TrySetResult();
            return pendingVerify.Task; // deliberately ignore cancellation until released
        }
        IProgress<int>? late = null;
        CancellationToken downloadToken = default;
        TaskCompletionSource<string>? pending = null;
        Task<DesktopUpdateCheck> Check(CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            checks++;
            return Task.FromResult(check with { Message = $"fixture-{checks}" });
        }
        Task<string> Download(DesktopUpdateManifest _, IProgress<int>? progress, CancellationToken token)
        {
            downloads++;
            late = progress;
            downloadToken = token;
            pending = new(TaskCreationOptions.RunContinuationsAsynchronously);
            return pending.Task; // deliberately ignores cancellation until test releases it
        }
        bool waitPrepare = false;
        int disposedPreparations = 0;
        CancellationToken prepareToken = default;
        TaskCompletionSource<DesktopUpdateService.PreparedInstaller>? pendingPrepare = null;
        TaskCompletionSource? preparationEntered = null;
        DesktopUpdateService.PreparedInstaller Prepared() =>
            new(new FixtureHold(() => disposedPreparations++), () =>
            {
                if (!session.InstallationHandoffActive || session.LaunchIssued)
                    throw new InvalidOperationException("UI shell callback bypassed exclusive installation handoff.");
                launches++;
            });
        Task<DesktopUpdateService.PreparedInstaller> Prepare(string _, DesktopUpdateManifest selected, CancellationToken token)
        {
            if (selected != manifest) throw new InvalidDataException("Wrong prepared manifest.");
            token.ThrowIfCancellationRequested();
            prepareToken = token;
            if (!waitPrepare) return Task.FromResult(Prepared());
            pendingPrepare = new(TaskCreationOptions.RunContinuationsAsynchronously);
            preparationEntered?.TrySetResult();
            return pendingPrepare.Task; // deliberately ignores cancellation until test releases it
        }
        void Assert(bool ok, string reason)
        {
            if (!ok) throw new InvalidOperationException(reason);
        }
        static async Task Finish(Task task)
        {
            await task.WaitAsync(TimeSpan.FromSeconds(10));
            // Progress<T> posts are dispatched by the actual message pump.
            await Task.Yield();
        }
        // UI ownership is explicit; worker continuations may only return
        // through the dispatcher, never mutate the shared operation owner.
        Assert(SynchronizationContext.Current is WindowsFormsSynchronizationContext,
            "Missing UI synchronization context in contract body.");
        var home = new DesktopUpdatePanelController(session, homeButton, homeStatus,
            () => true, () => allowed, Check, Download, Verify, Prepare);
        var about = new DesktopUpdatePanelController(session, aboutButton, aboutStatus,
            () => true, () => allowed, Check, Download, Verify, Prepare);
        await Finish(home.CheckOnStartupAsync());
        Assert(homeButton.Text == "Install v0.1.21" && homeButton.Enabled,
            "Home failed to display its own checked release.");
        await Finish(about.HandleActionAsync());
        Assert(homeButton.Text == "Check updates" && homeButton.Enabled &&
            homeStatus.Text.Contains("refreshed elsewhere", StringComparison.Ordinal) &&
            aboutButton.Text == "Install v0.1.21",
            "About refresh left stale Home install consent visible.");
        await Finish(home.HandleActionAsync()); // About invalidated Home's displayed selection
        Assert(checks == 3 && downloads == 0, "Stale Home consent was treated as install.");
        allowed = false;
        await Finish(home.HandleActionAsync());
        Assert(downloads == 0, "Audio recovery bypassed before download.");
        allowed = true;
        var transfer = home.HandleActionAsync();
        Assert(downloads == 1 && !transfer.IsCompleted && homeButton.Text == "Cancel" &&
            homeButton.Enabled && !aboutButton.Enabled && aboutButton.Text == "Update in progress",
            "Download did not acquire exclusive visible UI lease.");
        using var lateButton = new Button();
        using var lateStatus = new Label();
        host.Controls.AddRange([lateButton, lateStatus]);
        var lateAbout = new DesktopUpdatePanelController(session, lateButton, lateStatus,
            () => true, () => allowed, Check, Download, Verify, Prepare);
        lateAbout.SynchronizeView();
        Assert(!lateButton.Enabled && lateButton.Text == "Update in progress",
            "About opened during transfer offered another update operation.");
        await Finish(about.HandleActionAsync());
        Assert(checks == 3 && downloads == 1, "About started while Home owned the lease.");
        await Finish(home.HandleActionAsync()); // explicit user cancellation
        Assert(downloadToken.IsCancellationRequested && !homeButton.Enabled && !aboutButton.Enabled &&
            !lateButton.Enabled, "Cancel transferred or exposed an active lease.");
        late!.Report(77);
        await Finish(about.HandleActionAsync());
        Assert(checks == 3, "Cancelled owner released its lease before I/O completed.");
        pending!.SetResult("synthetic.exe");
        await Finish(transfer);
        Assert(launches == 0 && homeStatus.Text == "Update cancelled" &&
            homeButton.Enabled && aboutButton.Enabled && lateButton.Enabled,
            "Cancelled download launched or failed to release visible ownership.");
        await Finish(about.HandleActionAsync()); // refresh stale About
        var closedTransfer = about.HandleActionAsync();
        Assert(downloads == 2, "About did not acquire new transfer.");
        about.Close();
        Assert(downloadToken.IsCancellationRequested, "About close did not cancel its transfer.");
        pending!.SetResult("synthetic.exe");
        await Finish(closedTransfer);
        Assert(launches == 0, "Closed About launched an installer.");
        await Finish(home.HandleActionAsync()); // refresh after About
        var blockedTransfer = home.HandleActionAsync();
        allowed = false; // recovery started during transfer
        pending!.SetResult("synthetic.exe");
        await Finish(blockedTransfer);
        Assert(launches == 0, "Late audio recovery was ignored.");
        allowed = true;

        // Publisher withdrawal before download invalidates both surfaces.
        int before = downloads;
        rejectFeed = true;
        await Finish(home.HandleActionAsync());
        Assert(downloads == before && launches == 0 && homeButton.Text == "Check updates",
            "Withdrawn release retained download authorization.");
        rejectFeed = false;
        await Finish(home.HandleActionAsync()); // explicit fresh check, not implicit install
        Assert(downloads == before, "Fresh check silently downloaded a replacement.");

        // A valid download cannot authorize a release changed during transfer.
        var withdrawn = home.HandleActionAsync();
        Assert(downloads == before + 1, "Consented download did not start.");
        rejectFeed = true;
        pending!.SetResult("synthetic.exe");
        await Finish(withdrawn);
        Assert(launches == 0 && homeButton.Text == "Check updates",
            "Changed release after transfer launched or retained consent.");
        rejectFeed = false;
        await Finish(home.HandleActionAsync());

        // Cancellation while waiting for a fresh feed retains the lease and
        // cannot start a download once the ignored cancellation unwinds.
        waitFeed = true;
        before = downloads;
        var waiting = home.HandleActionAsync();
        Assert(!waiting.IsCompleted && downloads == before, "Feed check did not precede transfer.");
        await Finish(home.HandleActionAsync());
        Assert(verifyToken.IsCancellationRequested && session.TryBegin() is null,
            "Revalidation cancellation released the operation early.");
        pendingVerify!.SetResult();
        await Finish(waiting);
        Assert(downloads == before && launches == 0 && homeButton.Text == "Check updates",
            "Cancelled feed check downloaded or kept stale consent.");
        waitFeed = false;
        await Finish(home.HandleActionAsync());

        // Audio work beginning after download but during revalidation must
        // still block the final launch.
        var lateAudio = home.HandleActionAsync();
        waitFeed = true;
        var priorVerify = pendingVerify;
        verificationEntered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        pending!.SetResult("synthetic.exe");
        await verificationEntered.Task.WaitAsync(TimeSpan.FromSeconds(10));
        Assert(!ReferenceEquals(priorVerify, pendingVerify), "Post-transfer verification did not start.");
        verificationEntered = null;
        allowed = false;
        pendingVerify!.SetResult();
        await Finish(lateAudio);
        Assert(launches == 0, "Late audio activity bypassed final gate.");
        allowed = true;
        waitFeed = false;
        // Cancel while the final hash is pending. An uncooperative worker
        // cannot transfer the lease or launch; its returned handle is disposed.
        waitPrepare = true;
        preparationEntered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        int priorDisposals = disposedPreparations;
        var preparing = home.HandleActionAsync();
        pending!.SetResult("synthetic.exe");
        await preparationEntered.Task.WaitAsync(TimeSpan.FromSeconds(10));
        Assert(homeButton.Text == "Cancel" && !lateButton.Enabled,
            "Preparation did not preserve the single responsive UI owner.");
        await Finish(home.HandleActionAsync());
        Assert(prepareToken.IsCancellationRequested && session.TryBegin() is null,
            "Preparation cancellation released the lease prematurely.");
        pendingPrepare!.SetResult(Prepared());
        await Finish(preparing);
        Assert(launches == 0 && disposedPreparations == priorDisposals + 1 &&
            homeButton.Enabled && lateButton.Enabled, "Cancelled preparation leaked or launched.");

        // Audio state changes while hashing, before the last feed check.
        preparationEntered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        priorDisposals = disposedPreparations;
        var changedDuringHash = home.HandleActionAsync();
        pending!.SetResult("synthetic.exe");
        await preparationEntered.Task.WaitAsync(TimeSpan.FromSeconds(10));
        allowed = false;
        pendingPrepare!.SetResult(Prepared());
        await Finish(changedDuringHash);
        Assert(launches == 0 && disposedPreparations == priorDisposals + 1,
            "Preparation completion ignored changed audio state or leaked its handle.");
        allowed = true;
        waitPrepare = false;
        preparationEntered = null;
        // Exercise the real UI controller, not only the lease: an
        // observer synchronously changes eligibility while the final
        // handoff is published, after hash and stable feed revalidation.
        priorDisposals = disposedPreparations;
        void BlockDuringHandoff()
        {
            if (session.InstallationHandoffActive && !session.LaunchIssued)
                allowed = false;
        }
        session.StateChanged += BlockDuringHandoff;
        try
        {
            var blockedHandoff = home.HandleActionAsync();
            pending!.SetResult("synthetic.exe");
            await Finish(blockedHandoff);
            Assert(!allowed && launches == 0 && !session.InstallationHandoffActive &&
                disposedPreparations == priorDisposals + 1 && homeButton.Enabled && lateButton.Enabled,
                "Synchronous handoff eligibility change launched or leaked the prepared installer.");
        }
        finally { session.StateChanged -= BlockDuringHandoff; }
        allowed = true;
        int beforeSuccess = verifies;
        var success = home.HandleActionAsync();
        pending!.SetResult("synthetic.exe");
        await Finish(success);
        late!.Report(99);
        await Task.Yield();
        Assert(verifies == beforeSuccess + 2 && launches == 1 && session.LaunchIssued &&
            session.InstallationHandoffActive && !homeButton.Enabled &&
            !lateButton.Enabled && lateButton.Text == "Installer opened" &&
            lateStatus.Text.StartsWith("Installer opened", StringComparison.Ordinal) &&
            homeStatus.Text.StartsWith("Installer opened", StringComparison.Ordinal),
            "Successful launch/late progress fence failed.");
        await Finish(home.HandleActionAsync());
        Assert(launches == 1, "Duplicate installer launch issued.");
        home.Close();
        lateAbout.Close();
        Console.WriteLine("PASS: shared update owner drives Home/About busy, cancelled, invalidated, and launched states, including About opened mid-transfer.");
        Console.WriteLine("WINDOWS_UPDATE_TWO_SURFACE_UI_CONTRACT_PASS");
        Console.WriteLine("PASS: fresh stable manifest before/after download, withdrawal, replacement, cancellation and final audio gate.");
    }
}
