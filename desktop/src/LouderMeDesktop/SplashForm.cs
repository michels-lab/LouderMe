namespace LouderMeDesktop;

internal sealed class SplashForm : Form
{
    public SplashForm()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(560, 330);
        BackColor = BrandColors.Bg;
        ShowInTaskbar = false;
        TopMost = true;

        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(34),
            BackColor = BrandColors.Bg,
        };
        panel.Paint += (_, e) =>
        {
            using var pen = new Pen(BrandColors.Line);
            var rect = panel.ClientRectangle;
            rect.Width -= 1;
            rect.Height -= 1;
            e.Graphics.DrawRectangle(pen, rect);
        };

        var stack = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent,
        };

        // Render the official approved lockup, rather than two independent
        // labels and a waveform mark with differing logo proportions.
        stack.Controls.Add(new PictureBox
        {
            Name = "splash-official-louderme-lockup",
            Width = 490,
            Height = 206,
            Image = BrandAssets.LoadBitmap(
                "LouderMeDesktop.Assets.LouderMeOfficialDarkLockup.png"),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = BrandColors.Bg,
            Margin = new Padding(0, 6, 0, 10),
            AccessibleName = "Official LouderMe logo",
        });
        stack.Controls.Add(new Label
        {
            AutoSize = false,
            Name = "splash-studio-caption",
            Width = 490,
            Height = 24,
            Text = "MICHEL'S LAB · WINDOWS AUDIO WORKSPACE",
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = BrandColors.Muted,
            Font = new Font("Consolas", 8f, FontStyle.Bold),
        });

        panel.Controls.Add(stack);
        Controls.Add(panel);
    }
    internal void CaptureMeasuredEvidence(string destination)
    {
        PerformLayout();
        Application.DoEvents();
        var logo = Controls.Find("splash-official-louderme-lockup", true).OfType<PictureBox>().Single();
        var caption = Controls.Find("splash-studio-caption", true).Single();
        var viewport = RectangleToScreen(ClientRectangle);
        var logoBounds = logo.RectangleToScreen(logo.ClientRectangle);
        var captionBounds = caption.RectangleToScreen(caption.ClientRectangle);
        if (!Visible || !logo.Visible || !caption.Visible || logo.Image is null ||
            logo.SizeMode != PictureBoxSizeMode.Zoom || !viewport.Contains(logoBounds) ||
            !viewport.Contains(captionBounds) || logoBounds.IntersectsWith(captionBounds) ||
            logoBounds.Width < 180 || logoBounds.Height < 60)
            throw new InvalidOperationException("Startup logo or caption clipped/overlapping.");
        using var shot = new Bitmap(Width, Height);
        DrawToBitmap(shot, new Rectangle(Point.Empty, Size));
        shot.Save(Path.Combine(destination, "splash-startup.png"), System.Drawing.Imaging.ImageFormat.Png);
    }
}
