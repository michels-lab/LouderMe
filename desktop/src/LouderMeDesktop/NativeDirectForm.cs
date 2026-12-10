namespace LouderMeDesktop;

/// <summary>Opt-in playback within the regular product, not a separate edition.</summary>
internal sealed class NativeDirectForm : Form
{
    private readonly NativeRouteEndpoint? _output;
    private readonly ComboBox _gain = new(), _eq = new();
    private readonly Button _play = new(), _stop = new(), _close = new();
    private readonly Label _status = new(), _details = new();
    private CancellationTokenSource? _active;
    private bool _closeRequested;

    internal NativeDirectForm(string? outputId, string outputName)
    {
        _output = outputId is null ? null : NativeDirectAudio.ResolveOutput(outputId);
        Text = "LouderMe · Native DSP";
        BackColor = BrandColors.Bg;
        ForeColor = BrandColors.Text;
        Font = new Font("Segoe UI", 10f);
        Size = new Size(600, 520);
        MinimumSize = new Size(480, 440);
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Dpi;
        var table = new TableLayoutPanel {
            Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 2,
            RowCount = 8, AutoScroll = true, BackColor = BrandColors.Bg
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        for (int i = 0; i < 7; i++) table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Label TextLabel(string text, Color color, float size = 10f) =>
            new() { Text = text, ForeColor = color, Font = new Font("Segoe UI", size),
                    Dock = DockStyle.Fill, AutoSize = true, Margin = new Padding(0, 7, 0, 8) };
        void Wide(Control control, int row)
        {
            table.Controls.Add(control, 0, row);
            table.SetColumnSpan(control, 2);
        }
        Wide(TextLabel("OWN C++ ENGINE  /  DIRECT AUDIO A/B", BrandColors.Cyan, 13f), 0);
        Wide(TextLabel("Output: " + (_output?.Name ?? outputName), BrandColors.Text), 1);
        Wide(TextLabel("First: 100% flat reference. Second: selected native Boost / EQ. " +
            "Keep speaker volume low. Plays LouderMe's own signal, not Spotify or other apps. " +
            "Turn off Global Boost and EQ first; other device effects may still affect what you hear.", BrandColors.Muted), 2);
        void Choice(ComboBox combo, string name)
        {
            combo.Name = name; combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.FlatStyle = FlatStyle.Flat; combo.BackColor = BrandColors.Surface2;
            combo.ForeColor = BrandColors.Text; combo.Dock = DockStyle.Fill;
            combo.Margin = new Padding(0, 5, 0, 7);
        }
        Choice(_gain, "native-direct-gain");
        foreach (int g in NativeDirectAudio.Levels) _gain.Items.Add(g + "%");
        _gain.SelectedIndex = 1;
        table.Controls.Add(TextLabel("Boost", BrandColors.Text), 0, 3);
        table.Controls.Add(_gain, 1, 3);
        Choice(_eq, "native-direct-eq");
        _eq.Items.Add("Flat · 440 Hz");
        foreach (int band in NativeDirectAudio.Bands) _eq.Items.Add(band + " Hz · -4 dB");
        _eq.SelectedIndex = 0;
        table.Controls.Add(TextLabel("Equalizer test", BrandColors.Text), 0, 4);
        table.Controls.Add(_eq, 1, 4);
        var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, WrapContents = true };
        void ActionButton(Button button, string name, string title, Color color)
        {
            button.Name = name; button.Text = title; button.AutoSize = true;
            button.FlatStyle = FlatStyle.Flat; button.FlatAppearance.BorderColor = BrandColors.Line;
            button.BackColor = BrandColors.Surface; button.ForeColor = color;
            button.Padding = new Padding(9, 6, 9, 6); actions.Controls.Add(button);
        }
        ActionButton(_play, "native-direct-play", "Play A/B", BrandColors.Cyan);
        ActionButton(_stop, "native-direct-stop", "Stop", BrandColors.Gold);
        ActionButton(_close, "native-direct-close", "Close", BrandColors.Text);
        Wide(actions, 5);
        _status.Name = "native-direct-status";
        _status.AutoSize = true; _status.Dock = DockStyle.Fill; _status.ForeColor = BrandColors.Cyan;
        _status.Text = outputId is null ? "Select an active physical output in Home to play." : "Ready · 5-second test · no audio capture";
        _status.Margin = new Padding(0, 9, 0, 6);
        Wide(_status, 6);
        _details.Name = "native-direct-details";
        _details.Text = "Digital PCM amplitude is checked per channel in the exact encoded mixer format before playback. Hearing both parts is your physical check; global amplification is not enabled by this panel.";
        _details.ForeColor = BrandColors.Muted; _details.Dock = DockStyle.Fill;
        Wide(_details, 7);
        Controls.Add(table);
        _play.Enabled = outputId is not null; _stop.Enabled = false;
        _play.Click += async (_, _) => await PlayAsync();
        _stop.Click += (_, _) => _active?.Cancel();
        _close.Click += (_, _) => Close();
        FormClosing += (_, e) =>
        {
            if (_active is null) return;
            _closeRequested = true; _active.Cancel(); e.Cancel = true;
        };
    }

