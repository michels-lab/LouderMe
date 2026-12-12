namespace LouderMeDesktop;

/// <summary>
/// Explicitly consented native Windows audio experiment. This is NOT the
/// Microsoft Store production Boost/EQ panel or a driver installer.
/// </summary>
internal sealed class NativeRouteLabForm : Form
{
    private readonly NativeRouteSession _session = new();
    private IReadOnlyList<NativeRouteEndpoint> _snapshot = [];
    private readonly ComboBox _virtual = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 450 };
    private readonly ComboBox _physical = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 450 };
    private readonly ComboBox _boost = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 125 };
    private readonly CheckBox _eqOn = new() { Text = "Enable own 7-band EQ", AutoSize = true };
    private readonly NumericUpDown[] _bands = new NumericUpDown[7];
    private readonly Label[] _bandLabels = new Label[7];
    private readonly Label _eqCapability = new() { AutoSize = true, MaximumSize = new Size(550, 0), ForeColor = BrandColors.Muted };
    private readonly Button _refresh = new() { Text = "Refresh devices", AutoSize = true };
    private readonly Button _diagnose = new() { Text = "Check selected route", AutoSize = true };
    private readonly Button _start = new() { Text = "Start native route (lab)", AutoSize = true };
    private readonly Button _stop = new() { Text = "Stop and release audio", AutoSize = true };
    private readonly Button _applyEq = new() { Text = "Apply 7-band EQ", AutoSize = true };
    private readonly Button _resetDsp = new() { Text = "Reset Boost + EQ (100%)", AutoSize = true };
    private readonly Label _status = new() { AutoSize = true, MaximumSize = new Size(540, 0) };
    private readonly Label _transport = new() { AutoSize = true, MaximumSize = new Size(570, 0) };
    private readonly CancellationTokenSource _lifetime = new();
    private Task<NativeRouteStatus>? _diagnosticTask;
    private CancellationTokenSource? _startCancellation;
    private bool _closing;
    private bool CanPublishUi => !_closing && !_lifetime.IsCancellationRequested && !IsDisposed && !Disposing;
    private bool _changingBoost;
    private bool _busy;
    private bool _allowClose;
    private readonly NativeRouteIntentGate _intents = new();
    private int _lastAcceptedBoost = 100;
    private string _lastAcceptedEq = "EQ bypassed";
    private long _acceptedControlEpoch = -1;
    private bool _hasSubmittedControl;
    private readonly Label _appliedControls = new()
    {
        AutoSize = true, MaximumSize = new Size(550, 0), ForeColor = BrandColors.Muted
    };

    internal NativeRouteLabForm()
    {
        Text = "LouderMe · Own Windows DSP route (experimental)";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(530, 530);
        Size = new Size(670, 740);
        AutoScroll = true;
        BackColor = BrandColors.Bg;
        ForeColor = BrandColors.Text;
        Font = new Font("Segoe UI", 10);
        Icon = BrandAssets.LoadIcon("LouderMeDesktop.Assets.LouderMe.ico");

        var root = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = false,
            FlowDirection = FlowDirection.TopDown,
            Padding = new Padding(18),
            BackColor = BrandColors.Bg
        };
        root.Controls.Add(new Label
        {
            Text = "Independent Windows audio route — controlled test",
            Font = new Font("Segoe UI Semibold", 15, FontStyle.Bold),
            AutoSize = true, ForeColor = BrandColors.Cyan
        });
        root.Controls.Add(Note(
            "The own virtual Windows driver must be installed separately. " +
            "LouderMe never installs a driver or changes the Windows default output here. " +
            "Route an external application to the LouderMe Virtual device yourself, " +
            "choose a different physical output and start at 100%. " +
            "WASAPI stream startup does NOT prove audible gain or Store approval."));
        root.Controls.Add(Title("1 · Virtual capture source"));
        root.Controls.Add(_virtual);
        root.Controls.Add(Title("2 · Physical output"));
        root.Controls.Add(_physical);
        root.Controls.Add(_refresh);
        root.Controls.Add(_diagnose);
        root.Controls.Add(Title("3 · Own C++ DSP live controls"));
        foreach (var percent in new[] { 100, 125, 150, 175, 200, 225, 250, 275, 300 })
            _boost.Items.Add(percent);
        _boost.SelectedItem = 100;
        root.Controls.Add(_boost);
        root.Controls.Add(_eqOn);

        var bandsRow = new FlowLayoutPanel
        {
            Width = 570, Height = 94, WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight
        };
        for (var i = 0; i < 7; i++)
        {
            var column = new FlowLayoutPanel
            {
                Width = 79, Height = 80, WrapContents = false,
                FlowDirection = FlowDirection.TopDown
            };
            _bandLabels[i] = new Label
            {
                Text = NativeDirectAudio.Bands[i].ToString(System.Globalization.CultureInfo.InvariantCulture) + " Hz",
                AutoSize = true, ForeColor = BrandColors.Muted
            };
            column.Controls.Add(_bandLabels[i]);
            _bands[i] = new NumericUpDown
            {
                DecimalPlaces = 1, Minimum = -10, Maximum = 10, Increment = 0.5M,
                Width = 72, Value = 0
            };
            column.Controls.Add(_bands[i]);
            bandsRow.Controls.Add(column);
        }
        root.Controls.Add(bandsRow);
        root.Controls.Add(_eqCapability);
        root.Controls.Add(_applyEq);
        root.Controls.Add(_resetDsp);
        root.Controls.Add(Note("EQ values are staged selections. Apply and a native PCM submission receipt are required before they count as accepted effects."));
        root.Controls.Add(_appliedControls);
        var operations = new FlowLayoutPanel
        {
            Width = 590, Height = 50, WrapContents = true
        };
        operations.Controls.Add(_start);
        operations.Controls.Add(_stop);
        root.Controls.Add(operations);

        _status.ForeColor = BrandColors.Gold;
        _status.Text = "No active native PCM route. Select an installed virtual source and physical output.";
        root.Controls.Add(_status);
        root.Controls.Add(Title("4 · Live native PCM transport"));
        _transport.ForeColor = BrandColors.Muted;
        _transport.Text = "Not running. Transport counters appear only from a started bridge.";
        root.Controls.Add(_transport);
        root.Controls.Add(Note(
            "No automatic reconnect. If Bluetooth, HDMI or USB changes endpoints, " +
            "the bridge exits instead of silently switching output. High gain can " +
            "clip or damage hearing: increase only after checking the actual volume."));
        Controls.Add(root);

        _session.StatusChanged += (message, epoch) =>
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                BeginInvoke((Action)(() =>
                {
                    if (!CanPublishUi || epoch != _session.SessionEpoch) return;
                    _status.Text = message;
                    if (!_session.IsRunning)
                    {
                        _transport.Text = _session.LastTransportReceipt?.DisplayText ??
                            "Bridge stopped; previous PCM counts are historical, not live.";
                        _transport.ForeColor = BrandColors.Muted;
                    }
                    UpdateControls();
                }));
            }
            catch (InvalidOperationException) { /* Window closing. */ }
        };

        _session.TransportChanged += (sample, epoch) =>
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                BeginInvoke((Action)(() =>
                {
                    if (!CanPublishUi || !_session.IsRunning ||
                        _session.SessionEpoch != epoch) return;
                    // Counters are observed at the bridge's one-second
                    // cadence; they are NOT a visualizer of acoustic sound.
                    _transport.Text = sample.DisplayText;
                    _transport.ForeColor = sample.HasLoss ? BrandColors.Gold : BrandColors.Muted;
                }));
            }
            catch (InvalidOperationException) { /* Window closing. */ }
        };

        _refresh.Click += (_, _) => RefreshDevices();
        _virtual.SelectedIndexChanged += (_, _) => UpdateControls();
        _physical.SelectedIndexChanged += (_, _) => UpdateControls();
        _diagnose.Click += async (_, _) => await DiagnoseSelectedRouteAsync();
        _start.Click += async (_, _) => await StartRouteAsync();
        _stop.Click += async (_, _) => await StopRouteAsync();
        _applyEq.Click += async (_, _) => await ApplyEqAsync();
        _resetDsp.Click += async (_, _) => await ResetDspAsync();
        _boost.SelectedIndexChanged += async (_, _) => await ApplyBoostAsync();

        FormClosing += async (_, e) =>
        {
            if (_allowClose) return;
            e.Cancel = true;
            if (_closing) return;
            _closing = true;
            _intents.Cancel();
            _lifetime.Cancel();
            UpdateControls();
            try
            {
                // A standalone read-only check is not covered by the live
                // session lifecycle gate. Wait for its owned reap separately.
                if (_diagnosticTask is { } diagnostic)
                {
                    try { await diagnostic; }
                    catch (OperationCanceledException) when (_lifetime.IsCancellationRequested) { }
                }
                await _session.DisposeAsync();
                _allowClose = true;
                if (!IsDisposed) Close();
            }
            catch
            {
                _closing = false;
                _status.Text = "Native shutdown NOT confirmed. Retry Close or Stop if a route remains owned.";
                UpdateControls();
            }
        };
        RefreshDevices();
    }

    private static Label Title(string text) => new()
    {
        Text = text, AutoSize = true, ForeColor = BrandColors.Text,
        Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold),
        Margin = new Padding(2, 12, 0, 4)
    };

    private static Label Note(string text) => new()
    {
        Text = text, AutoSize = true,
        MaximumSize = new Size(550, 0),
        ForeColor = BrandColors.Muted,
        Margin = new Padding(2, 7, 0, 7)
    };

    private void RefreshDevices()
    {
        if (_busy || _intents.Busy || _session.IsRunning || !CanPublishUi) return;
        // Retain only EXACT previously selected device IDs. Never silently
        // re-route to a different speaker after a USB/Bluetooth hot-swap.
        var previousVirtual = _virtual.SelectedItem as NativeRouteEndpoint;
        var previousPhysical = _physical.SelectedItem as NativeRouteEndpoint;
        _virtual.Items.Clear();
        _physical.Items.Clear();
        try
        {
            _snapshot = NativeRouteSession.Discover();
            foreach (var item in _snapshot)
            {
                if (item.IsVirtual) _virtual.Items.Add(item);
                else if (item.IsOutputCandidate) _physical.Items.Add(item);
            }
            _virtual.SelectedIndex = NativeRouteSession.PreferredIndex(
                _virtual.Items.Cast<NativeRouteEndpoint>().ToArray(), previousVirtual);
            _physical.SelectedIndex = NativeRouteSession.PreferredIndex(
                _physical.Items.Cast<NativeRouteEndpoint>().ToArray(), previousPhysical);
            _status.Text = _virtual.Items.Count == 0
                ? "Own LouderMe Virtual render device not installed. No native bridge session can start."
                : _physical.Items.Count == 0
                    ? "No distinct output with readable non-LouderMe PnP ancestry. Refresh after checking devices."
                    : "Select the exact virtual source and a distinct physical output.";
        }
        catch (Exception ex) when (ex is InvalidOperationException or
                                   System.Runtime.InteropServices.COMException)
        {
            _status.Text = "Windows audio-device enumeration failed. No native stream started.";
            _snapshot = [];
        }
        UpdateControls();
    }

    private void UpdateControls()
    {
        if (IsDisposed || Disposing) return;
        var running = _session.IsRunning;
        var idle = !_busy && !_intents.Busy && !_closing && !_lifetime.IsCancellationRequested &&
            !_session.ShutdownUnconfirmed;
        var canControl = _session.CanControl;
        var pairSelected = _virtual.SelectedItem is NativeRouteEndpoint &&
            _physical.SelectedItem is NativeRouteEndpoint;
        _refresh.Enabled = idle && !running;
        _virtual.Enabled = idle && !running;
        _physical.Enabled = idle && !running;
        _diagnose.Enabled = idle && !running && pairSelected;
        _start.Enabled = idle && !running && pairSelected;
        // Stop must also cancel preflight / readiness, not wait until the
        // potentially audible child has finished its startup sequence.
        bool cancelStart = _startCancellation is { IsCancellationRequested: false };
        _stop.Enabled = !_closing && (cancelStart ||
            (!_busy && (running || _session.ShutdownUnconfirmed)));
        _stop.Text = _startCancellation is not null ? "Cancel startup and release audio" : "Stop and release audio";
        _boost.Enabled = idle && canControl;
        _eqOn.Enabled = idle && canControl;
        _applyEq.Enabled = idle && canControl;
        _resetDsp.Enabled = idle && canControl;
        uint mask = _session.SupportedEqMask;
        int available = 0;
        for (int i = 0; i < _bands.Length; i++)
        {
            bool supported = LouderMeAudioBridge.NativeRouteCapabilityWire.BandAvailable(mask, i);
            if (supported) available++;
            _bands[i].Enabled = idle && canControl && supported;
            _bandLabels[i].ForeColor = supported ? BrandColors.Text : BrandColors.Muted;
            if (canControl && !supported) _bands[i].Value = 0;
        }
        _eqCapability.Text = canControl
            ? $"{available}/7 exact EQ bands supported by this source. Unavailable bands are disabled at 0 dB."
            : "EQ availability will be reported by the native engine after safe startup.";
        _appliedControls.Text = NativeRouteIntentGate.DescribeAccepted(
            _session.SessionEpoch, _acceptedControlEpoch, canControl, _hasSubmittedControl,
            _lastAcceptedBoost, _lastAcceptedEq);
    }

    private void AcceptSubmittedControls(long epoch, int? boost = null, string? eq = null)
    {
        if (boost.HasValue) _lastAcceptedBoost = boost.Value;
        if (eq is not null) _lastAcceptedEq = eq;
        _acceptedControlEpoch = epoch;
        _hasSubmittedControl = true;
    }

    private async Task DiagnoseSelectedRouteAsync()
    {
        if (_busy || _intents.Busy || _session.IsRunning || !CanPublishUi ||
            _virtual.SelectedItem is not NativeRouteEndpoint source ||
            _physical.SelectedItem is not NativeRouteEndpoint sink)
            return;
        _busy = true;
        UpdateControls();
        _status.Text = "Checking selected endpoints (read-only; no audio started)…";
        try
        {
            var pending = _session.InspectPairAsync(_snapshot, source.Id, sink.Id, _lifetime.Token);
            _diagnosticTask = pending;
            var result = await pending;
            if (CanPublishUi) _status.Text = result.Code + ": " + result.Message;
        }
        catch (Exception)
        {
            if (CanPublishUi) _status.Text = "Native route diagnostic failed. No driver, default output or audio stream was changed.";
        }
        finally
        {
            _diagnosticTask = null;
            _busy = false;
            UpdateControls();
        }
    }

    private async Task StartRouteAsync()
    {
        if (_busy || _intents.Busy || _session.IsRunning || _session.ShutdownUnconfirmed ||
            _closing || _lifetime.IsCancellationRequested ||
            _virtual.SelectedItem is not NativeRouteEndpoint source ||
            _physical.SelectedItem is not NativeRouteEndpoint sink)
            return;
        var snapshot = _snapshot;
        var intent = _intents.TryBegin();
        if (intent is null) return;
        using var startCancellation = CancellationTokenSource.CreateLinkedTokenSource(_lifetime.Token);
        _startCancellation = startCancellation;
        _busy = true;
        try
        {
            // Reserve BEFORE the modal message pump. Stop/Close can revoke
            // this exact consent; other controls cannot replace its intent.
            UpdateControls();
            bool SameSelection() => CanPublishUi && !startCancellation.IsCancellationRequested &&
                !_session.IsRunning && !_session.ShutdownUnconfirmed &&
                ReferenceEquals(snapshot, _snapshot) &&
                _virtual.SelectedItem is NativeRouteEndpoint currentSource &&
                _physical.SelectedItem is NativeRouteEndpoint currentSink &&
                currentSource.SameEndpoint(source) && currentSink.SameEndpoint(sink);
            if (!intent.Confirm(SameSelection, () => MessageBox.Show(this,
                "Start an EXPERIMENTAL independent Windows route at 100% Boost?\n\n" +
                $"Source: {source.Name}\nPhysical output: {sink.Name}\n\n" +
                "Turn off Global Boost and EQ first. LouderMe keeps the existing neutral managed APO configuration read-only during this route. " +
                "LouderMe will not set the default playback endpoint. " +
                "A separate audio application must be routed to the selected virtual device. " +
                "No driver will be installed. The speaker/headphone output may be audible.",
                "LouderMe native DSP lab", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes))
            {
                if (CanPublishUi) _status.Text = "Native startup not authorized. No audio route was started.";
                return;
            }
            _status.Text = "Checking selected native source/output IDs…";
            _transport.Text = "Waiting for bridge start; no transport data or audio verification yet.";
            _transport.ForeColor = BrandColors.Muted;
            await StartCancellableAsync(
                token => _session.StartAsync(snapshot, source.Id, sink.Id, token),
                _session.StopAsync, startCancellation.Token);
            // A stop click queued after readiness but before the form's
            // continuation must still reap the exact startup, not publish it.
            if (startCancellation.IsCancellationRequested)
            {
                await _session.StopAsync();
                startCancellation.Token.ThrowIfCancellationRequested();
            }
            if (!intent.IsCurrent || !CanPublishUi || !_session.CanControl) return;
            // Reset both logical control and live C++ engine to unity.
            _changingBoost = true;
            try { _boost.SelectedItem = 100; }
            finally { _changingBoost = false; }
            _eqOn.Checked = false;
            foreach (var band in _bands) band.Value = 0;
            _lastAcceptedBoost = 100;
            _lastAcceptedEq = "EQ bypassed";
            _acceptedControlEpoch = _session.SessionEpoch;
            _hasSubmittedControl = false;
            _status.Text =
                "Own virtual→physical WASAPI streams started at 100%. " +
                "Real audio from another app and acoustic gain are NOT verified.";
        }
        catch (OperationCanceledException) when (startCancellation.IsCancellationRequested)
        {
            if (!CanPublishUi) return;
            _status.Text = _session.ShutdownUnconfirmed
                ? "Startup cancelled but process exit NOT confirmed. Retry Stop."
                : "Native startup cancelled; no active route accepted.";
            _transport.Text = _session.LastTransportReceipt?.DisplayText ?? "No live PCM counters.";
            _transport.ForeColor = _session.ShutdownUnconfirmed ? BrandColors.Gold : BrandColors.Muted;
        }
        catch (LegacyApoRouteConflictException ex)
        {
            if (!CanPublishUi) return;
            _status.Text = _session.ShutdownUnconfirmed
                ? "Legacy route conflict and native process exit NOT confirmed. Retry Stop."
                : ex.Message;
            _transport.Text = "No active native route accepted.";
            _transport.ForeColor = BrandColors.Gold;
        }
        catch (Exception)
        {
            if (!CanPublishUi) return;
            _status.Text = _session.ShutdownUnconfirmed
                ? "Native startup failed and process exit NOT confirmed. Retry Stop."
                : "Native session could not start safely. Check installed virtual driver, selected endpoints and signed-driver requirements.";
            _transport.Text = "No active PCM counters: route startup failed.";
            _transport.ForeColor = BrandColors.Muted;
        }
        finally
        {
            _startCancellation = null;
            intent.Dispose();
            _busy = false;
            UpdateControls();
        }
    }

    // The session owns cleanup if Start throws. Once it returns successfully,
    // this caller owns cancellation that raced with confirmed readiness.
    internal static async Task StartCancellableAsync(Func<CancellationToken, Task> start,
        Func<Task> stop, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        await start(token);
        if (token.IsCancellationRequested)
        {
            await stop();
            token.ThrowIfCancellationRequested();
        }
    }

    private async Task StopRouteAsync()
    {
        if (_startCancellation is { } pendingStart)
        {
            if (pendingStart.IsCancellationRequested) return;
            _intents.Cancel();
            pendingStart.Cancel();
            _status.Text = "Cancelling native startup; waiting for owned process exit.";
            UpdateControls();
            return;
        }
        if (_busy || (!_session.IsRunning && !_session.ShutdownUnconfirmed)) return;
        _intents.Cancel();
        _busy = true;
        UpdateControls();
        try
        {
            await _session.StopAsync();
            _status.Text = _session.CleanStopConfirmed
                ? "Bridge exited with confirmed PCM accounting. No default-device reassignment."
                : "Owned bridge process exited. Graceful stream teardown not established.";
            _transport.Text = _session.LastTransportReceipt?.DisplayText ??
                "Stopped. Old PCM counters do not describe a new session.";
            _transport.ForeColor = BrandColors.Muted;
        }
        catch (Exception)
        {
            _status.Text = "Native route shutdown encountered an error; verify the process is stopped.";
            _transport.Text = "Route status uncertain: previous transport counters are no longer current.";
            _transport.ForeColor = BrandColors.Gold;
        }
        finally
        {
            _busy = false;
            UpdateControls();
        }
    }

    internal static void RunStartupCancellationSelfTests()
    {
        int starts = 0, stops = 0;
        Task Stop() { stops++; return Task.CompletedTask; }
        using var before = new CancellationTokenSource();
        before.Cancel();
        static void ExpectCancel(Task task)
        {
            try { task.GetAwaiter().GetResult(); }
            catch (OperationCanceledException) { return; }
            throw new InvalidOperationException("Cancelled route startup was accepted.");
        }
        ExpectCancel(StartCancellableAsync(_ => { starts++; return Task.CompletedTask; }, Stop, before.Token));
        if (starts != 0 || stops != 0) throw new InvalidOperationException("Cancelled startup launched a process.");
        using var after = new CancellationTokenSource();
        ExpectCancel(StartCancellableAsync(_ => { starts++; after.Cancel(); return Task.CompletedTask; }, Stop, after.Token));
        if (starts != 1 || stops != 1) throw new InvalidOperationException("Readiness/cancellation race did not release route.");
        using var during = new CancellationTokenSource();
        ExpectCancel(StartCancellableAsync(token => { starts++; during.Cancel(); token.ThrowIfCancellationRequested(); return Task.CompletedTask; }, Stop, during.Token));
        if (starts != 2 || stops != 1) throw new InvalidOperationException("Failed startup duplicated session-owned cleanup.");
        StartCancellableAsync(_ => { starts++; return Task.CompletedTask; }, Stop, CancellationToken.None).GetAwaiter().GetResult();
        if (starts != 3 || stops != 1) throw new InvalidOperationException("Successful startup was stopped.");
        NativeRouteIntentGate.RunSelfTests();
        Console.WriteLine("PASS: cancellable native route startup, cancellation/readiness race and exact cleanup ownership.");
    }

    private void RestoreBoostSelection()
    {
        _changingBoost = true;
        try { _boost.SelectedItem = _lastAcceptedBoost; }
        finally { _changingBoost = false; }
    }

    private async Task ApplyBoostAsync()
    {
        if (_changingBoost || _busy || _intents.Busy || !CanPublishUi || !_session.CanControl ||
            _boost.SelectedItem is not int percent)
            return;
        long epoch = _session.SessionEpoch;
        var intent = _intents.TryBegin();
        if (intent is null) return;
        try
        {
            // The command remains owned through the warning AND submitted
            // PCM acknowledgement. No nested gain/EQ/reset can overtake it.
            UpdateControls();
            bool SameCommand() => CanPublishUi && epoch == _session.SessionEpoch &&
                _session.CanControl && !_busy && _boost.SelectedItem is int selected && selected == percent;
            if (!intent.Confirm(SameCommand, () => percent <= 150 || MessageBox.Show(this,
                $"Experimental native Boost {percent}% can produce high signal levels and clipping. " +
                "Do you confirm this level for the selected physical output?",
                "Confirm high native gain", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes))
            {
                if (CanPublishUi && epoch == _session.SessionEpoch && _session.CanControl)
                {
                    RestoreBoostSelection();
                    _status.Text = "Boost was not authorized. Previous accepted setting retained.";
                }
                return;
            }
            await _session.SetBoostAsync(percent);
            if (!intent.IsCurrent || !CanPublishUi || epoch != _session.SessionEpoch || !_session.CanControl) return;
            AcceptSubmittedControls(epoch, boost: percent);
            _status.Text = $"Native render received Boost {percent}% PCM. Audible gain still not independently verified.";
        }
        catch (Exception)
        {
            if (!CanPublishUi || epoch != _session.SessionEpoch) return;
            RestoreBoostSelection();
            _status.Text = _session.ShutdownUnconfirmed
                ? "DSP receipt and process exit NOT confirmed. Retry Stop."
                : "DSP application NOT confirmed. Owned process exited; restart explicitly at 100%.";
        }
        finally
        {
            intent.Dispose();
            UpdateControls();
        }
    }

    private async Task ResetDspAsync()
    {
        if (_busy || _intents.Busy || !CanPublishUi || !_session.CanControl) return;
        long epoch = _session.SessionEpoch;
        var intent = _intents.TryBegin();
        if (intent is null) return;
        try
        {
            UpdateControls();
            if (!intent.IsCurrent || !CanPublishUi || epoch != _session.SessionEpoch || !_session.CanControl) return;
            await _session.ResetDspAsync();
            if (!intent.IsCurrent || !CanPublishUi || epoch != _session.SessionEpoch || !_session.CanControl) return;
            AcceptSubmittedControls(epoch, boost: 100, eq: "EQ bypassed");
            RestoreBoostSelection();
            _eqOn.Checked = false;
            foreach (var band in _bands) band.Value = 0;
            _status.Text = "Native render received reset PCM: Boost 100%, EQ off, all bands flat.";
        }
        catch (Exception)
        {
            if (!CanPublishUi || epoch != _session.SessionEpoch) return;
            _status.Text = _session.ShutdownUnconfirmed
                ? "DSP reset and process exit NOT confirmed. Retry Stop."
                : "Native DSP reset NOT confirmed. Owned process exited; restart explicitly.";
        }
        finally
        {
            intent.Dispose();
            UpdateControls();
        }
    }

    private async Task ApplyEqAsync()
    {
        if (_busy || _intents.Busy || !CanPublishUi || !_session.CanControl) return;
        long epoch = _session.SessionEpoch;
        var intent = _intents.TryBegin();
        if (intent is null) return;
        try
        {
            UpdateControls();
            if (!intent.IsCurrent || !CanPublishUi || epoch != _session.SessionEpoch || !_session.CanControl) return;
            var bands = _bands.Select(x => (float)x.Value).ToArray();
            bool enabled = _eqOn.Checked;
            await _session.SetEqualizerAsync(enabled, bands);
            if (!intent.IsCurrent || !CanPublishUi || epoch != _session.SessionEpoch || !_session.CanControl) return;
            AcceptSubmittedControls(epoch, eq: enabled
                ? "EQ " + string.Join(" / ", bands.Select(band => band.ToString("+0.0;-0.0;0.0",
                    System.Globalization.CultureInfo.InvariantCulture))) + " dB"
                : "EQ bypassed");
            _status.Text = enabled
                ? "Native render received PCM with supported equalizer controls."
                : "Native render received equalizer bypass PCM.";
        }
        catch (ArgumentException)
        {
            if (CanPublishUi && epoch == _session.SessionEpoch)
                _status.Text = "EQ request contains an unavailable band; no command was sent. Previous processing retained.";
        }
        catch (Exception)
        {
            if (!CanPublishUi || epoch != _session.SessionEpoch) return;
            _status.Text = _session.ShutdownUnconfirmed
                ? "Native EQ receipt and process exit NOT confirmed. Retry Stop."
                : "Native EQ application NOT confirmed. Owned process exited; restart explicitly.";
        }
        finally
        {
            intent.Dispose();
            UpdateControls();
        }
    }
}
