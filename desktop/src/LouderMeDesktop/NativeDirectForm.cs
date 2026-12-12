namespace LouderMeDesktop;

/// <summary>Opt-in playback within the regular product, not a separate edition.</summary>
internal sealed class NativeDirectForm : Form
{
    private readonly NativeRouteEndpoint? _output;
    private readonly ComboBox _gain = new(), _eq = new(), _speaker = new();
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
            RowCount = 9, AutoScroll = true, BackColor = BrandColors.Bg
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        for (int i = 0; i < 8; i++) table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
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
        Choice(_speaker, "native-direct-speaker");
        foreach (var speaker in NativeDirectAudio.SpeakerChoices) _speaker.Items.Add(speaker);
        _speaker.SelectedIndex = 0;
        table.Controls.Add(TextLabel("Speaker test", BrandColors.Text), 0, 5);
        table.Controls.Add(_speaker, 1, 5);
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
        Wide(actions, 6);
        _status.Name = "native-direct-status";
        _status.AutoSize = true; _status.Dock = DockStyle.Fill; _status.ForeColor = BrandColors.Cyan;
        _status.Text = outputId is null ? "Select an active physical output in Home to play." : "Ready · 5-second test · no audio capture";
        _status.Margin = new Padding(0, 9, 0, 6);
        Wide(_status, 7);
        _details.Name = "native-direct-details";
        _details.Text = "Digital gain/EQ and inactive-speaker silence are checked before playback. Standard mono/stereo/5.1/7.1 layouts only; LFE is excluded. Hearing both parts is your physical check, not global amplification.";
        _details.ForeColor = BrandColors.Muted; _details.Dock = DockStyle.Fill;
        Wide(_details, 8);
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
        var selected = _output;
        int gain = NativeDirectAudio.Levels[_gain.SelectedIndex];
        int? band = _eq.SelectedIndex == 0 ? null : NativeDirectAudio.Bands[_eq.SelectedIndex - 1];
        if (_speaker.SelectedItem is not NativeDirectAudio.SpeakerChoice speaker) return;
        using var cancellation = new CancellationTokenSource();
        var consent = new DirectPlaybackConsent();
        _active = cancellation; // reserve the operation BEFORE the modal dialog
        _play.Enabled = false; _stop.Enabled = true; _gain.Enabled = false; _eq.Enabled = false; _speaker.Enabled = false;
        _status.Text = "Checking the exact output, volume and format before consent…";
        var worker = Task.Run(() => NativeDirectAudio.Play(selected, gain, band, consent, cancellation.Token, speaker.Bit));
        try
        {
            // Preflight failure can finish the worker without offering consent.
            // Never open a stale dialog or leave a failed worker unobserved.
            if (await Task.WhenAny(consent.Ready, worker) == consent.Ready &&
                !worker.IsCompleted && !cancellation.IsCancellationRequested &&
                !IsDisposed && !Disposing && !_closeRequested)
            {
                var name = await consent.Ready;
                bool approved = MessageBox.Show(this,
                    "Output: " + name + "\n\nKeep the current output and volume unchanged. " +
                    "If it is not comfortably low, cancel and adjust it before trying again. " +
                    "Global Boost and EQ must be off. Play the 100% reference and selected native gain/EQ?",
                    "LouderMe native audio", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) == DialogResult.Yes;
                approved = approved && !cancellation.IsCancellationRequested &&
                    !worker.IsCompleted && !_closeRequested && !IsDisposed && !Disposing;
                if (approved) _status.Text = "Playing reference, then native-processed PCM…";
                consent.Decide(approved);
            }
            else consent.Decide(false);
            var result = await worker;
            cancellation.Token.ThrowIfCancellationRequested();
            _status.Text = $"Playback completed · digital ratio {result.Ratio:F3}x ({20 * Math.Log10(result.Ratio):+0.00;-0.00;0.00} dB)";
            _details.Text = $"{result.Speakers}\nEncoded digital peak {result.Peak:P1}; {result.Frames:N0} frames consumed. Not measured acoustic SPL or global audio proof.";
        }
        catch (OperationCanceledException) { _status.Text = "Cancelled or stopped · no completed playback claim."; }
        catch (TimeoutException) { _status.Text = "Consent or playback timed out · no completed playback claim."; }
        catch (LegacyApoRouteConflictException ex) { _status.Text = ex.Message; }
        catch (NotSupportedException ex) { _status.Text = ex.Message; }
        catch (Exception) { _status.Text = "Native playback could not complete. Check output, mute and device changes."; }
        finally
        {
            // Even a dialog/continuation exception must release the owned
            // worker and its route fence before another operation can start.
            consent.Decide(false);
            if (!worker.IsCompleted) cancellation.Cancel();
            try { await worker; } catch (Exception) { /* result already handled or operation aborted */ }
            _active = null;
            if (!IsDisposed && !Disposing)
            {
                _play.Enabled = true; _stop.Enabled = false; _gain.Enabled = true; _eq.Enabled = true; _speaker.Enabled = true;
                if (_closeRequested) Close();
            }
        }
    }

    internal void AssertVisualContent()
    {
        var client = RectangleToScreen(ClientRectangle);
        foreach (Control c in new Control[] { _gain, _eq, _speaker, _play, _stop, _close, _status })
            if (!c.Visible || !c.IsHandleCreated || !client.Contains(c.RectangleToScreen(c.ClientRectangle)))
                throw new InvalidOperationException("Native DSP panel controls are clipped.");
        if (_gain.Items.Count != 6 || _eq.Items.Count != 8 ||
            _speaker.Items.Count != 8 || _speaker.SelectedIndex != 0 || _stop.Enabled)
            throw new InvalidOperationException("Native DSP panel mounted an invalid initial control state.");
    }
}
