namespace LouderMeDesktop;

// Ordinary installed/portable product: metadata-only selection. No process,
// stream, driver action, preference change or Windows default assignment.
internal sealed class NativeRouteSelectionForm : Form
{
    internal sealed record Pair(IReadOnlyList<NativeRouteEndpoint> Snapshot,
        NativeRouteEndpoint Source, NativeRouteEndpoint Output);

    private readonly Func<IReadOnlyList<NativeRouteEndpoint>> _discover;
    private IReadOnlyList<NativeRouteEndpoint> _snapshot = [];
    private readonly ComboBox _source = new(), _output = new();
    private readonly Button _refresh = new(), _check = new(), _cancel = new();
    private readonly Label _status = new();
    private bool _refreshing;
    internal Pair? Selection { get; private set; }

    internal NativeRouteSelectionForm() : this(NativeRouteSession.Discover) { }

    private NativeRouteSelectionForm(Func<IReadOnlyList<NativeRouteEndpoint>> discover)
    {
        _discover = discover;
        Text = "LouderMe · Native route compatibility";
        Icon = BrandAssets.LoadIcon("LouderMeDesktop.Assets.LouderMe.ico");
        BackColor = BrandColors.Bg;
        ForeColor = BrandColors.Text;
        Font = new Font("Segoe UI", 10f);
        Size = new Size(620, 480);
        MinimumSize = new Size(480, 440);
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Dpi;
        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 1,
            RowCount = 8, AutoScroll = true, BackColor = BrandColors.Bg
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 7; i++) table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Label TextLabel(string text, Color color) => new()
        {
            Text = text, ForeColor = color, AutoSize = true, Dock = DockStyle.Fill,
            Margin = new Padding(0, 5, 0, 5)
        };
        table.Controls.Add(TextLabel("OWN NATIVE ENGINE  /  READ-ONLY COMPATIBILITY", BrandColors.Cyan), 0, 0);
        table.Controls.Add(TextLabel("Select both endpoints explicitly. This checks Windows mixer metadata only. " +
            "It does not start audio, install a driver, change Global Boost/EQ, change the default output or verify acoustic sound.", BrandColors.Muted), 0, 1);
        table.Controls.Add(TextLabel("LouderMe virtual source", BrandColors.Text), 0, 2);
        table.Controls.Add(_source, 0, 3);
        table.Controls.Add(TextLabel("Physical playback output", BrandColors.Text), 0, 4);
        table.Controls.Add(_output, 0, 5);
        foreach (var (combo, name) in new[] { (_source, "native-inspect-source"), (_output, "native-inspect-output") })
        {
            combo.Name = name;
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.FlatStyle = FlatStyle.Flat;
            combo.BackColor = BrandColors.Surface2;
            combo.ForeColor = BrandColors.Text;
            combo.Dock = DockStyle.Fill;
            combo.Margin = new Padding(0, 3, 0, 8);
            combo.SelectedIndexChanged += (_, _) => UpdateSelection();
        }
        var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, WrapContents = true };
        void ActionButton(Button button, string name, string title, Color color)
        {
            button.Name = name; button.Text = title; button.AutoSize = true;
            button.FlatStyle = FlatStyle.Flat; button.FlatAppearance.BorderColor = BrandColors.Line;
            button.BackColor = BrandColors.Surface; button.ForeColor = color;
            button.Padding = new Padding(9, 6, 9, 6);
            actions.Controls.Add(button);
        }
        ActionButton(_refresh, "native-inspect-refresh", "Refresh devices", BrandColors.Cyan);
        ActionButton(_check, "native-inspect-check", "Check selected pair", BrandColors.Cyan);
        ActionButton(_cancel, "native-inspect-cancel", "Cancel", BrandColors.Text);
        table.Controls.Add(actions, 0, 6);
        _status.Name = "native-inspect-status";
        _status.AutoSize = true; _status.Dock = DockStyle.Fill; _status.ForeColor = BrandColors.Gold;
        table.Controls.Add(_status, 0, 7);
        Controls.Add(table);
        CancelButton = _cancel;
        _cancel.DialogResult = DialogResult.Cancel;
        _cancel.Click += (_, _) => Close();
        _refresh.Click += (_, _) => RefreshDevices();
        _check.Click += (_, _) => AcceptPair();
        RefreshDevices();
    }

    private void RefreshDevices()
    {
        var previousSource = _source.SelectedItem as NativeRouteEndpoint;
        var previousOutput = _output.SelectedItem as NativeRouteEndpoint;
        Selection = null;
        _refreshing = true;
        _check.Enabled = false;
        _source.Items.Clear();
        _output.Items.Clear();
        try
        {
            _snapshot = _discover().ToArray();
            foreach (var item in _snapshot)
            {
                if (item.IsVirtual) _source.Items.Add(item);
                else if (item.IsOutputCandidate) _output.Items.Add(item);
            }
            _source.SelectedIndex = NativeRouteSession.PreferredIndex(
                _source.Items.Cast<NativeRouteEndpoint>().ToArray(), previousSource);
            _output.SelectedIndex = NativeRouteSession.PreferredIndex(
                _output.Items.Cast<NativeRouteEndpoint>().ToArray(), previousOutput);
        }
        catch (Exception)
        {
            _snapshot = [];
            _source.Items.Clear();
            _output.Items.Clear();
        }
        finally { _refreshing = false; }
        UpdateSelection();
    }

    private void UpdateSelection()
    {
        if (_refreshing) return;
        Selection = null;
        _check.Enabled = false;
        if (_source.Items.Count == 0 || _output.Items.Count == 0)
        {
            _status.Text = "No eligible virtual source or physical output was found. No native route can be approved.";
            return;
        }
        if (_source.SelectedItem is not NativeRouteEndpoint source ||
            _output.SelectedItem is not NativeRouteEndpoint output)
        {
            _status.Text = "Choose both exact devices. Refresh never substitutes another endpoint.";
            return;
        }
        try
        {
            NativeRouteSession.ValidatePair(_snapshot, source.Id, output.Id);
            _check.Enabled = true;
            _status.Text = "Ready to inspect selected device metadata. No audio verification yet.";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        { _status.Text = "The selected endpoints are ambiguous or incompatible. Refresh and select again."; }
    }

    private void AcceptPair()
    {
        UpdateSelection();
        if (!_check.Enabled || _source.SelectedItem is not NativeRouteEndpoint source ||
            _output.SelectedItem is not NativeRouteEndpoint output) return;
        Selection = new Pair(_snapshot, source, output);
        DialogResult = DialogResult.OK;
        Close();
    }

    // Called from the real installed compact-layout smoke, with injected
    // metadata only. No device, child or audio operation is performed.
    internal static void RunMountedSelfTests(Form owner)
    {
        var source = new NativeRouteEndpoint("fixture-virtual", "LouderMe virtual",
            new(LouderMeAudioBridge.OwnedVirtualEndpoint.Kind.OwnedLab, new string('a', 64), new string('b', 64)));
        var sink = new NativeRouteEndpoint("fixture-sink", "Speakers",
            new(LouderMeAudioBridge.OwnedVirtualEndpoint.Kind.Other, null, new string('c', 64)));
        IReadOnlyList<NativeRouteEndpoint> endpoints = [source, sink];
        using var form = new NativeRouteSelectionForm(() => endpoints);
        form.Size = new Size(480, 440);
        form.Show(owner);
        Application.DoEvents();
        var client = form.RectangleToScreen(form.ClientRectangle);
        foreach (Control control in new Control[] { form._source, form._output, form._check, form._refresh, form._cancel, form._status })
            if (!control.Visible || !control.IsHandleCreated ||
                !client.Contains(control.RectangleToScreen(control.ClientRectangle)))
                throw new InvalidOperationException("Read-only native compatibility controls are clipped.");
        if (form._check.Enabled || form._source.SelectedIndex != -1 || form._output.SelectedIndex != -1)
            throw new InvalidOperationException("Native preflight silently selected an endpoint.");
        form._source.SelectedIndex = 0; form._output.SelectedIndex = 0;
        if (!form._check.Enabled) throw new InvalidOperationException("Explicit pair did not enable read-only check.");
        endpoints = [source, sink with { Name = "Renamed speakers" }];
        form.RefreshDevices();
        if (!form._check.Enabled) throw new InvalidOperationException("Safe same-identity rename lost selection.");
        endpoints = [source, sink with { Identity = sink.Identity with { PathHash = new string('d', 64) } }];
        form.RefreshDevices();
        if (form._check.Enabled || form._output.SelectedIndex != -1)
            throw new InvalidOperationException("Replacement output reused previous selection.");
        endpoints = [source, sink, sink];
        form.RefreshDevices();
        form._output.SelectedIndex = 0;
        if (form._check.Enabled) throw new InvalidOperationException("Ambiguous selected output approved.");
        endpoints = [source, sink];
        form.RefreshDevices();
        form._source.SelectedIndex = 0; form._output.SelectedIndex = 0;
        form.AcceptPair();
        if (form.Selection is not { } result || !result.Source.SameEndpoint(source) ||
            !result.Output.SameEndpoint(sink) || result.Snapshot.Count != 2)
            throw new InvalidOperationException("Read-only dialog did not return the selected immutable pair.");
        Console.WriteLine("PASS: mounted ordinary native route compatibility chooser, explicit selection, same-identity refresh, replacement and duplicate rejection; no audio.");
    }
}
