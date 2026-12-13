using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Security.Principal;

namespace LouderMeDesktop;

internal sealed class MainForm : Form
{
    private readonly AudioDeviceController _audio = new();
    private readonly EqualizerApoEngine _apo = new();
    private DesktopAudioSettings _settings = DesktopSettingsStore.Load();
    private readonly DesktopUpdateService _updates = new();

    private readonly Label _deviceValue = new();
    private readonly DarkOutputPicker _outputPicker = new();
    private readonly CheckBox _followDefaultOutput = new();
    private readonly ToolTip _outputHelpTip = new();
    private bool _refreshingOutputChoices;
    private string? _lastManualOutputId;
    private readonly Label _volumeValue = new();
    private readonly RouteBoundVolumeTrackBar _volume = new();
    private readonly CheckBox _mute = new();
    private readonly CheckBox _startWithWindows = new();
    private readonly Label _startupRegistrationInfo = new();
    private StartupRegistration _startupRegistration;

    private readonly CheckBox _boostEnabled = new();
    private readonly TrackBar _boost = new();
    private readonly Label _boostValue = new();
    private readonly Label _boostDb = new();
    private readonly Label _engineStatus = new();
    private readonly Button _connectEngineAction = new();
    private readonly Button _nativeRouteCheckAction = new();
    private readonly Button _nativeRouteLabAction = new();
    private readonly Button _nativeDirectAction = new();
    private bool _nativeDirectOpen;
    private readonly Button _audioPathTestAction = new();
    private FlowLayoutPanel? _boostQuickActions;
    private bool _diagnosticRunning;
    private readonly ApoConnectionOperation _connection = new();
    private bool _connectingEngine => _connection.Active;
    private bool _closingForProbe;
    private CancellationTokenSource? _nativeCheckCancellation;
    private Task<NativeRouteStatus>? _nativeCheckTask;
    private bool _waitingForNativeCheckExit;
    private ApoListeningProbe? _activeListeningProbe;
    private ApoListeningEvidence? _lastAudioTestEvidence;
    private bool _startupProbeRecoveryBlocked;
    private bool ProbeBusy => _diagnosticRunning || _nativeDirectOpen || _startupProbeRecoveryBlocked ||
        _activeListeningProbe?.RestorationPending == true;
    private bool InstallerHandoff => _updates.Session.InstallationHandoffActive;
    private bool _neutralizingEffects;
    private bool AudioOperationActive => ProbeBusy || _connectingEngine || _neutralizingEffects;
    private bool AudioEditBlocked => AudioOperationActive || InstallerHandoff;
    private bool PreferencesRecoveryRequired => DesktopSettingsStore.RequiresExplicitRecovery(_settings);
    private bool EffectEditBlocked => AudioEditBlocked || PreferencesRecoveryRequired;
    private readonly List<Control> _installationSensitiveControls = new();
    private Button? _refreshEngineAction;
    private Button? _reapplySavedAction;
    private Button? _neutralizeLiveAction;
    private bool _handoffDisplayed;
    private string? _lastObservedOutputId;
    private long _lastObservedRouteRevision = -1;
    private readonly PlaybackVolumeIntent _volumeIntent = new();
    private string? _startupProbeRecoveryNotice;
    private readonly CheckBox _eqEnabled = new();
    private readonly ComboBox _preset = new();
    private readonly NumericUpDown[] _eqBands = new NumericUpDown[7];
    private readonly Label[] _eqBandValues = new Label[7];
    private readonly AudioPulseControl _boostWave = new();
    private readonly EqCurveControl _eqWave = new();
    private readonly Label _updateStatus = new();
    private readonly Button _updateAction = new();
    private readonly PictureBox _officialLogo = new();
    private readonly Button _aboutAction = new();
    private IMessageFilter? _wheelFilter;
    private Panel? _contentViewport;
    private readonly DesktopUpdatePanelController _updateController;

    private bool _loading;
    private readonly System.Windows.Forms.Timer _deviceVolumeSyncTimer = new() { Interval = 1500 };
    private readonly System.Windows.Forms.Timer _eqApplyTimer = new() { Interval = 180 };
    private readonly System.Windows.Forms.Timer _boostApplyTimer = new() { Interval = 220 };
    private bool _eqApplyPending;
    private bool _boostApplyPending;

    private static readonly Color Bg = Color.FromArgb(6, 9, 16);
    private static readonly Color Surface = Color.FromArgb(12, 20, 34);
    private static readonly Color Line = Color.FromArgb(35, 63, 92);
    private static readonly Color TextPrimary = Color.FromArgb(239, 246, 255);
    private static readonly Color Muted = Color.FromArgb(139, 161, 184);
    private static readonly Color Cyan = Color.FromArgb(48, 199, 255);
    private static readonly Color Gold = Color.FromArgb(242, 186, 73);
    private static readonly Color Red = Color.FromArgb(255, 112, 112);