    private async Task PlayAsync()
    {
        if (_active is not null || _output is null) return;
        NativeRouteEndpoint selected;
        try { selected = NativeDirectAudio.ResolveOutput(_output.Id, _output); }
        catch (Exception)
        {
            _status.Text = "Output identity changed. Close this panel and choose again.";
            _play.Enabled = false;
            return;
        }
        int gain = NativeDirectAudio.Levels[_gain.SelectedIndex];
        int? band = _eq.SelectedIndex == 0 ? null : NativeDirectAudio.Bands[_eq.SelectedIndex - 1];
        if (MessageBox.Show(this,
            "Output: " + selected.Name + "\n\nSet a comfortable low level. " +
            "Global Boost and EQ must be off. Play the 100% reference and selected native gain/EQ?",
            "LouderMe native audio", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        if (IsDisposed || Disposing) return;
        using var cancellation = new CancellationTokenSource();
        _active = cancellation;
        _play.Enabled = false; _stop.Enabled = true; _gain.Enabled = false; _eq.Enabled = false;
        _status.Text = "Playing reference, then native-processed PCM…";
        try
        {
            var result = await Task.Run(() => NativeDirectAudio.Play(selected, gain, band, cancellation.Token));
            cancellation.Token.ThrowIfCancellationRequested();
            _status.Text = $"Playback completed · digital ratio {result.Ratio:F3}x ({20 * Math.Log10(result.Ratio):+0.00;-0.00;0.00} dB)";
            _details.Text = $"Encoded digital peak {result.Peak:P1}; {result.Frames:N0} frames consumed. Not measured acoustic SPL or global audio proof.";
        }
        catch (OperationCanceledException) { _status.Text = "Stopped · no completed playback claim."; }
        catch (LegacyApoRouteConflictException ex) { _status.Text = ex.Message; }
        catch (Exception) { _status.Text = "Native playback could not complete. Check output, mute and device changes."; }
        finally
        {
            _active = null;
            _play.Enabled = true; _stop.Enabled = false; _gain.Enabled = true; _eq.Enabled = true;
            if (_closeRequested) Close();
        }
    }

    internal void AssertVisualContent()
    {
        var client = RectangleToScreen(ClientRectangle);
        foreach (Control c in new Control[] { _gain, _eq, _play, _stop, _close, _status })
            if (!c.Visible || !c.IsHandleCreated || !client.Contains(c.RectangleToScreen(c.ClientRectangle)))
                throw new InvalidOperationException("Native DSP panel controls are clipped.");
        if (_gain.Items.Count != 6 || _eq.Items.Count != 8 || _stop.Enabled)
            throw new InvalidOperationException("Native DSP panel mounted an invalid initial control state.");
    }
}