    public MainForm()
    {
        Text = "LouderMe";
        Icon = BrandAssets.LoadIcon("LouderMeDesktop.Assets.LouderMe.ico");
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(480, 440);
        var workArea = Screen.FromPoint(Cursor.Position).WorkingArea;
        Size = new Size(
            Math.Min(980, Math.Max(480, workArea.Width - 48)),
            Math.Min(840, Math.Max(440, workArea.Height - 48)));
        BackColor = Bg;
        ForeColor = TextPrimary;
        Font = new Font("Segoe UI", 10f);
        AutoScaleMode = AutoScaleMode.Dpi;

        // The four-second listening probe can outlive the process after a
        // crash or forced shutdown. Only an EXACT generated LouderMe test
        // is eligible for automatic restoration; never discard external edits.
        if (!StorePackageContext.IsPackaged)
        try
        {
            if (_apo.RecoverInterruptedDiagnostic(_settings))
                _startupProbeRecoveryNotice =
                    "Recovered a previously interrupted -18 dB audio-path test. " +
                    "Original Boost/EQ configuration restored; physical audio remains unverified.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
                                   or InvalidOperationException or InvalidDataException)
        {
            _startupProbeRecoveryBlocked = true;
            _startupProbeRecoveryNotice =
                "A previous audio-path test could not be restored safely: " +
                ex.Message;
        }
        // Recover before building controls: UI setup must never accidentally
        // apply defaults over a still-pending legacy diagnostic suffix.
        _updateController = new DesktopUpdatePanelController(_updates, _updateAction, _updateStatus,
            () => !_closingForProbe && !IsDisposed && !Disposing, CanInstallUpdate);
        BuildUi();
        LoadState();
        _updates.Session.StateChanged += OnInstallationHandoffChanged;
        if (_startupProbeRecoveryNotice is not null)
        {
            _engineStatus.ForeColor = Gold;
            _engineStatus.Text = (_settings.RecoveryNotice is { } recovery
                ? recovery + " " : "") + _startupProbeRecoveryNotice;
        }
        _deviceVolumeSyncTimer.Tick += (_, _) => SyncDeviceVolume();
        _deviceVolumeSyncTimer.Start();

        _eqApplyTimer.Tick += (_, _) => FlushPendingEqualizerApply();
        _boostApplyTimer.Tick += (_, _) => FlushPendingBoostApply();
        FormClosing += async (_, e) =>
        {
            // An elevated helper may still be writing config or permissions.
            // Do not close normally and launch another app/setup over it.
            if (_connection.BlocksUserClose && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                _engineStatus.ForeColor = Gold;
                _engineStatus.Text = "Finish or cancel the Windows connection prompt before closing LouderMe.";
                return;
            }
            if (_waitingForNativeCheckExit)
            {
                e.Cancel = true;
                return;
            }
            _closingForProbe = true;
            if (_activeListeningProbe is { } probe)
            {
                try { probe.CancelAndRestore(); }
                catch (Exception ex)
                {
                    ShowEngineError(ex);
                    if (e.CloseReason == CloseReason.UserClosing &&
                        MessageBox.Show(this,
                            "The temporary audio test could not be restored safely. External changes were preserved. Close anyway? Choose No to keep recovery available.",
                            "LouderMe audio recovery", MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning) != DialogResult.Yes)
                    {
                        e.Cancel = true;
                        _closingForProbe = false;
                        return;
                    }
                }
            }
            _nativeCheckCancellation?.Cancel();
            if (_nativeCheckTask is { IsCompleted: false } pendingCheck)
            {
                // Keep the UI alive until the read-only child's cancellation
                // cleanup has finished. A continuation alone is not a reap.
                e.Cancel = true;
                _waitingForNativeCheckExit = true;
                try { await pendingCheck; }
                catch (OperationCanceledException) { }
                catch (Exception)
                {
                    if (!IsDisposed && !Disposing)
                        MessageBox.Show(this,
                            "Native diagnostic shutdown could not be confirmed. No route was approved.",
                            "LouderMe native diagnostic", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                finally { _waitingForNativeCheckExit = false; }
                if (!IsDisposed && !Disposing && IsHandleCreated)
                    BeginInvoke((Action)Close);
                return;
            }
            _updateController.Close();
            if (AudioEditBlocked) return;
            // Commit ordinary pending edits only with no probe owning APO.
            FlushPendingBoostApply(force: true);
            FlushPendingEqualizerApply(force: true);
        };

        if (!DeveloperMode.Enabled && !StorePackageContext.IsPackaged)
            Shown += async (_, _) => await CheckForUpdatesAsync(silent: true);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _closingForProbe = true;
            _nativeCheckCancellation?.Cancel();
            _updates.Session.StateChanged -= OnInstallationHandoffChanged;
            _updateController?.Close();
            if (_activeListeningProbe is { } probe)
            {
                try { probe.CancelAndRestore(); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or InvalidDataException)
                { Debug.WriteLine("LouderMe probe restoration unconfirmed during disposal."); }
                finally { probe.Dispose(); _activeListeningProbe = null; }
            }
            _deviceVolumeSyncTimer.Stop();
            _deviceVolumeSyncTimer.Dispose();
            _eqApplyTimer.Stop();
            _eqApplyTimer.Dispose();
            _boostApplyTimer.Stop();
            _boostApplyTimer.Dispose();
            _outputHelpTip.Dispose();
            if (_wheelFilter is not null)
                Application.RemoveMessageFilter(_wheelFilter);
            _audio.Dispose();
        }
        base.Dispose(disposing);
    }

    private void BuildUi()
    {
        Name = "main-window";
        _aboutAction.Name = "about";
        _volume.Name = "media-volume";
        _outputPicker.Name = "media-output-picker";
        _followDefaultOutput.Name = "media-follow-windows-default";
        _mute.Name = "media-mute";
        _boostEnabled.Name = "boost-toggle";
        _boost.Name = "boost-level";
        _eqEnabled.Name = "eq-toggle";
        _preset.Name = "eq-preset";
        _connectEngineAction.Name = "connect-engine";
        _audioPathTestAction.Name = "audio-path-test";
        _startWithWindows.Name = "start-with-windows";
        // Persistent header must remain visible independently of scroll position.
        var shell = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(16, 10, 16, 10),
            BackColor = Bg,
        };
        shell.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // Official transparent dark lockup lives in a *fixed left column*.
        // Never put PictureBoxSizeMode.Zoom into a 100%-width column: its
        // contents will appear awkwardly centered across the entire header.
        var header = new TableLayoutPanel
        {
            Height = 112,
            Dock = DockStyle.Top,
            ColumnCount = 3,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 8),
        };
        header.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 308));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        _officialLogo.Name = "official-louderme-lockup";
        _officialLogo.Image = BrandAssets.LoadBitmap(
            "LouderMeDesktop.Assets.LouderMeOfficialDarkLockup.png");
        _officialLogo.SizeMode = PictureBoxSizeMode.Zoom;
        _officialLogo.Dock = DockStyle.Fill;
        _officialLogo.BackColor = BrandColors.Bg;
        _officialLogo.Margin = new Padding(0, 0, 4, 0);
        _officialLogo.AccessibleName = "Official LouderMe logo";
        header.Controls.Add(_officialLogo, 0, 0);

        _aboutAction.Text = "About";
        _aboutAction.AutoSize = true;
        _aboutAction.FlatStyle = FlatStyle.Flat;
        _aboutAction.ForeColor = Gold;
        _aboutAction.BackColor = Surface;
        _aboutAction.Padding = new Padding(8, 5, 8, 5);
        _aboutAction.FlatAppearance.BorderColor = Line;
        _aboutAction.Anchor = AnchorStyles.Right;
        _aboutAction.Click += (_, _) => OpenAbout();
        header.Controls.Add(_aboutAction, 2, 0);
        shell.Controls.Add(header, 0, 0);

        // A regular scrollable Panel is the scroll owner; the old percent-sized
        // TableLayoutPanel could grow off-screen without exposing working scroll.
        var viewport = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            TabStop = true,
            BackColor = Bg,
        };
        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(0, 4, 8, 8),
            Margin = new Padding(0),
            BackColor = Bg,
        };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < 5; i++)
            content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        BuildOutputCard(content);
        BuildBoostCard(content);
        BuildEqualizerCard(content);
        BuildStartupCard(content);
        BuildFooter(content);

        viewport.Controls.Add(content);
        _contentViewport = viewport;
        shell.Controls.Add(viewport, 0, 1);
        Controls.Add(shell);
        _wheelFilter = new ViewportWheelFilter(this, viewport);
        Application.AddMessageFilter(_wheelFilter);
        Shown += (_, _) => viewport.Focus();
    }

    internal void CaptureVisualEvidence(string destination)
    {
        // Called only by the running WinForms test process, after Shown.
        // Real controls are measured and rasterized, not replaced by mock screens.
        Directory.CreateDirectory(destination);
        foreach (var (viewport, width, height) in new[]
        {
            ("compact", 600, 520),
            ("wide", 1024, 700),
        })
        {
            Size = new Size(width, height);
            PerformLayout();
            Application.DoEvents();
            var action = _aboutAction.RectangleToScreen(_aboutAction.ClientRectangle);
            var window = RectangleToScreen(ClientRectangle);
            var logoBounds = _officialLogo.RectangleToScreen(_officialLogo.ClientRectangle);
            if (!_aboutAction.Visible || !_aboutAction.Enabled || action.IsEmpty ||
                !window.Contains(action) || !_officialLogo.Visible || _officialLogo.Image is null ||
                !window.Contains(logoBounds) || logoBounds.IntersectsWith(action))
                throw new InvalidOperationException("About action is clipped in the rendered Home window.");

            SaveRenderedForm(this, Path.Combine(destination, $"home-{viewport}.png"));

            using var about = new AboutForm(_updates, CanInstallUpdate)
            {
                StartPosition = FormStartPosition.CenterParent,
                Size = new Size(width, height),
            };
            about.Show(this);
            about.PerformLayout();
            Application.DoEvents();
            if (!about.Visible || !about.IsHandleCreated)
                throw new InvalidOperationException("Real WinForms About could not be shown.");
            about.AssertVisibleContent();
            if (viewport == "wide") about.AssertInitialShowcaseContacts();
            SaveRenderedForm(about, Path.Combine(destination, $"about-{viewport}.png"));
            about.Close();

            // Capture the actual interactive 7-band EQ, not just a Home view
            // where the chart is out of sight below the scroll viewport.
            if (_contentViewport is null || _eqWave.Height < 178)
                throw new InvalidOperationException("Seven-band EQ graph did not initialize.");
            var eqCard = Controls.Find("equalizer-card", true).OfType<Panel>().FirstOrDefault()
                ?? throw new InvalidOperationException("Equalizer card missing from live Home.");
            _contentViewport.AutoScrollPosition = new Point(0, Math.Max(0, eqCard.Top - 10));
            PerformLayout();
            Application.DoEvents();
            var chartBounds = _eqWave.RectangleToScreen(_eqWave.ClientRectangle);
            var viewBounds = _contentViewport.RectangleToScreen(_contentViewport.ClientRectangle);
            var visibleGraph = Rectangle.Intersect(chartBounds, viewBounds);
            if (visibleGraph.Width < 170 || visibleGraph.Height < 90)
                throw new InvalidOperationException(
                    "Interactive EQ graph was clipped after scrolling to its card.");
            SaveRenderedForm(this, Path.Combine(destination, $"equalizer-{viewport}.png"));
            _contentViewport.AutoScrollPosition = Point.Empty;

            using var native = new NativeDirectForm(null, "No selected physical output (render check)")
            {
                StartPosition = FormStartPosition.CenterParent,
                Size = new Size(width, height),
            };
            native.Show(this);
            native.PerformLayout();
            Application.DoEvents();
            native.AssertVisualContent();
            SaveRenderedForm(native, Path.Combine(destination, $"native-direct-{viewport}.png"));
            native.Close();
        }
    }

    private static void SaveRenderedForm(Form form, string path)
    {
        if (form.Width < 320 || form.Height < 320)
            throw new InvalidOperationException("Rendered UI viewport is implausibly small.");
        using var shot = new Bitmap(form.Width, form.Height);
        // WinForms DrawToBitmap rasterizes the actual running live form/control tree.
        // It is not a physical desktop screen capture; device evidence remains separate.
        form.DrawToBitmap(shot, new Rectangle(Point.Empty, form.Size));
        shot.Save(path, System.Drawing.Imaging.ImageFormat.Png);
    }

    private void OpenAbout()
    {
        var displayed = false;
        try
        {
            using var form = new AboutForm(_updates, CanInstallUpdate);
            form.Shown += (_, _) => displayed = true;
            form.ShowDialog(this);
            // ShowDialog returning is not evidence that About was actually
            // mounted: the form can close before its Shown event.
            if (DeveloperMode.Enabled && !displayed)
                DeveloperRuntimeEvidence.TryRecord("ABOUT_NAVIGATION_NOT_SHOWN");
        }
        catch
        {
            if (DeveloperMode.Enabled)
                DeveloperRuntimeEvidence.TryRecord("ABOUT_NAVIGATION_EXCEPTION");
            throw;
        }
    }

    internal void AssertCompactLayout()
    {
        // Invoked by an installed/runtime smoke invocation after Shown.
        // This tests actual WinForms bounds and scrolling, not only source strings.
        // Test the compact minimum width as well as the standard 600px
        // layout. The official lockup and About must never overlap or clip.
        foreach (var width in new[] { 480, 600 })
        {
            Size = new Size(width, 520);
            PerformLayout();
            Application.DoEvents();
            var lockupBounds = _officialLogo.RectangleToScreen(_officialLogo.ClientRectangle);
            var about = _aboutAction.RectangleToScreen(_aboutAction.ClientRectangle);
            var available = RectangleToScreen(ClientRectangle);
            if (_officialLogo.Image is null || !_officialLogo.Visible ||
                lockupBounds.Width < 180 || lockupBounds.Height < 90 ||
                !available.Contains(lockupBounds) ||
                lockupBounds.IntersectsWith(about) ||
                lockupBounds.Left - available.Left > 40 ||
                !available.Contains(about))
                throw new InvalidOperationException(
                    "Official LouderMe lockup overlaps About or leaves the header.");
            if (Icon is null || Icon.Width < 16)
                throw new InvalidOperationException("Official LouderMe window icon is missing.");
        }

        if (!_outputPicker.IsHandleCreated ||
            _outputPicker.Parent is null ||
            _outputPicker.Height < 60 ||
            _outputPicker.BackColor != BrandColors.Surface2 ||
            !_outputPicker.TabStop ||
            !_followDefaultOutput.IsHandleCreated ||
            _followDefaultOutput.Parent is null)
            throw new InvalidOperationException(
                "Dark Windows output picker / independent follow-default switch is not mounted.");

        var viewport = _contentViewport
            ?? throw new InvalidOperationException("Scrollable workspace not initialized.");
        if (!viewport.AutoScroll || viewport.ClientSize.Height < 100)
            throw new InvalidOperationException("Main workspace scroll viewport is unusable.");

        var aboutBounds = _aboutAction.RectangleToScreen(_aboutAction.ClientRectangle);
        var windowBounds = RectangleToScreen(ClientRectangle);
        if (!_aboutAction.Visible || !_aboutAction.Enabled || aboutBounds.IsEmpty ||
            !windowBounds.Contains(aboutBounds) || aboutBounds.Bottom > viewport.RectangleToScreen(viewport.ClientRectangle).Top)
            throw new InvalidOperationException("About is not visibly anchored in the fixed top header.");

        var maxScroll = Math.Max(0, viewport.DisplayRectangle.Height - viewport.ClientSize.Height);
        if (maxScroll <= 0)
            throw new InvalidOperationException("Compact workspace has no vertical scroll range.");

        viewport.AutoScrollPosition = new Point(0, maxScroll);
        Application.DoEvents();
        if (-viewport.AutoScrollPosition.Y <= 0)
            throw new InvalidOperationException("Compact workspace could not scroll to lower cards.");

        if (!_aboutAction.Visible || !windowBounds.Contains(
                _aboutAction.RectangleToScreen(_aboutAction.ClientRectangle)))
            throw new InvalidOperationException("About disappeared while workspace scrolled.");

        foreach (string name in new[] { "export-audio-preferences", "import-audio-preferences", "repair-audio-preferences", "native-direct-audio" })
        {
            var button = Controls.Find(name, true).OfType<Button>().SingleOrDefault()
                ?? throw new InvalidOperationException("Preference backup action is missing.");
            viewport.ScrollControlIntoView(button);
            Application.DoEvents();
            var visible = Rectangle.Intersect(button.RectangleToScreen(button.ClientRectangle),
                viewport.RectangleToScreen(viewport.ClientRectangle));
            if (!button.Visible || !button.Enabled || visible.Width < button.ClientSize.Width - 4 ||
                visible.Height < button.ClientSize.Height - 4)
                throw new InvalidOperationException("Preference backup action is not reachable: " + name);
        }
        if (!StorePackageContext.IsPackaged)
        {
            viewport.ScrollControlIntoView(_nativeRouteCheckAction);
            Application.DoEvents();
            var checkBounds = _nativeRouteCheckAction.RectangleToScreen(_nativeRouteCheckAction.ClientRectangle);
            if (!_nativeRouteCheckAction.Visible ||
                Rectangle.Intersect(checkBounds, viewport.RectangleToScreen(viewport.ClientRectangle)).Height < checkBounds.Height - 4)
                throw new InvalidOperationException("Native selected-route compatibility action is not reachable.");
            NativeRouteSelectionForm.RunMountedSelfTests(this);
            var off = Controls.Find("neutralize-live-effects", true).OfType<Button>().SingleOrDefault()
                ?? throw new InvalidOperationException("Explicit managed effects off action is missing.");
            viewport.ScrollControlIntoView(off);
            Application.DoEvents();
            var bounds = off.RectangleToScreen(off.ClientRectangle);
            if (!off.Visible || Rectangle.Intersect(bounds, viewport.RectangleToScreen(viewport.ClientRectangle)).Height < bounds.Height - 4)
                throw new InvalidOperationException("Explicit managed effects off action is not reachable.");
        }
        viewport.ScrollControlIntoView(_startWithWindows);
        Application.DoEvents();
        var startupBounds = _startWithWindows.RectangleToScreen(_startWithWindows.ClientRectangle);
        var startupVisible = Rectangle.Intersect(startupBounds, viewport.RectangleToScreen(viewport.ClientRectangle));
        if (!_startWithWindows.Visible || startupVisible.Width < startupBounds.Width - 4 ||
            startupVisible.Height < startupBounds.Height - 4 || !_startWithWindows.ThreeState ||
            _startWithWindows.AutoCheck || string.IsNullOrWhiteSpace(_startupRegistrationInfo.Text))
            throw new InvalidOperationException("Startup registration control is not reachable or verified.");
        var startupState = StartupManager.ReadRegistration().State;
        var expectedStartupState = startupState switch
        {
            StartupRegistrationState.Current => CheckState.Checked,
            StartupRegistrationState.Absent or StartupRegistrationState.Packaged => CheckState.Unchecked,
            _ => CheckState.Indeterminate
        };
        if (_startWithWindows.CheckState != expectedStartupState)
            throw new InvalidOperationException("Startup checkbox disagrees with current registry state.");
        if (Environment.GetEnvironmentVariable("LOUDERME_QA_STARTUP_UNAVAILABLE") == "1")
        {
            if (Environment.GetEnvironmentVariable("GITHUB_ACTIONS") != "true" ||
                Environment.GetEnvironmentVariable("RUNNER_ENVIRONMENT") != "github-hosted" ||
                startupState != StartupRegistrationState.Unavailable ||
                _startWithWindows.CheckState != CheckState.Indeterminate || _startWithWindows.Enabled)
                throw new InvalidOperationException("Unsupported real registry value was not presented as unavailable.");
        }
        if (DesktopSettingsStore.InstalledLegacyFixtureRequested)
        {
            if (startupState != StartupRegistrationState.Other ||
                _startWithWindows.CheckState != CheckState.Indeterminate || !_startWithWindows.Enabled)
                throw new InvalidOperationException("Installed fixture did not expose the other copy's startup registration.");
            DesktopSettingsStore.VerifyInstalledLegacyFixture();
            if (_boost.Value != 275 || _boostEnabled.Checked || _eqEnabled.Checked ||
                _preset.SelectedItem as string != "Custom" ||
                !_eqBands.Select(band => (float)band.Value).SequenceEqual(
                    new float[] { -8, -4, 0, 1, 3, 5, 7 }))
                throw new InvalidOperationException("Installed UI lost the synthetic previous-version selections.");
        }
    }

    // Wheel scrolling must work even while a nested slider/button has focus.
    // Only intercept messages over the scroll viewport of the active main form.
    private sealed class ViewportWheelFilter(Form owner, Panel viewport) : IMessageFilter
    {
        public bool PreFilterMessage(ref Message m)
        {
            const int WmMouseWheel = 0x020A;
            if (m.Msg != WmMouseWheel || Form.ActiveForm != owner ||
                !viewport.Visible || !viewport.RectangleToScreen(viewport.ClientRectangle).Contains(Cursor.Position))
                return false;

            var delta = unchecked((short)((m.WParam.ToInt64() >> 16) & 0xffff));
            if (delta == 0) return false;
            var maxScroll = Math.Max(0, viewport.DisplayRectangle.Height - viewport.ClientSize.Height);
            var next = Math.Clamp(
                -viewport.AutoScrollPosition.Y - Math.Sign(delta) *
                Math.Max(3, SystemInformation.MouseWheelScrollLines) * 24,
                0, maxScroll);
            viewport.AutoScrollPosition = new Point(0, next);
            return true;
        }
    }

    private void BuildOutputCard(TableLayoutPanel root)
    {
        var card = Card("DEVICE VOLUME · WINDOWS OUTPUT 0–100%");
        card.Name = "output-card";
        var layout = (TableLayoutPanel)card.Controls[0];
        layout.RowCount = 7;

        // Mode is independent of choosing a physical output. This is NOT a
        // fake entry in the dropdown and never changes Windows' default.
        _followDefaultOutput.Text = "Follow Windows default output";
        _followDefaultOutput.AutoSize = true;
        _followDefaultOutput.Checked = true;
        _followDefaultOutput.ForeColor = TextPrimary;
        _followDefaultOutput.BackColor = Surface;
        _followDefaultOutput.FlatStyle = FlatStyle.Flat;
        _followDefaultOutput.Font = new Font("Segoe UI", 10f);
        _followDefaultOutput.Margin = new Padding(0, 2, 0, 8);
        _followDefaultOutput.AccessibleDescription =
            "On: follow the current Windows output. Off: pin a specific device.";
        _followDefaultOutput.CheckedChanged += (_, _) =>
            ChangeFollowDefaultOutput(_followDefaultOutput.Checked);
        layout.SetColumnSpan(_followDefaultOutput, 2);
        layout.Controls.Add(_followDefaultOutput, 0, 1);

        // A real owner-painted control avoids the stock white WinForms combo
        // and shows the current output only ONCE, with a small mode/status line.
        _outputPicker.Dock = DockStyle.Fill;
        _outputPicker.Height = 62;
        _outputPicker.Margin = new Padding(0, 0, 0, 12);
        _outputPicker.OutputChosen += SelectVolumeOutput;
        layout.SetColumnSpan(_outputPicker, 2);
        layout.Controls.Add(_outputPicker, 0, 2);

        _deviceValue.AutoSize = true;
        _deviceValue.ForeColor = Muted;
        _deviceValue.Font = new Font("Consolas", 9f, FontStyle.Bold);
        _deviceValue.Text = "MEDIA VOLUME";
        _deviceValue.Margin = new Padding(2, 5, 0, 0);
        layout.Controls.Add(_deviceValue, 0, 3);

        _volumeValue.AutoSize = true;
        _volumeValue.ForeColor = Cyan;
        _volumeValue.Font = new Font("Consolas", 12f, FontStyle.Bold);
        _volumeValue.Text = "—%";
        _volumeValue.Margin = new Padding(0, 3, 0, 0);
        layout.Controls.Add(_volumeValue, 1, 3);

        _volume.Minimum = 0;
        _volume.Maximum = 100;
        _volume.TickFrequency = 10;
        _volume.Dock = DockStyle.Fill;
        _volume.Margin = new Padding(0, 10, 0, 9);
        // An A→B switch (including Windows default hotplug) must not
        // transfer an in-flight drag from the old physical output.
        // Capture intent BEFORE native TrackBar handles the pointer-down
        // message: a click in the channel can synchronously raise ValueChanged.
        _volume.PointerGestureStarted += () =>
            _volumeIntent.Begin(_lastObservedOutputId, _lastObservedRouteRevision);
        _volume.PointerGestureEnded += EndVolumeGesture;
        _volume.PointerGestureAbandoned += () => _volumeIntent.End();
        _volume.ValueChanged += (_, _) =>
        {
            if (_loading || !_volumeIntent.TryResolve(_lastObservedOutputId,
                _lastObservedRouteRevision, out var target, out var revision)) return;
            try
            {
                if (!_audio.TrySetVolumeForOutput(target, revision, _volume.Value, out int actual))
                {
                    _volumeIntent.Reject();
                    SyncDeviceVolume(force: true);
                    return;
                }
                // Some endpoints quantize the requested scalar. Show actual
                // readback; defer thumb correction during an active drag.
                _volumeValue.Text = $"{actual}%";
                if (!_volumeIntent.Active && actual != _volume.Value)
                {
                    _loading = true;
                    try { _volume.Value = actual; }
                    finally { _loading = false; }
                }
            }
            catch (Exception ex)
            {
                _volumeIntent.Reject();
                ShowEngineError(ex);
                SyncDeviceVolume(force: true);
            }
        };
        layout.SetColumnSpan(_volume, 2);
        layout.Controls.Add(_volume, 0, 4);

        _mute.Text = "Mute selected output";
        _mute.AutoSize = true;
        _mute.ForeColor = Muted;
        _mute.CheckedChanged += (_, _) =>
        {
            if (_loading) return;
            try
            {
                if (!_audio.TrySetMuteForOutput(_lastObservedOutputId, _lastObservedRouteRevision,
                    _mute.Checked, out bool actual))
                    SyncDeviceVolume(force: true);
                else if (_mute.Checked != actual)
                {
                    _loading = true;
                    try { _mute.Checked = actual; }
                    finally { _loading = false; }
                }
            }
            catch (Exception ex)
            {
                ShowEngineError(ex);
                SyncDeviceVolume(force: true);
            }
        };
        layout.SetColumnSpan(_mute, 2);
        layout.Controls.Add(_mute, 0, 5);

        var outputNote = new Label
        {
            Text = "Volume/mute affect this output only. Boost/EQ remain " +
                "on the separate Equalizer APO path.",
            AutoSize = true,
            MaximumSize = new Size(540, 0),
            ForeColor = Muted,
            Font = new Font("Segoe UI", 9f),
            Margin = new Padding(1, 8, 0, 0)
        };
        _outputHelpTip.SetToolTip(outputNote,
            "Choosing an output here does not change Windows' default " +
            "or attach Equalizer APO. Disconnected pinned outputs stay " +
            "selected but cannot receive volume or mute commands.");
        layout.SetColumnSpan(outputNote, 2);
        layout.Controls.Add(outputNote, 0, 6);
        root.Controls.Add(card);
    }

    private void BuildBoostCard(TableLayoutPanel root)
    {
        var card = Card("GLOBAL BOOST · SYSTEM-WIDE APO");
        card.Name = "boost-card";
        var layout = (TableLayoutPanel)card.Controls[0];
        layout.RowCount = 9;

        _boostEnabled.Text = "Enable global boost";
        _boostEnabled.AutoSize = true;
        _boostEnabled.ForeColor = TextPrimary;
        _boostEnabled.CheckedChanged += (_, _) =>
        {
            if (_loading || EffectEditBlocked) return;
            _settings.BoostEnabled = _boostEnabled.Checked;
            ApplyProcessing();
        };
        layout.Controls.Add(_boostEnabled, 0, 1);

        var values = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Anchor = AnchorStyles.Right,
        };
        _boostValue.AutoSize = true;
        _boostValue.ForeColor = TextPrimary;
        _boostValue.Font = new Font("Segoe UI Semibold", 22f, FontStyle.Bold);
        _boostDb.AutoSize = true;
        _boostDb.ForeColor = Cyan;
        _boostDb.Font = new Font("Consolas", 10f, FontStyle.Bold);
        _boostDb.Margin = new Padding(12, 10, 0, 0);
        values.Controls.Add(_boostValue);
        values.Controls.Add(_boostDb);
        layout.Controls.Add(values, 1, 1);

        _boost.Minimum = 100;
        _boost.Maximum = 300;
        _boost.TickFrequency = 25;
        _boost.SmallChange = 1;
        _boost.LargeChange = 25;
        _boost.Dock = DockStyle.Fill;
        _boost.Margin = new Padding(0, 12, 0, 4);
        _boost.ValueChanged += (_, _) =>
        {
            _boostValue.Text = $"{_boost.Value}%";
            _boostDb.Text = $"{BoostMath.PercentToDb(_boost.Value):+0.00;-0.00;0.00} dB";
            _boostWave.BoostPercent = _boost.Value;
            if (_loading || EffectEditBlocked) return;
            _settings.BoostPercent = _boost.Value;
            // A nonzero Boost level selected by the user is an activation request,
            // not merely a decorative target while the checkbox stays off.
            if (_boost.Value > 100 && !_boostEnabled.Checked)
            {
                _loading = true;
                try { _boostEnabled.Checked = true; }
                finally { _loading = false; }
                _settings.BoostEnabled = true;
            }
            ScheduleBoostApply();
        };
        _boost.MouseUp += (_, _) => FlushPendingBoostApply();
        _boost.KeyUp += (_, _) => FlushPendingBoostApply();
        _boost.Leave += (_, _) => FlushPendingBoostApply();
        layout.SetColumnSpan(_boost, 2);
        layout.Controls.Add(_boost, 0, 2);

        _boostWave.Dock = DockStyle.Fill;
        _boostWave.Height = 58;
        _boostWave.Margin = new Padding(0, 2, 0, 6);
        layout.SetColumnSpan(_boostWave, 2);
        layout.Controls.Add(_boostWave, 0, 3);

        var quick = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Margin = new Padding(0, 4, 0, 8),
        };
        _boostQuickActions = quick;
        foreach (var level in new[] { 100, 125, 150, 175, 200, 225, 250, 275, 300 })
        {
            var button = Button($"{level}%", Cyan);
            button.Name = $"boost-quick-{level}";
            button.Click += (_, _) =>
            {
                if (EffectEditBlocked) return;
                _boost.Value = level;
                _settings.BoostPercent = level;
                ApplyProcessing();
            };
            quick.Controls.Add(button);
        }
        layout.SetColumnSpan(quick, 2);
        layout.Controls.Add(quick, 0, 4);

        _engineStatus.AutoSize = true;
        _engineStatus.ForeColor = Muted;
        _engineStatus.MaximumSize = new Size(540, 0);
        layout.SetColumnSpan(_engineStatus, 2);
        layout.Controls.Add(_engineStatus, 0, 5);

        var actions = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Margin = new Padding(0, 10, 0, 0),
        };
        var getEngine = Button("Install Equalizer APO", Gold);
        getEngine.Click += (_, _) =>
        {
            if (InstallerHandoff) return;
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://sourceforge.net/projects/equalizerapo/files/1.4.2/",
                UseShellExecute = true,
            });
        };
        var configure = Button("Open Configurator", Cyan);
        configure.Click += (_, _) =>
        {
            if (AudioEditBlocked) return;
            _lastAudioTestEvidence = null;
            var path = Path.Combine(_apo.InstallDirectory, "Configurator.exe");
            if (!File.Exists(path))
            {
                MessageBox.Show(
                    "Equalizer APO is not installed in its standard location yet.",
                    "LouderMe audio engine",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true,
            });
        };
        var refresh = _refreshEngineAction = Button("Refresh engine", Cyan);
        refresh.Name = "refresh-engine";
        refresh.Click += (_, _) =>
        {
            if (_diagnosticRunning || _connectingEngine || _neutralizingEffects || _nativeDirectOpen || InstallerHandoff || _closingForProbe) return;
            if (_startupProbeRecoveryBlocked)
            {
                try
                {
                    _apo.RecoverInterruptedDiagnostic(_settings);
                    _startupProbeRecoveryBlocked = false;
                    _startupProbeRecoveryNotice = null;
                    RefreshEngineStatus();
                    _engineStatus.Text = "Recovery inspection completed; audio remains unverified.";
                }
                catch (Exception ex) { ShowEngineError(ex); }
                return;
            }
            if (_activeListeningProbe is { RestorationPending: true } pending)
            {
                try
                {
                    pending.Restore();
                    pending.Dispose();
                    _activeListeningProbe = null;
                    RefreshEngineStatus();
                    _engineStatus.Text = "Temporary attenuation recovery verified. Repeat the listening test for new evidence.";
                }
                catch (Exception ex) { ShowEngineError(ex); }
                return;
            }
            // Observation is not consent to write gain or publish preferences.
            RefreshEngineStatus();
        };
        var reapply = _reapplySavedAction = Button("Reapply saved Boost/EQ", Cyan);
        reapply.Name = "reapply-saved-effects";
        reapply.Click += (_, _) => ReapplySavedEffects();
        _outputHelpTip.SetToolTip(reapply, "Explicitly apply committed Boost/EQ to the connected APO. This can change system-wide audio gain.");
        var neutralize = _neutralizeLiveAction = Button("Turn off applied Boost/EQ", Gold);
        neutralize.Name = "neutralize-live-effects";
        neutralize.Click += (_, _) => NeutralizeLiveEffects();
        _outputHelpTip.SetToolTip(neutralize, "Turn off only the current managed audio profile, without changing saved preferences. Useful when recovering damaged settings.");
        _connectEngineAction.Text = "Connect Boost/EQ (Windows setup)";
        _connectEngineAction.AutoSize = true;
        _connectEngineAction.FlatStyle = FlatStyle.Flat;
        _connectEngineAction.ForeColor = Gold;
        _connectEngineAction.BackColor = Surface;
        _connectEngineAction.Padding = new Padding(8, 5, 8, 5);
        _connectEngineAction.FlatAppearance.BorderColor = Line;
        _connectEngineAction.Click += async (_, _) => await ConnectEngineAsync();
        actions.Controls.Add(_connectEngineAction);
        actions.Controls.Add(getEngine);
        actions.Controls.Add(configure);
        actions.Controls.Add(refresh);
        actions.Controls.Add(reapply);
        actions.Controls.Add(neutralize);
        _installationSensitiveControls.AddRange([getEngine, configure, refresh, reapply, neutralize]);
        // Store has its own engine. Never offer an APO installer or
        // privileged APO configuration from a packaged build.
        var storePackage = StorePackageContext.IsPackaged;
        _connectEngineAction.Visible = !storePackage;
        getEngine.Visible = !storePackage;
        configure.Visible = !storePackage;
        refresh.Visible = !storePackage;
        reapply.Visible = !storePackage;
        neutralize.Visible = !storePackage;
        _nativeRouteCheckAction.Name = "check-own-native-engine";
        _nativeRouteCheckAction.Text = "Check native global route";
        _nativeRouteCheckAction.AutoSize = true;
        _nativeRouteCheckAction.ForeColor = Cyan;
        _nativeRouteCheckAction.BackColor = Surface;
        _nativeRouteCheckAction.FlatStyle = FlatStyle.Flat;
        _nativeRouteCheckAction.FlatAppearance.BorderColor = Line;
        _nativeRouteCheckAction.Padding = new Padding(8, 5, 8, 5);
        _nativeRouteCheckAction.Visible = true;
        _nativeRouteCheckAction.Click += async (_, _) => await CheckNativeRouteAsync();
        actions.Controls.Add(_nativeRouteCheckAction);
        _nativeRouteLabAction.Name = "open-own-native-audio-session";
        _nativeRouteLabAction.Text = "Native audio route · controlled test";
        _nativeRouteLabAction.AutoSize = true;
        _nativeRouteLabAction.ForeColor = Gold;
        _nativeRouteLabAction.BackColor = Surface;
        _nativeRouteLabAction.FlatStyle = FlatStyle.Flat;
        _nativeRouteLabAction.FlatAppearance.BorderColor = Line;
        _nativeRouteLabAction.Padding = new Padding(8, 5, 8, 5);
        _nativeRouteLabAction.Visible = storePackage;
        _nativeRouteLabAction.Click += (_, _) =>
        {
            if (AudioEditBlocked) return;
            // Separate, explicitly consented lab panel with its own
            // selected devices, native process and always-available Stop.
            using var form = new NativeRouteLabForm();
            form.ShowDialog(this);
        };
        actions.Controls.Add(_nativeRouteLabAction);

        _nativeDirectAction.Name = "native-direct-audio";
        _nativeDirectAction.Text = "Native DSP · listen A/B";
        _nativeDirectAction.AutoSize = true;
        _nativeDirectAction.ForeColor = Cyan;
        _nativeDirectAction.BackColor = Surface;
        _nativeDirectAction.FlatStyle = FlatStyle.Flat;
        _nativeDirectAction.FlatAppearance.BorderColor = Line;
        _nativeDirectAction.Padding = new Padding(8, 5, 8, 5);
        _nativeDirectAction.Visible = !storePackage;
        _nativeDirectAction.Click += (_, _) => OpenNativeDirectAudio();
        actions.Controls.Add(_nativeDirectAction);

        _audioPathTestAction.AutoSize = true;
        _audioPathTestAction.Text = "Test audio path (-18 dB temporarily)";
        _audioPathTestAction.FlatStyle = FlatStyle.Flat;
        _audioPathTestAction.ForeColor = Cyan;
        _audioPathTestAction.BackColor = Surface;
        _audioPathTestAction.Padding = new Padding(8, 5, 8, 5);
        _audioPathTestAction.FlatAppearance.BorderColor = Line;
        _audioPathTestAction.Click += async (_, _) => await TestAudioPathAsync();
        _audioPathTestAction.Visible = !storePackage;
        actions.Controls.Add(_audioPathTestAction);

        var copyDiagnostics = Button("Copy audio diagnostics", Cyan);
        copyDiagnostics.Click += (_, _) =>
        {
            if (StorePackageContext.IsPackaged)
            {
                Clipboard.SetText(
                    $"LouderMe MSIX v{_updates.CurrentVersionText}{Environment.NewLine}" +
                    "Native route active: False (not implemented in shipping UI)" + Environment.NewLine +
                    "Boost/EQ: disabled until independent native output is verified" + Environment.NewLine +
                    "Equalizer APO: not used by the Store package" + Environment.NewLine +
                    "No driver installation, physical audio or acoustic measurement claimed.");
                return;
            }
            SyncDeviceVolume(force: true);
            var status = _apo.GetStatus(_settings);
            var evidence = CurrentListeningEvidence();
            var report =
                $"LouderMe Desktop v{_updates.CurrentVersionText}\\n" +
                $"Output device: {(_lastObservedOutputId is null ? "Unavailable" : _audio.DeviceName)}\\n" +
                $"Equalizer APO installed: {status.Installed}\\n" +
                $"LouderMe APO include active: {status.Configured}\\n" +
                $"Stored DSP config matches UI: {status.MatchesSettings}\\n" +
                $"Boost target: {_settings.BoostPercent}%, enabled: {_settings.BoostEnabled}\\n" +
                $"EQ enabled: {_settings.EqualizerEnabled}\\n" +
                $"Audio path test audible attenuation: {(evidence is null ? "Not tested / evidence invalidated" : evidence.Heard ? "Yes (user-reported)" : "No (user-reported)")}\\n" +
                $"Status: {status.Message}\\n" +
                "Audio audible effect: NOT automatically verified";
            Clipboard.SetText(report.Replace("\\n", Environment.NewLine));
            _engineStatus.ForeColor = Cyan;
            _engineStatus.Text = "Audio diagnostic snapshot copied. This does not prove audible processing.";
        };
        actions.Controls.Add(copyDiagnostics);
        layout.SetColumnSpan(actions, 2);
        layout.Controls.Add(actions, 0, 6);

        var note = new Label
        {
            AutoSize = true,
            ForeColor = Muted,
            MaximumSize = new Size(800, 0),
            Margin = new Padding(0, 8, 0, 0),
            Text = storePackage
                ? "Native engine development build: Boost/EQ remains DISABLED until LouderMe's independent " +
                  "Windows virtual endpoint, native DSP and physical output route are installed and validated. " +
                  "Read-only checks never install a driver or change the Windows audio default."
                : "100–300% is mapped to real post-mix digital gain: 20·log10(percent/100). " +
                  "300% = +9.54 dB. The engine must be attached to the active playback device in Equalizer APO's Configurator. " +
                  "High positive gain can trigger Windows' final output limiting/compression on loud material. " +
                  "ASIO and WASAPI exclusive streams can bypass Windows APO effects.",
        };
        layout.SetColumnSpan(note, 2);
        layout.Controls.Add(note, 0, 7);
        card.ClientSizeChanged += (_, _) =>
        {
            var textWidth = Math.Max(210, card.ClientSize.Width - card.Padding.Horizontal - 22);
            _engineStatus.MaximumSize = new Size(textWidth, 0);
            note.MaximumSize = new Size(textWidth, 0);
        };
        root.Controls.Add(card);
    }

    private void BuildEqualizerCard(TableLayoutPanel root)
    {
        var card = Card("7-BAND EQUALIZER");
        card.Name = "equalizer-card";
        var layout = (TableLayoutPanel)card.Controls[0];
        layout.RowCount = 12;

        _eqEnabled.Text = "Enable equalizer";
        _eqEnabled.AutoSize = true;
        _eqEnabled.ForeColor = TextPrimary;
        _eqEnabled.CheckedChanged += (_, _) =>
        {
            if (_loading || EffectEditBlocked) return;
            _settings.EqualizerEnabled = _eqEnabled.Checked;
            ApplyProcessing();
        };
        layout.Controls.Add(_eqEnabled, 0, 1);

        _preset.DropDownStyle = ComboBoxStyle.DropDownList;
        _preset.BackColor = Surface;
        _preset.ForeColor = TextPrimary;
        _preset.Width = 170;
        _preset.Items.AddRange(EqualizerPresets.Names.Cast<object>().ToArray());
        _preset.SelectedIndexChanged += (_, _) =>
        {
            if (_loading || EffectEditBlocked || _preset.SelectedItem is not string name) return;
            _settings.Preset = name;
            if (!_eqEnabled.Checked)
            {
                _loading = true;
                try { _eqEnabled.Checked = true; }
                finally { _loading = false; }
                _settings.EqualizerEnabled = true;
            }
            if (name.Equals("Custom", StringComparison.OrdinalIgnoreCase))
            {
                ApplyProcessing();
                return;
            }

            var gains = EqualizerPresets.For(name);
            _loading = true;
            try
            {
                for (var i = 0; i < _eqBands.Length; i++)
                    _eqBands[i].Value = (decimal)gains[i];
            }
            finally { _loading = false; }

            _settings.EqualizerGainsDb = gains;
            _eqWave.Gains = gains;
            UpdateEqValueLabels();
            ApplyProcessing();
        };
        layout.Controls.Add(_preset, 1, 1);

        _eqWave.Dock = DockStyle.Fill;
        _eqWave.Height = 208;
        _eqWave.MinimumSize = new Size(190, 178);
        _eqWave.Margin = new Padding(0, 12, 0, 12);
        _eqWave.BandEdited += (index, db) =>
        {
            if (_loading || EffectEditBlocked || index < 0 || index >= _eqBands.Length) return;
            _eqBands[index].Value = (decimal)db;
        };
        _eqWave.BandEditCompleted += () => FlushPendingEqualizerApply();
        layout.SetColumnSpan(_eqWave, 2);
        layout.Controls.Add(_eqWave, 0, 2);

        for (var i = 0; i < EqualizerPresets.FrequenciesHz.Length; i++)
        {
            var index = i;
            var bandRow = new TableLayoutPanel
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                Margin = new Padding(0, 4, 0, 4),
            };
            bandRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 75));
            bandRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            bandRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70));

            var frequency = EqualizerPresets.FrequenciesHz[i];
            var label = new Label
            {
                AutoSize = true,
                ForeColor = TextPrimary,
                Font = new Font("Consolas", 9f, FontStyle.Bold),
                Text = frequency >= 1000
                    ? $"{frequency / 1000d:0.#}k"
                    : frequency.ToString(),
                Anchor = AnchorStyles.Left,
            };

            var value = new NumericUpDown
            {
                Minimum = -10,
                Maximum = 10,
                DecimalPlaces = 1,
                Increment = 0.5M,
                Width = 110,
                BackColor = Surface,
                ForeColor = TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
            };
            value.ValueChanged += (_, _) =>
            {
                _eqBandValues[index].Text = $"{value.Value:+0.0;-0.0;0.0} dB";
                if (_loading || EffectEditBlocked) return;

                _settings.Preset = "Custom";
                _settings.EqualizerEnabled = true;
                _loading = true;
                try
                {
                    _preset.SelectedItem = "Custom";
                    _eqEnabled.Checked = true;
                }
                finally { _loading = false; }
                _settings.EqualizerGainsDb[index] = (float)value.Value;
                _eqWave.Gains = _settings.EqualizerGainsDb;
                ScheduleEqualizerApply();
            };
            value.Leave += (_, _) => FlushPendingEqualizerApply();
            value.Name = $"eq-band-{EqualizerPresets.FrequenciesHz[i]}";
            _eqBands[i] = value;

            var valueLabel = new Label
            {
                AutoSize = true,
                ForeColor = Cyan,
                Font = new Font("Consolas", 9f),
                Text = "0.0 dB",
                Anchor = AnchorStyles.Right,
            };
            _eqBandValues[i] = valueLabel;

            bandRow.Controls.Add(label, 0, 0);
            bandRow.Controls.Add(value, 1, 0);
            bandRow.Controls.Add(valueLabel, 2, 0);
            layout.SetColumnSpan(bandRow, 2);
            layout.Controls.Add(bandRow, 0, 3 + i);
        }

        root.Controls.Add(card);
    }

    private void BuildStartupCard(TableLayoutPanel root)
    {
        var card = Card("STARTUP");
        card.Name = "startup-card";
        var layout = (TableLayoutPanel)card.Controls[0];

        _startWithWindows.Text = "Start LouderMe with Windows";
        _startWithWindows.AutoSize = true;
        _startWithWindows.ThreeState = true;
        _startWithWindows.AutoCheck = false; // Only verified registry state drives this control.
        _startWithWindows.ForeColor = TextPrimary;
        _startWithWindows.Click += (_, _) => ChangeStartupRegistration();
        Activated += (_, _) => RefreshStartupRegistration();
        layout.SetColumnSpan(_startWithWindows, 2);
        layout.Controls.Add(_startWithWindows, 0, 1);

        _startupRegistrationInfo.AutoSize = true;
        _startupRegistrationInfo.ForeColor = Muted;
        _startupRegistrationInfo.Margin = new Padding(0, 8, 0, 0);
        layout.SetColumnSpan(_startupRegistrationInfo, 2);
        layout.Controls.Add(_startupRegistrationInfo, 0, 2);
        card.ClientSizeChanged += (_, _) =>
            _startupRegistrationInfo.MaximumSize = new Size(
                Math.Max(210, card.ClientSize.Width - card.Padding.Horizontal - 22), 0);
        var backupActions = new FlowLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true, Dock = DockStyle.Top,
            Margin = new Padding(0, 12, 0, 0)
        };
        var export = Button("Export audio preferences", Cyan);
        export.Name = "export-audio-preferences";
        export.Click += (_, _) => ExportAudioPreferences();
        var import = Button("Import audio preferences", Cyan);
        import.Name = "import-audio-preferences";
        import.Click += (_, _) => ImportAudioPreferences();
        var repair = Button("Recover local preferences", Cyan);
        repair.Name = "repair-audio-preferences";
        repair.Click += (_, _) => RepairLocalAudioPreferences();
        backupActions.Controls.Add(export);
        backupActions.Controls.Add(import);
        backupActions.Controls.Add(repair);
        _installationSensitiveControls.AddRange([export, import, repair]);
        card.ClientSizeChanged += (_, _) =>
            backupActions.MaximumSize = new Size(
                Math.Max(210, card.ClientSize.Width - card.Padding.Horizontal - 22), 0);
        layout.SetColumnSpan(backupActions, 2);
        layout.Controls.Add(backupActions, 0, 3);
        root.Controls.Add(card);
    }

    private bool CanRepairLocalPreferences() =>
        !_closingForProbe && !IsDisposed && !Disposing && !AudioEditBlocked &&
        !_boostApplyPending && !_eqApplyPending && !_volumeIntent.Active && !_volume.Capture &&
        !_boost.Capture && !_eqWave.IsDragging;

    private void RepairLocalAudioPreferences()
    {
        if (!CanRepairLocalPreferences())
        {
            MessageBox.Show(this, "Finish the current audio edit or test before recovering preferences.",
                "LouderMe preferences", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        try
        {
            // Inspect the actual local generations afresh; never silently
            // commit the stale UI state after another process made edits.
            var observed = DesktopSettingsStore.InspectLocalRepair();
            if (observed is null)
            {
                MessageBox.Show(this, "No damaged preference generation requires repair.",
                    "LouderMe preferences", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var repair = DesktopSettingsStore.PrepareLocalRepair(observed);
            var choice = MessageBox.Show(this,
                observed.RecoveryNotice + "\n\nSelections to keep:\n" +
                PortableAudioPreferences.Describe(repair) +
                "\n\nRepair the local files with Boost and EQ disabled. " +
                "Damaged originals are preserved. No device volume, startup setting or live audio configuration is changed. " +
                "If Global Boost/EQ is still active, turn it off before repairing.",
                "Recover local LouderMe preferences?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (choice != DialogResult.OK || !CanRepairLocalPreferences()) return;
            // SaveImported verifies the original snapshot again inside the
            // writer gate and refuses a nonneutral managed audio route.
            DesktopSettingsStore.SaveImported(repair, _apo.AcquirePreferenceRestoreLease);
            _settings = repair;
            _lastAudioTestEvidence = null;
            LoadState();
            MessageBox.Show(this, "Local preferences repaired and verified. Boost and EQ selections remain disabled; live audio was not changed.",
                "LouderMe preferences", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (SettingsRevisionConflictException)
        {
            ReloadAfterPreferenceConflict();
            MessageBox.Show(this, "Local repair canceled because preferences changed on disk. Review the new state and try again.",
                "LouderMe preferences", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException)
        {
            MessageBox.Show(this, "Local repair not completed. " + ex.Message,
                "LouderMe preferences", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ExportAudioPreferences()
    {
        if (AudioEditBlocked || _boostApplyPending || _eqApplyPending)
        {
            MessageBox.Show(this, "Finish the current audio edit or test before exporting.",
                "LouderMe preferences", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dialog = new SaveFileDialog
        {
            Title = "Export audio preferences to a new file",
            Filter = "LouderMe preferences (*.lmprefs)|*.lmprefs",
            DefaultExt = "lmprefs", AddExtension = true, OverwritePrompt = false,
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            FileName = "LouderMe-audio-settings-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".lmprefs"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            if (AudioEditBlocked || _boostApplyPending || _eqApplyPending)
                throw new IOException("Audio selections changed while choosing an export destination.");
            DesktopSettingsStore.VerifyCurrent(_settings);
            PortableAudioPreferences.ExportNew(dialog.FileName, _settings);
            MessageBox.Show(this, "Audio selections exported and verified. Keep the file outside app data. " +
                "It does not include device identity, active effects or startup consent.",
                "LouderMe preferences", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (SettingsRevisionConflictException)
        {
            ReloadAfterPreferenceConflict();
            MessageBox.Show(this, "Preferences changed on disk. Review the reloaded selections before exporting.",
                "LouderMe preferences", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            MessageBox.Show(this, "Export not verified. Choose a new writable filename. Existing files are preserved.",
                "LouderMe preferences", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ImportAudioPreferences()
    {
        if (!CanRepairLocalPreferences())
        {
            MessageBox.Show(this, "Finish the current audio edit or test before importing.",
                "LouderMe preferences", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dialog = new OpenFileDialog
        {
            Title = "Open LouderMe audio preferences",
            Filter = "LouderMe preferences (*.lmprefs)|*.lmprefs",
            CheckFileExists = true, Multiselect = false
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            if (!CanRepairLocalPreferences())
                throw new IOException("Finish the current audio edit or test before importing.");
            var incoming = PortableAudioPreferences.Decode(
                PortableAudioPreferences.ReadBounded(dialog.FileName));
            var inspected = DesktopSettingsStore.InspectImportBase(_settings);
            var restored = PortableAudioPreferences.ForImport(incoming, inspected);
            byte[] before = PortableAudioPreferences.Encode(inspected);
            string? output = inspected.OutputDeviceId;
            bool boostEnabled = inspected.BoostEnabled, eqEnabled = inspected.EqualizerEnabled;
            string? revision = inspected.PersistedRevision;
            var choice = MessageBox.Show(this,
                "Current:\n" + PortableAudioPreferences.Describe(inspected) + "\n\nFile:\n" +
                PortableAudioPreferences.Describe(incoming) +
                "\n\nRestore with Boost and EQ disabled. Device selection, volume and startup are unchanged. " +
                "No audio configuration is written.",
                "Restore audio preferences?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (choice != DialogResult.OK) return;
            if (!CanRepairLocalPreferences() ||
                !before.AsSpan().SequenceEqual(PortableAudioPreferences.Encode(_settings)) ||
                output != _settings.OutputDeviceId || boostEnabled != _settings.BoostEnabled ||
                eqEnabled != _settings.EqualizerEnabled || revision != _settings.PersistedRevision)
                throw new IOException("Settings changed after the preview.");
            DesktopSettingsStore.VerifyCurrent(_settings);
            // Do not pretend an existing live APO configuration was disabled by
            // a settings import. Require the managed route to be neutral first.
            // Commit the immutable preview, not a new selection inferred
            // after the modal dialog. The writer rechecks all generations.
            DesktopSettingsStore.SaveImported(restored, _apo.AcquirePreferenceRestoreLease);
            _settings = restored;
            _lastAudioTestEvidence = null;
            LoadState();
            MessageBox.Show(this, "Preferences restored with Boost and EQ disabled. Enable effects manually.",
                "LouderMe preferences", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (SettingsRevisionConflictException)
        {
            ReloadAfterPreferenceConflict();
            MessageBox.Show(this, "Restore canceled because preferences changed on disk. Review the reloaded state and preview again.",
                "LouderMe preferences", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            MessageBox.Show(this, "Restore not completed. " + ex.Message,
                "LouderMe preferences", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BuildFooter(TableLayoutPanel root)
    {
        var footer = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            Dock = DockStyle.Top,
            Margin = new Padding(0, 10, 0, 0),
        };

        var refresh = Button("Refresh device", Cyan);
        refresh.Click += (_, _) =>
        {
            if (AudioEditBlocked || PreferencesRecoveryRequired) SyncDeviceVolume(force: true);
            else LoadState();
        };

        _updateAction.AutoSize = true;
        _updateAction.Text = "Check updates";
        if (DeveloperMode.Enabled)
        {
            _updateAction.Enabled = false;
            _updateAction.Text = "Updates: public edition only";
        }
        else if (StorePackageContext.IsPackaged)
        {
            _updateAction.Enabled = false;
            _updateAction.Text = "Updates via Microsoft Store";
        }
        _updateAction.FlatStyle = FlatStyle.Flat;
        _updateAction.ForeColor = Cyan;
        _updateAction.BackColor = Surface;
        _updateAction.Padding = new Padding(10, 6, 10, 6);
        _updateAction.Margin = new Padding(0, 0, 10, 0);
        _updateAction.FlatAppearance.BorderColor = Line;
        _updateAction.FlatAppearance.BorderSize = 1;
        _updateAction.Click += async (_, _) => await HandleUpdateActionAsync();

        _updateStatus.AutoSize = true;
        _updateStatus.ForeColor = Muted;
        _updateStatus.Text = StorePackageContext.IsPackaged
            ? $"v{_updates.CurrentVersionText} · Microsoft Store"
            : $"v{_updates.CurrentVersionText} · stable";
        _updateStatus.Margin = new Padding(6, 9, 14, 0);

        footer.Controls.Add(refresh);
        footer.Controls.Add(_updateAction);
        footer.Controls.Add(_updateStatus);
        root.Controls.Add(footer);
    }

    private void RefreshOutputChoices()
    {
        // A live hotplug timer must not replace menu entries mid-selection.
        // MMDevice.Refresh still validates the exact output independently.
        if (_outputPicker.MenuOpen) return;
        var choices = PlaybackOutputSelectionPolicy.Build(
            _audio.DiscoverOutputs(), _audio.SelectedOutputId);
        int selected = PlaybackOutputSelectionPolicy.SelectedIndex(
            choices, _audio.SelectedOutputId);
        if (selected < 0)
            throw new InvalidOperationException(
                "Windows reported an ambiguous playback endpoint identity.");

        var pinned = choices[selected];
        _refreshingOutputChoices = true;
        try
        {
            _followDefaultOutput.Checked = _audio.SelectedOutputId is null;
            _outputPicker.SetState(
                choices.Where(x => x.Id is not null).ToArray(),
                _audio.SelectedOutputId,
                _audio.SelectedOutputId is null
                    ? "Windows default output" : pinned.Name,
                pinned.Available);
        }
        finally { _refreshingOutputChoices = false; }
    }

    private void ChangeFollowDefaultOutput(bool enabled)
    {
        if (_loading || _refreshingOutputChoices || AudioEditBlocked)
            return;
        if (enabled)
        {
            ChangeVolumeTarget(null);
            return;
        }

        try
        {
            // Turning off "Follow Windows default" pins a *real*, active
            // endpoint. Prefer the last manual output if it still exists;
            // otherwise prefer the device currently audible to the user.
            var outputs = _audio.DiscoverOutputs();
            string? target = PlaybackOutputSelectionPolicy.ResolveManualTarget(
                outputs, _lastManualOutputId, _lastObservedOutputId);
            if (target is null)
            {
                _refreshingOutputChoices = true;
                try { _followDefaultOutput.Checked = true; }
                finally { _refreshingOutputChoices = false; }
                SyncDeviceVolume(force: true);
                return;
            }
            ChangeVolumeTarget(target);
        }
        catch (Exception ex)
        {
            ShowEngineError(ex);
            SyncDeviceVolume(force: true);
        }
    }

    private void SelectVolumeOutput(PlaybackOutputChoice selected)
    {
        if (_loading || _refreshingOutputChoices || AudioEditBlocked ||
            !selected.Available || string.IsNullOrWhiteSpace(selected.Id))
            return;

        try
        {
            // Menu contents may predate a Bluetooth/USB disconnect. NEVER
            // pin an outdated entry or forward its next gesture to speakers.
            if (!_audio.DiscoverOutputs().Any(x =>
                string.Equals(x.Id, selected.Id, StringComparison.Ordinal)))
            {
                SyncDeviceVolume(force: true);
                return;
            }
            ChangeVolumeTarget(selected.Id);
        }
        catch (Exception ex)
        {
            ShowEngineError(ex);
            SyncDeviceVolume(force: true);
        }
    }

    private void ChangeVolumeTarget(string? targetId)
    {
        if (_loading || _refreshingOutputChoices || AudioEditBlocked ||
            string.Equals(_audio.SelectedOutputId, targetId, StringComparison.Ordinal))
            return;
        if (_boostApplyPending || _eqApplyPending)
        {
            // A route-only save must not commit an un-applied staged DSP edit.
            _engineStatus.Text = "Finish the pending Boost/EQ edit before changing output.";
            _engineStatus.ForeColor = Gold;
            RefreshOutputChoices();
            return;
        }
        var previousId = _audio.SelectedOutputId;
        _audio.SelectedOutputId = targetId;
        bool temporary = PreferencesRecoveryRequired;
        if (!temporary)
        {
            var previousSavedId = _settings.OutputDeviceId;
            _settings.OutputDeviceId = targetId;
            try
            {
                DesktopSettingsStore.Save(_settings);
            }
            catch (Exception ex) when (ex is SettingsRevisionConflictException or SettingsRecoveryRequiredException)
            {
                ReloadAfterPreferenceConflict();
                return;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _audio.SelectedOutputId = previousId;
                _settings.OutputDeviceId = previousSavedId;
                RefreshOutputChoices();
                ShowEngineError(ex);
                return;
            }
        }
        // In a recovery session, only the controller's exact endpoint
        // changes. Do not mutate the persisted/recovered preview at all.

        if (targetId is not null) _lastManualOutputId = targetId;
        // CheckBox.CheckedChanged is suspended here; manually chosen output
        // must immediately turn off "Follow Windows default" and vice versa.
        _refreshingOutputChoices = true;
        try { _followDefaultOutput.Checked = targetId is null; }
        finally { _refreshingOutputChoices = false; }
        _outputPicker.SetTargetId(targetId);

        // A drag/listening test from device A is never proof or a command
        // for newly pinned device B, even when an endpoint reconnects.
        _volumeIntent.Reject();
        ObserveOutputIdentity(null);
        SyncDeviceVolume(force: true);
        if (temporary)
        {
            _engineStatus.ForeColor = Gold;
            _engineStatus.Text = "TEMPORARY OUTPUT · Device volume remains usable. Repair preferences to save a selection; the recovered route is unchanged.";
        }
    }

    private void ObserveOutputIdentity(string? id)
    {
        long revision = id is null ? _audio.RouteRevision : _audio.DeviceRevision;
        if (OutputRouteEvidencePolicy.Changed(_lastObservedOutputId, id) ||
            (_lastObservedRouteRevision >= 0 && _lastObservedRouteRevision != revision))
        {
            _volumeIntent.Reject();
            _lastAudioTestEvidence = null;
            _engineStatus.ForeColor = Gold;
            _engineStatus.Text =
                "PLAYBACK OUTPUT CHANGED. The previous listening result does not " +
                "apply to this device. Check Equalizer APO Configurator and repeat " +
                "the four-second audio-path test.";
        }
        _lastObservedOutputId = id;
        _lastObservedRouteRevision = revision;
    }

    private void EndVolumeGesture()
    {
        if (!_volumeIntent.End() || IsDisposed || Disposing || _closingForProbe) return;
        SyncDeviceVolume(force: true);
    }

    private void SyncDeviceVolume(bool force = false)
    {
        if (_loading) return;
        bool routeDirty = _lastObservedRouteRevision != _audio.RouteRevision;
        if (routeDirty) _volumeIntent.Reject();
        if (!force && !routeDirty && (_volumeIntent.Active || _volume.Capture || _mute.Focused)) return;
        try
        {
            RefreshOutputChoices();
            _audio.Refresh();
            var snapshot = _audio.ReadSnapshot();
            ObserveOutputIdentity(snapshot.Id);
            _loading = true;
            _outputPicker.SetDisplay(snapshot.Name, available: true);
            _deviceValue.Text = "MEDIA VOLUME";
            _volume.Value = snapshot.VolumePercent;
            _volumeValue.Text = $"{snapshot.VolumePercent}%";
            _mute.Checked = snapshot.Muted;
            if (!_audio.IsCurrentSnapshot(snapshot))
                throw new InvalidOperationException("Playback route changed while reading its controls.");
            _volume.Enabled = _audio.RouteMonitoringAvailable;
            _mute.Enabled = _audio.RouteMonitoringAvailable;
            if (!_audio.RouteMonitoringAvailable)
            {
                _engineStatus.ForeColor = Gold;
                _engineStatus.Text = "Windows route notifications unavailable. Volume writes and listening evidence are disabled until restart.";
            }
        }
        catch (Exception ex)
        {
            // A disconnected/default-less output cannot receive fresh writes.
            // The timer retries and re-enables controls when a render device
            // returns; never preserve a stale enabled volume slider.
            _loading = true;
            _outputPicker.SetDisplay("", available: false);
            _deviceValue.Text = "MEDIA VOLUME";
            _volumeValue.Text = "—%";
            _volume.Enabled = false;
            _mute.Enabled = false;
            ObserveOutputIdentity(null);
        }
        finally { _loading = false; }
    }

    private void LoadState()
    {
        _loading = true;
        try
        {
            _audio.SelectedOutputId = _settings.OutputDeviceId;
            _lastManualOutputId = _settings.OutputDeviceId;
            // Missing Bluetooth/USB hardware must not abort loading saved
            // 300% Boost or seven-band EQ. Keep just the output sliders off.
            try
            {
                RefreshOutputChoices();
                _audio.Refresh();
                var snapshot = _audio.ReadSnapshot();
                ObserveOutputIdentity(snapshot.Id);
                _outputPicker.SetDisplay(snapshot.Name, available: true);
                _volume.Value = snapshot.VolumePercent;
                _volumeValue.Text = $"{snapshot.VolumePercent}%";
                _mute.Checked = snapshot.Muted;
                if (!_audio.IsCurrentSnapshot(snapshot))
                    throw new InvalidOperationException("Playback route changed while reading its controls.");
                _volume.Enabled = _audio.RouteMonitoringAvailable;
                _mute.Enabled = _audio.RouteMonitoringAvailable;
            }
            catch (Exception)
            {
                ObserveOutputIdentity(null);
                _outputPicker.SetDisplay("", available: false);
                _volumeValue.Text = "—%";
                _volume.Enabled = false;
                _mute.Enabled = false;
            }
            _deviceValue.Text = "MEDIA VOLUME";
            RefreshStartupRegistration();

            _boostEnabled.Checked = _settings.BoostEnabled;
            _boost.Value = Math.Clamp(_settings.BoostPercent, 100, 300);
            _boostValue.Text = $"{_boost.Value}%";
            _boostDb.Text = $"{BoostMath.PercentToDb(_boost.Value):+0.00;-0.00;0.00} dB";
            _boostWave.BoostPercent = _boost.Value;
            _eqEnabled.Checked = _settings.EqualizerEnabled;

            var presetName = EqualizerPresets.Names.Contains(_settings.Preset)
                ? _settings.Preset
                : "Flat";
            _preset.SelectedItem = presetName;

            for (var i = 0; i < _eqBands.Length; i++)
            {
                var gain = _settings.EqualizerGainsDb.ElementAtOrDefault(i);
                _eqBands[i].Value = (decimal)Math.Clamp(gain, -10f, 10f);
            }
            _eqWave.Gains = _settings.EqualizerGainsDb;
            UpdateEqValueLabels();
        }
        catch (Exception ex)
        {
            ShowEngineError(ex);
        }
        finally
        {
            _loading = false;
        }

        RefreshEngineStatus();
    }

    private void RefreshStartupRegistration()
    {
        _startupRegistration = StartupManager.ReadRegistration();
        _startWithWindows.CheckState = _startupRegistration.State switch
        {
            StartupRegistrationState.Current => CheckState.Checked,
            StartupRegistrationState.Absent or StartupRegistrationState.Packaged => CheckState.Unchecked,
            _ => CheckState.Indeterminate
        };
        _startWithWindows.Enabled = !InstallerHandoff && !DeveloperMode.Enabled &&
            (_startupRegistration.State is StartupRegistrationState.Current or StartupRegistrationState.Absent
                or StartupRegistrationState.Other);
        _startupRegistrationInfo.Text = _startupRegistration.State switch
        {
            StartupRegistrationState.Current => "This copy is registered for the current user's sign-in. Windows Startup Apps policy may still block it.",
            StartupRegistrationState.Absent => "Not registered for sign-in. No administrator privileges are required.",
            StartupRegistrationState.Other => "A different startup command exists. Select to explicitly transfer registration to this copy.",
            StartupRegistrationState.Packaged => "Store installs use Windows-managed startup tasks; this control does not change them.",
            _ => "Startup registration could not be read safely. Reopen the window or check Windows Startup Apps."
        };
    }

    private void ChangeStartupRegistration()
    {
        if (_loading || InstallerHandoff || !_startWithWindows.Enabled) return;
        var expected = _startupRegistration;
        if (StartupManager.ReadRegistration() != expected)
        {
            RefreshStartupRegistration();
            MessageBox.Show(this, "Startup registration changed. Review the updated state and try again.",
                "LouderMe startup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        bool replaceOther = expected.State == StartupRegistrationState.Other;
        if (replaceOther && MessageBox.Show(this,
                "Another command is registered under LouderMe for Windows sign-in. Replace that registration with this copy? No files or audio settings will be changed.",
                "Transfer startup registration?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            RefreshStartupRegistration();
            return;
        }
        if (InstallerHandoff)
        {
            RefreshStartupRegistration();
            return;
        }
        try
        {
            StartupManager.SetEnabled(expected, expected.State != StartupRegistrationState.Current, replaceOther);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "LouderMe startup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally { RefreshStartupRegistration(); }
    }

    private void ScheduleBoostApply()
    {
        if (_loading || EffectEditBlocked || StorePackageContext.IsPackaged) return;
        _boostApplyPending = true;
        _boostApplyTimer.Stop();
        _boostApplyTimer.Start();
        _engineStatus.ForeColor = Gold;
        _engineStatus.Text =
            $"Boost {_boost.Value}% selected. Waiting for slider release or edit to settle; " +
            "audio has NOT been confirmed at this new level.";
    }

    private void FlushPendingBoostApply(bool force = false)
    {
        if (!BoostCommitPolicy.ShouldCommit(_boostApplyPending, _boost.Capture, force))
            return;
        _boostApplyTimer.Stop();
        _boostApplyPending = false;
        try
        {
            ApplyProcessing();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowEngineError(ex);
        }
    }

    private void ScheduleEqualizerApply()
    {
        if (_loading || EffectEditBlocked) return;
        // Numeric/keyboard edits settle after 180ms. Graph drags commit
        // as soon as the edit completes, without blocking every mouse move.
        _eqApplyPending = true;
        _eqApplyTimer.Stop();
        _eqApplyTimer.Start();
    }

    private void FlushPendingEqualizerApply(bool force = false)
    {
        if (!EqualizerCommitPolicy.ShouldCommit(_eqApplyPending, _eqWave.IsDragging, force))
            return;
        _eqApplyTimer.Stop();
        _eqApplyPending = false;
        ApplyProcessing();
    }

    private void ReloadAfterPreferenceConflict()
    {
        // Stop delayed edits from committing again after conflict recovery.
        _boostApplyTimer.Stop();
        _eqApplyTimer.Stop();
        _boostApplyPending = false;
        _eqApplyPending = false;
        _lastAudioTestEvidence = null;
        _volumeIntent.Reject();
        _settings = DesktopSettingsStore.Load();
        LoadState();
        _engineStatus.ForeColor = Gold;
        _engineStatus.Text = PreferencesRecoveryRequired
            ? "NOT APPLIED · Repair local preferences before saving effects. Temporary output selection and device volume remain available."
            : "NOT APPLIED · Preferences changed on disk. Review reloaded selections before retrying. Audio is unverified.";
    }

    private bool CanReapplySavedEffects() => !StorePackageContext.IsPackaged && !_loading &&
        CanRepairLocalPreferences() && _settings.RecoveryNotice is null && _settings.RecoveryRevision is null;

    private void ReapplySavedEffects()
    {
        if (!CanReapplySavedEffects()) return;
        var status = _apo.GetStatus(_settings);
        if (!status.Installed || !status.Configured || status.MatchesSettings)
        {
            RefreshEngineStatus();
            return;
        }
        // This is not a settings edit. Never call Save, rotate backups, or
        // implicitly publish a recovered preview to authorize a retry.
        ApplyCommittedProcessing();
    }

    private bool CanNeutralizeLiveEffects() => !StorePackageContext.IsPackaged && !_loading &&
        !_closingForProbe && !IsDisposed && !Disposing && !ProbeBusy && !_connectingEngine &&
        !InstallerHandoff && _nativeCheckCancellation is null &&
        !_boostApplyPending && !_eqApplyPending && !_boost.Capture && !_eqWave.IsDragging;

    private void NeutralizeLiveEffects()
    {
        if (_neutralizingEffects || !CanNeutralizeLiveEffects()) return;
        _neutralizingEffects = true;
        string? outcome = null;
        Color color = Gold;
        try
        {
            // Reserve audio ownership BEFORE the modal prompt. This path
            // deliberately does not read or save preferences and cannot
            // publish a recovered profile or grant connection permission.
            RefreshEngineStatus();
            string fingerprint = _apo.CaptureNeutralizationFingerprint();
            var choice = MessageBox.Show(this,
                "Turn off the currently applied LouderMe Boost and EQ?\n\n" +
                "Only LouderMe's recognized managed audio file will be set to 100% flat. " +
                "Saved selections, device volume, startup and other Equalizer APO filters are unchanged. " +
                "This allows local preference recovery even if the visible selections already show OFF. " +
                "Sound on the actual device remains unverified.",
                "Turn off applied audio effects", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (choice != DialogResult.Yes || !CanNeutralizeLiveEffects()) return;
            _lastAudioTestEvidence = null;
            _apo.NeutralizeManagedEffects(fingerprint);
            outcome = "Managed Boost/EQ set to 100% flat. Saved selections unchanged; " +
                "you can now repair or restore preferences, or explicitly apply saved effects. Sound not verified.";
            color = Cyan;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException)
        {
            outcome = "Live effects not confirmed off. " + ex.Message;
            color = Red;
        }
        finally
        {
            _neutralizingEffects = false;
            if (!_closingForProbe && !IsDisposed && !Disposing)
            {
                RefreshEngineStatus();
                if (outcome is not null)
                {
                    _engineStatus.Text = outcome;
                    _engineStatus.ForeColor = color;
                }
            }
        }
    }

    private void ApplyProcessing()
    {
        if (_loading || EffectEditBlocked) return;
        _lastAudioTestEvidence = null;
        if (StorePackageContext.IsPackaged)
        {
            // Never write an APO configuration or pretend a disabled Store
            // Boost control processed system audio. Native engine integration
            // must explicitly replace this fail-closed gate when completed.
            RefreshEngineStatus();
            return;
        }

        // A preset, quick Boost action or toggle commits immediately and
        // supersedes both delayed slider/band edits (single APO snapshot).
        _boostApplyTimer.Stop();
        _boostApplyPending = false;
        _eqApplyTimer.Stop();
        _eqApplyPending = false;
        try { DesktopSettingsStore.Save(_settings); }
        catch (Exception ex) when (ex is SettingsRevisionConflictException or SettingsRecoveryRequiredException)
        {
            ReloadAfterPreferenceConflict();
            return;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A denied or failed save is not permission to apply the unsaved gain.
            _settings = DesktopSettingsStore.Load();
            LoadState();
            _engineStatus.ForeColor = Gold;
            _engineStatus.Text = "NOT APPLIED · Preferences could not be saved safely. " +
                "Last readable settings restored to the controls; audio is not verified.";
            return;
        }
        var status = _apo.GetStatus(_settings);

        if (!status.Installed || !status.Configured)
        {
            // Preferences may be saved, but an ordinary edit cannot reconnect
            // a missing/removed APO include or grant new permissions.
            RefreshEngineStatus();
            return;
        }

        ApplyCommittedProcessing();
    }

    private void ApplyCommittedProcessing()
    {
        _lastAudioTestEvidence = null;
        try
        {
            DesktopSettingsStore.ApplyIfCurrent(_settings, () => _apo.Apply(_settings));
            RefreshEngineStatus();
        }
        catch (SettingsRevisionConflictException)
        {
            ReloadAfterPreferenceConflict();
        }
        catch (UnauthorizedAccessException)
        {
            _engineStatus.ForeColor = Gold;
            _engineStatus.Text =
                "NOT APPLIED: Windows denied configuration access. Click Connect Boost/EQ " +
                "and approve the one-time Windows prompt. No administrator mode is required for normal use.";
        }
        catch (Exception ex)
        {
            ShowEngineError(ex);
        }
    }

    private bool RouteStillMatches(string id, long revision)
    {
        try
        {
            if (_audio.VerifyRoute(id, revision) && _audio.RouteRevision == revision)
                return true;
        }
        catch (Exception) { }
        SyncDeviceVolume(force: true);
        return false;
    }

    private ApoListeningEvidence? CurrentListeningEvidence()
    {
        if (_lastAudioTestEvidence is not { } evidence || AudioEditBlocked) return null;
        try
        {
            string fingerprint = _apo.CaptureListeningFingerprint(_settings);
            if (RouteStillMatches(evidence.OutputId, evidence.RouteRevision) &&
                evidence.Matches(_audio.DeviceId, _audio.RouteRevision, fingerprint))
                return evidence;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or InvalidDataException) { }
        _lastAudioTestEvidence = null;
        return null;
    }

    private void OpenNativeDirectAudio()
    {
        if (StorePackageContext.IsPackaged || AudioEditBlocked || _closingForProbe ||
            _boostApplyPending || _eqApplyPending || _boost.Capture || _eqWave.IsDragging)
            return;
        SyncDeviceVolume(force: true);
        if (_lastObservedOutputId is not { } id || !_audio.RouteMonitoringAvailable ||
            !RouteStillMatches(id, _lastObservedRouteRevision))
        {
            _engineStatus.Text = "Choose an active physical output before opening the native DSP.";
            return;
        }
        try
        {
            _nativeDirectOpen = true;
            using var form = new NativeDirectForm(id, _audio.DeviceName);
            form.ShowDialog(this);
        }
        catch (Exception)
        {
            _engineStatus.Text = "The direct native audio panel could not open.";
        }
        finally
        {
            _nativeDirectOpen = false;
            if (!IsDisposed && !Disposing) RefreshEngineStatus();
        }
    }

    private async Task TestAudioPathAsync()
    {
        if (StorePackageContext.IsPackaged || AudioEditBlocked || _closingForProbe) return;
        if (_boostApplyPending || _eqApplyPending || _boost.Capture || _eqWave.IsDragging ||
            _volumeIntent.Active || _volume.Capture)
        {
            _engineStatus.Text = "Finish the current audio edit before starting the listening test.";
            return;
        }
        _lastAudioTestEvidence = null;
        SyncDeviceVolume(force: true);
        if (_lastObservedOutputId is not { } id || !_audio.RouteMonitoringAvailable)
        {
            _engineStatus.Text = "No verifiable playback output for a listening test.";
            return;
        }

        long revision = _lastObservedRouteRevision;
        ApoListeningOutputFence? outputFence = null;
        ApoListeningProbe? lease = null;
        bool completed = false;
        bool? heard = null;
        string? failure = null;
        // Reserve the entire operation BEFORE asking consent, including the
        // modal message pump. Installer handoff and other audio edits cannot
        // begin during it; ordinary volume/mute remain available for safety.
        _diagnosticRunning = true;
        _boostApplyTimer.Stop();
        _eqApplyTimer.Stop();
        try
        {
            void VerifyListeningOutput()
            {
                if (_closingForProbe || IsDisposed || Disposing || !RouteStillMatches(id, revision))
                    throw new InvalidOperationException("Playback route changed during listening test.");
                outputFence!.Verify();
            }

            outputFence = _audio.AcquireListeningOutput(id, revision);
            string fingerprint;
            using (_apo.AcquireListeningBaselineProtection(_settings, out fingerprint))
            {
                RefreshEngineStatus();
                VerifyListeningOutput();
                if (MessageBox.Show(this,
                    "Play music or speech at a comfortable level on " + outputFence.Name +
                    ". LouderMe will temporarily attenuate the existing configuration by 18 dB " +
                    "for four seconds, then restore it. Keep the output, volume and mute unchanged; " +
                    "adjusting them will cancel the comparison. No microphone or recording is used.\n\nStart test?",
                    "Test Windows audio processing", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                    return;
                VerifyListeningOutput();
            }

            // The writer revalidates the same fingerprint after the read
            // lease is released. Never write through a modal read lease.
            VerifyListeningOutput();
            if (_boostApplyPending || _eqApplyPending || InstallerHandoff)
                throw new InvalidOperationException("Another audio edit or installer handoff began during consent.");
            lease = new ApoListeningProbe(_apo, _settings, fingerprint);
            _activeListeningProbe = lease;
            var token = lease.Token;
            try
            {
                VerifyListeningOutput();
                lease.Start();
                VerifyListeningOutput();
                _engineStatus.ForeColor = Gold;
                _engineStatus.Text = "TESTING -18 dB ATTENUATION · Existing audio should become quieter. Keep the volume unchanged.";
                long started = Stopwatch.GetTimestamp();
                while (Stopwatch.GetElapsedTime(started) < TimeSpan.FromSeconds(4))
                {
                    var remaining = TimeSpan.FromSeconds(4) - Stopwatch.GetElapsedTime(started);
                    int delay = Math.Clamp((int)Math.Ceiling(remaining.TotalMilliseconds), 1, 250);
                    await Task.Delay(delay, token);
                    VerifyListeningOutput();
                }
                completed = true;
            }
            catch (OperationCanceledException) { failure = "Listening test cancelled."; }
            catch (Exception ex) { failure = ex.Message; }
            finally
            {
                try
                {
                    if (!lease.Restore() && completed)
                    {
                        completed = false;
                        failure = "Temporary attenuation was already removed; listening evidence rejected.";
                    }
                }
                catch (Exception ex) { completed = false; failure = ex.Message; }
            }

            if (!completed || _closingForProbe || IsDisposed || lease.RestorationPending)
                return;
            // Pin the restored baseline through the answer. An external
            // writer cannot change and restore either file invisibly while
            // the user is deciding whether attenuation was actually heard.
            using (_apo.AcquireListeningBaselineProtection(_settings, out _, fingerprint))
            {
                VerifyListeningOutput();
                var answer = MessageBox.Show(this,
                    "Did the sound become clearly QUIETER during the four-second test? " +
                    "A negative result may mean Equalizer APO is not attached or the app bypasses it.",
                    "Did LouderMe change your sound?", MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button3);
                if (answer != DialogResult.Yes && answer != DialogResult.No) return;
                token.ThrowIfCancellationRequested();
                VerifyListeningOutput();
                heard = answer == DialogResult.Yes;
                _lastAudioTestEvidence = new ApoListeningEvidence(id, revision, fingerprint, heard.Value);
            }
        }
        catch (OperationCanceledException) { failure = "Listening test cancelled."; }
        catch (Exception ex) { failure = ex.Message; }
        finally
        {
            // Even preflight/consent failures release the separately owned
            // endpoint. The file probe remains available for explicit recovery
            // only if its original bytes could not be restored.
            try { outputFence?.Dispose(); }
            catch (Exception ex) { failure = ex.Message; heard = null; _lastAudioTestEvidence = null; }
            _diagnosticRunning = false;
            if (lease is not null && ReferenceEquals(_activeListeningProbe, lease) && !lease.RestorationPending)
            {
                _activeListeningProbe = null;
                lease.Dispose();
            }
            if (!_closingForProbe && !IsDisposed && !Disposing)
            {
                RefreshEngineStatus();
                if (lease?.RestorationPending == true)
                {
                    _engineStatus.ForeColor = Red;
                    _engineStatus.Text = "ATTENUATION RESTORATION NOT CONFIRMED · " +
                        (failure ?? "") + " Use Retry audio recovery to retry exact recovery. No new gain will be written.";
                }
                else if (failure is not null)
                {
                    _engineStatus.ForeColor = Gold;
                    _engineStatus.Text = failure + " No listening evidence accepted.";
                }
                else if (heard is bool accepted)
                {
                    _engineStatus.ForeColor = accepted ? Cyan : Red;
                    _engineStatus.Text = accepted
                        ? "You reported audible attenuation with unchanged output/volume/configuration. Requested Boost is not calibrated acoustic gain."
                        : "No audible effect reported. Check Equalizer APO Configurator and playback mode.";
                }
            }
        }
    }

    // The modal consent and elevated helper are one owned operation. No
    // deferred gain edit may be consumed or implicitly flushed by setup.
    private bool CanConnectEngine() => !StorePackageContext.IsPackaged && !_loading &&
        !_closingForProbe && !IsDisposed && !Disposing && !ProbeBusy && !_neutralizingEffects && !InstallerHandoff &&
        _nativeCheckCancellation is null && !_boostApplyPending && !_eqApplyPending &&
        !_volumeIntent.Active && !_volume.Capture && !_boost.Capture && !_eqWave.IsDragging;

    private async Task ConnectEngineAsync()
    {
        if (_connectingEngine || !CanConnectEngine()) return;
        if (!_apo.GetStatus().Installed)
        {
            MessageBox.Show(this,
                "Install Equalizer APO first, attach it to the active playback " +
                "device in Configurator, and restart Windows if requested.",
                "LouderMe audio engine", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string? outcomeMessage = null;
        Color outcomeColor = Gold;
        try
        {
            var outcome = await _connection.RunAsync(CanConnectEngine,
                () =>
                {
                    // Block edits and installer handoff BEFORE entering the
                    // modal message pump, not after the user answers it.
                    RefreshEngineStatus();
                    return MessageBox.Show(this,
                        "LouderMe needs one-time administrator permission to add its own " +
                        "include to Equalizer APO and grant your Windows account write access " +
                        "to LouderMe.txt ONLY. Other audio settings are preserved. A disconnected " +
                        "generated gain file is archived and neutralized before linking. " +
                        "This operation does NOT apply your selected Boost/EQ. " +
                        "After setup, review the state and explicitly choose Reapply saved Boost/EQ " +
                        "or edit an effect if desired. An already connected configuration is preserved.\n\n" +
                        "Windows will ask for approval. Continue?",
                        "Connect LouderMe audio processing", MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
                },
                async () =>
                {
                    var sid = WindowsIdentity.GetCurrent().User?.Value
                        ?? throw new InvalidOperationException("Current Windows SID unavailable.");
                    var start = new ProcessStartInfo
                    {
                        FileName = Environment.ProcessPath ?? Application.ExecutablePath,
                        Verb = "runas",
                        UseShellExecute = true,
                    };
                    start.ArgumentList.Add("--setup-apo");
                    start.ArgumentList.Add(sid);
                    using var process = Process.Start(start)
                        ?? throw new InvalidOperationException("Windows setup could not be started.");
                    await process.WaitForExitAsync();
                    return process.ExitCode;
                });
            if (_closingForProbe || IsDisposed || Disposing) return;
            if (outcome == ApoConnectionOperation.Outcome.Completed)
            {
                // Exit zero is not sufficient: independently re-read the
                // actual include and managed configuration. Never Save/Apply.
                var observed = _apo.GetStatus(_settings);
                outcomeMessage = observed.Installed && observed.Configured
                    ? "Connection verified. No new Boost/EQ was applied by setup. Review the saved effects before explicitly applying them."
                    : "Setup exited, but the connected configuration could not be verified. No new effects were applied.";
            }
            else if (outcome == ApoConnectionOperation.Outcome.Failed)
            {
                outcomeColor = Red;
                outcomeMessage = "Audio connection setup failed or was cancelled. No new effects were applied by LouderMe.";
            }
            else if (outcome == ApoConnectionOperation.Outcome.Ineligible)
                outcomeMessage = "Connection cancelled because the audio or installer state changed.";
            else
                outcomeMessage = "Audio connection cancelled. No new effects were applied.";
        }
        catch (System.ComponentModel.Win32Exception ex) when (ex.NativeErrorCode == 1223)
        {
            outcomeMessage = "One-time audio connection was cancelled. No new effects were applied.";
        }
        catch (Exception ex)
        {
            outcomeColor = Red;
            outcomeMessage = "Audio connection error: " + ex.Message;
        }
        finally
        {
            if (!_closingForProbe && !IsDisposed && !Disposing)
            {
                RefreshEngineStatus();
                if (outcomeMessage is not null)
                {
                    _engineStatus.Text = outcomeMessage;
                    _engineStatus.ForeColor = outcomeColor;
                }
            }
        }
    }

    private async Task CheckNativeRouteAsync()
    {
        if (_closingForProbe || _nativeCheckCancellation is not null || AudioEditBlocked) return;
        bool packaged = StorePackageContext.IsPackaged;
        using var cancellation = new CancellationTokenSource();
        _nativeCheckCancellation = cancellation;
        _nativeRouteCheckAction.Enabled = false;
        if (packaged)
        {
            _engineStatus.ForeColor = Muted;
            _engineStatus.Text = "Inspecting native endpoint (read-only)…";
        }
        try
        {
            var pending = NativeRouteReadiness.CheckAsync(cancellation.Token);
            _nativeCheckTask = pending;
            var status = await pending;
            if (_closingForProbe || IsDisposed || Disposing || cancellation.IsCancellationRequested) return;
            if (packaged)
            {
                _engineStatus.ForeColor = Gold;
                _engineStatus.Text = status.Message;
            }
            else
            {
                // The ordinary app has a read-only selected-pair inspection,
                // NOT the standalone VM live route controls. The modal only
                // chooses immutable metadata; it never launches a child.
                if (status.Code == "SELECTION_REQUIRED")
                {
                    using var selector = new NativeRouteSelectionForm();
                    if (selector.ShowDialog(this) != DialogResult.OK ||
                        selector.Selection is not { } selection ||
                        _closingForProbe || IsDisposed || Disposing ||
                        cancellation.IsCancellationRequested || AudioEditBlocked)
                        return;
                    await using var inspection = new NativeRouteSession();
                    // Existing exact-pair preflight checks identity both
                    // before and after the read-only diagnostic process.
                    pending = inspection.InspectPairAsync(selection.Snapshot,
                        selection.Source.Id, selection.Output.Id, cancellation.Token);
                    _nativeCheckTask = pending;
                    status = await pending;
                    if (_closingForProbe || IsDisposed || Disposing || cancellation.IsCancellationRequested) return;
                    MessageBox.Show(this, "Virtual source: " + selection.Source.Name +
                        "\nPhysical output: " + selection.Output.Name + "\n\n" + status.Message +
                        "\n\nGlobal Boost and the selected playback device were not changed.",
                        "LouderMe · Selected route compatibility", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                    MessageBox.Show(this, status.Message + "\n\nGlobal Boost and the selected playback device were not changed.",
                        "LouderMe · Native global route", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception)
        {
            // Never reveal raw endpoint IDs or turn diagnostic exceptions
            // into a success claim. The UI cannot start audio.
            if (!_closingForProbe && !IsDisposed && !Disposing)
            {
                if (packaged)
                {
                    _engineStatus.ForeColor = Red;
                    _engineStatus.Text = "Native read-only check failed. Boost/EQ stays disabled.";
                }
                else
                    MessageBox.Show(this, "Native read-only check failed. Existing Global Boost was not changed.",
                        "LouderMe · Native global route", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        finally
        {
            _nativeCheckTask = null;
            _nativeCheckCancellation = null;
            if (!_closingForProbe && !IsDisposed && !Disposing)
                _nativeRouteCheckAction.Enabled = true;
        }
    }

    private void RefreshEngineStatus()
    {
        try { RefreshEngineStatusCore(); }
        finally
        {
            if (_settings.RecoveryNotice is { } notice)
            {
                _engineStatus.ForeColor = Gold;
                _engineStatus.Text = notice + " " + _engineStatus.Text;
            }
        }
    }

    private void OnInstallationHandoffChanged()
    {
        if (IsDisposed || Disposing || _closingForProbe) return;
        bool active = InstallerHandoff;
        if (_handoffDisplayed == active) return;
        _handoffDisplayed = active;
        foreach (var control in _installationSensitiveControls)
            control.Enabled = !active;
        _nativeDirectAction.Enabled = !active;
        _nativeRouteLabAction.Enabled = !active;
        _nativeRouteCheckAction.Enabled = !active && _nativeCheckCancellation is null;
        if (active)
        {
            _startWithWindows.Enabled = false;
            _lastAudioTestEvidence = null;
            _startupRegistrationInfo.Text = "Installer handoff · restart LouderMe before editing startup.";
        }
        else RefreshStartupRegistration();
        RefreshEngineStatus();
    }

    private void RefreshEngineStatusCore()
    {
        if (_refreshEngineAction is { } refresh)
        {
            refresh.Text = _startupProbeRecoveryBlocked || _activeListeningProbe?.RestorationPending == true
                ? "Retry audio recovery" : "Refresh engine";
            refresh.Enabled = !_diagnosticRunning && !_connectingEngine && !_neutralizingEffects && !_nativeDirectOpen && !InstallerHandoff && !_closingForProbe;
        }
        if (_reapplySavedAction is { } reapply) reapply.Enabled = false;
        if (_neutralizeLiveAction is { } neutralize) neutralize.Enabled = false;
        _outputPicker.Enabled = !AudioEditBlocked;
        _followDefaultOutput.Enabled = !AudioEditBlocked;
        if (InstallerHandoff)
        {
            _connectEngineAction.Enabled = false;
            _audioPathTestAction.Enabled = false;
            SetEffectControlsEnabled(false);
            _engineStatus.ForeColor = Gold;
            _engineStatus.Text = "INSTALLER HANDOFF · Audio settings, tests and startup edits are paused until restart. " +
                "Device volume and mute remain available.";
            return;
        }
        if (StorePackageContext.IsPackaged)
        {
            _connectEngineAction.Enabled = false;
            _audioPathTestAction.Enabled = false;
            SetEffectControlsEnabled(false);
            _engineStatus.ForeColor = Gold;
            _engineStatus.Text =
                "NATIVE ROUTE NOT CONNECTED · Boost/EQ is disabled in this Store MSIX " +
                "until the independent LouderMe virtual audio endpoint and C++ DSP " +
                "are installed and confirmed working. Equalizer APO is not the Store backend.";
            return;
        }
        var status = _apo.GetStatus(_settings);
        if (_reapplySavedAction is { } retry)
            retry.Enabled = status.Installed && status.Configured && !status.MatchesSettings && CanReapplySavedEffects();
        if (_neutralizeLiveAction is { } disableLive)
            disableLive.Enabled = status.ManagedEffectsActive && !_neutralizingEffects && CanNeutralizeLiveEffects();
        _connectEngineAction.Enabled = status.Installed && !_connectingEngine && CanConnectEngine();
        _audioPathTestAction.Enabled = status.Configured && status.MatchesSettings
            && !EffectEditBlocked && _audio.RouteMonitoringAvailable;
        // Do not offer apparently functional effect controls when no processing
        // backend exists. Endpoint volume remains usable.
        // A listening test must not allow slider edits to change the saved
        // settings or regenerate the APO file before it has been restored.
        var controlsEnabled = status.Installed && !EffectEditBlocked;
        SetEffectControlsEnabled(controlsEnabled);

        if (_neutralizingEffects)
        {
            _engineStatus.ForeColor = Gold;
            _engineStatus.Text = "Awaiting explicit consent to turn off the managed audio effects.";
            return;
        }
        if (_connectingEngine)
        {
            _engineStatus.ForeColor = Gold;
            _engineStatus.Text = "WINDOWS CONNECTION · Awaiting consent or helper completion. New effect edits and installation are paused.";
            return;
        }
        if ((_startupProbeRecoveryBlocked || _activeListeningProbe?.RestorationPending == true) && !_diagnosticRunning)
        {
            _engineStatus.ForeColor = Red;
            _engineStatus.Text = "ATTENUATION RESTORATION NOT CONFIRMED · Use Retry audio recovery to retry exact recovery. Boost/EQ edits are blocked.";
            return;
        }
        if (PreferencesRecoveryRequired)
        {
            _lastAudioTestEvidence = null;
            _engineStatus.ForeColor = Gold;
            _engineStatus.Text = "PREFERENCES RECOVERY REQUIRED · Effects cannot be saved or applied until explicit repair. " +
                (status.ManagedEffectsActive
                    ? "The managed file is still nonneutral; use Turn off applied Boost/EQ before repairing. "
                    : "Verify the managed route is neutral before repairing. ") +
                "Temporary output selection and device volume remain independent.";
            return;
        }
        if (!status.Installed)
        {
            _lastAudioTestEvidence = null;
            _engineStatus.ForeColor = Gold;
            _engineStatus.Text =
                "NOT ACTIVE · Boost/EQ unavailable until Equalizer APO is installed, " +
                "the output is selected in Configurator and Windows is restarted if required. " +
                "The Windows 0–100% volume control remains independent.";
            return;
        }

        if (!status.Configured || !status.MatchesSettings)
        {
            if (!_diagnosticRunning) _lastAudioTestEvidence = null;
            _engineStatus.ForeColor = Gold;
            _engineStatus.Text = status.Message + (status.Configured && CanReapplySavedEffects()
                ? " Choose Reapply saved Boost/EQ to explicitly apply committed selections."
                : " Click Connect Boost/EQ for one-time access setup if Windows denies writes.");
            return;
        }

        _engineStatus.ForeColor = Gold;
        _engineStatus.Text =
            $"APO CONFIG WRITTEN, SOUND NOT VERIFIED · Target: " +
            $"{(_settings.BoostEnabled ? _settings.BoostPercent : 100)}% " +
            $"({(_settings.BoostEnabled ? BoostMath.PercentToDb(_settings.BoostPercent) : 0):+0.00;-0.00;0.00} dB). " +
            "If sound is unchanged, attach Equalizer APO to the selected playback device " +
            "in Configurator, check Windows audio enhancements and restart if requested.";
    }

    private void SetEffectControlsEnabled(bool enabled)
    {
        _boostEnabled.Enabled = enabled;
        _boost.Enabled = enabled;
        if (_boostQuickActions is not null) _boostQuickActions.Enabled = enabled;
        _eqEnabled.Enabled = enabled;
        _preset.Enabled = enabled;
        _eqWave.Enabled = enabled;
        foreach (var band in _eqBands)
            if (band is not null) band.Enabled = enabled;
    }

    private void UpdateEqValueLabels()
    {
        for (var i = 0; i < _eqBands.Length; i++)
            _eqBandValues[i].Text = $"{_eqBands[i].Value:+0.0;-0.0;0.0} dB";
    }

    // The update session itself owns the installer handoff fence. This
    // predicate must remain meaningful AFTER it acquires that fence, so
    // the final shell gate can recheck conflicting work and window lifetime.
    private bool CanInstallUpdate() =>
        !_closingForProbe && !IsDisposed && !Disposing && !AudioOperationActive &&
        _nativeCheckCancellation is null &&
        !_boostApplyPending && !_eqApplyPending && !_volumeIntent.Active && !_volume.Capture &&
        !_boost.Capture && !_eqWave.IsDragging;

    private Task CheckForUpdatesAsync(bool silent) =>
        silent ? _updateController.CheckOnStartupAsync() : _updateController.HandleActionAsync();

    private Task HandleUpdateActionAsync() => _updateController.HandleActionAsync();

    private void ShowEngineError(Exception ex)
    {
        _engineStatus.Text = "Audio engine error: " + ex.Message;
        _engineStatus.ForeColor = Red;
    }

    private static Panel Card(string eyebrow)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(18),
            Margin = new Padding(0, 0, 0, 14),
            BackColor = Surface,
        };
        panel.Paint += (_, e) =>
        {
            using var pen = new Pen(Line);
            var rect = panel.ClientRectangle;
            rect.Width -= 1;
            rect.Height -= 1;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.DrawRectangle(pen, rect);
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 4,
            BackColor = Surface,
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var label = new Label
        {
            AutoSize = true,
            Text = eyebrow,
            ForeColor = Gold,
            Font = new Font("Consolas", 9f, FontStyle.Bold),
            Margin = new Padding(0, 0, 0, 8),
        };
        layout.SetColumnSpan(label, 2);
        layout.Controls.Add(label, 0, 0);
        panel.Controls.Add(layout);
        return panel;
    }

    private static Button Button(string text, Color accent)
    {
        return new Button
        {
            AutoSize = true,
            Text = text,
            FlatStyle = FlatStyle.Flat,
            ForeColor = accent,
            BackColor = Surface,
            Padding = new Padding(10, 6, 10, 6),
            Margin = new Padding(0, 0, 10, 0),
            FlatAppearance = { BorderColor = Line, BorderSize = 1 },
        };
    }
}
