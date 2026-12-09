using System.Diagnostics;

namespace LouderMeDesktop;

internal sealed class AboutForm : Form
{
    private readonly DesktopUpdateService _updates;
    private DesktopUpdateCheck? _lastCheck;
    private readonly Label _updateStatus = new();
    private readonly Button _updateButton = new();

    private static readonly Color Bg = BrandColors.Bg;
    private static readonly Color Surface = BrandColors.Surface;
    private static readonly Color Surface2 = BrandColors.Surface2;
    private static readonly Color TextPrimary = BrandColors.Text;
    private static readonly Color Muted = BrandColors.Muted;
    private static readonly Color Cyan = BrandColors.Cyan;
    private static readonly Color Gold = BrandColors.Gold;

    public AboutForm(DesktopUpdateService updates)
    {
        _updates = updates;

        Text = "About LouderMe";
        Icon = BrandAssets.LoadIcon("LouderMeDesktop.Assets.LouderMe.ico");
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(480, 440);
        var workArea = Screen.FromPoint(Cursor.Position).WorkingArea;
        Size = new Size(
            Math.Min(1024, Math.Max(480, workArea.Width - 48)),
            Math.Min(840, Math.Max(440, workArea.Height - 48)));
        BackColor = Bg;
        ForeColor = TextPrimary;
        Font = new Font("Segoe UI", 10f);
        AutoScaleMode = AutoScaleMode.Dpi;
        ShowIcon = true;

        BuildUi();
    }

    private void BuildUi()
    {
        var root = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(22),
            BackColor = Bg,
            TabStop = true,
        };

        root.Controls.Add(BuildProductHero());
        root.Controls.Add(BuildAuthorCard());
        root.Controls.Add(BuildUpdateCard());
        root.Controls.Add(BuildPrivacyCard());

        // Widths are based on the actual client viewport, never an 800px card
        // on a narrower monitor. The root remains vertically scrollable.
        var fittingCards = false;
        void FitCardsToViewport()
        {
            if (root.IsDisposed || fittingCards) return;
            fittingCards = true;
            var showcase = root.ClientSize.Width >= 980 && root.ClientSize.Height >= 620;
            root.Padding = new Padding(showcase ? 12 : 22);
            var available = Math.Max(310, root.ClientSize.Width - root.Padding.Horizontal - 22);
            root.SuspendLayout();
            try
            {
                foreach (Control card in root.Controls)
                {
                    if (card is not Panel) continue;
                    card.Width = available;
                    var productCard = root.Controls.IndexOf(card) == 0;
                    var authorCard = root.Controls.IndexOf(card) == 1;
                    if (productCard || authorCard)
                    {
                        card.Padding = new Padding(showcase ? 12 : productCard ? 24 : 18);
                        card.Margin = new Padding(0, 0, 0, showcase ? 6 : 14);
                    }
                    foreach (var row in card.Controls.OfType<TableLayoutPanel>())
                    {
                        foreach (var mark in row.Controls.OfType<WaveformMarkControl>())
                            mark.Width = Math.Max(170, Math.Min(540, available - card.Padding.Horizontal - 18));
                        foreach (var author in row.Controls.OfType<FlowLayoutPanel>())
                        {
                            foreach (var studioLogo in author.Controls.OfType<PictureBox>())
                                studioLogo.Width = Math.Max(145, Math.Min(260, available - card.Padding.Horizontal - 134));
                        }
                        foreach (var social in row.Controls.OfType<FlowLayoutPanel>())
                        {
                            if (social.Controls.OfType<Panel>().Any())
                            {
                                foreach (var panel in social.Controls.OfType<Panel>())
                                {
                                    panel.Width = Math.Max(260, available - card.Padding.Horizontal - 12);
                                    panel.Height = showcase ? 36 : 46;
                                    panel.Margin = new Padding(0, showcase ? 1 : 4, 0, 0);
                                    foreach (var glyph in panel.Controls.OfType<SocialGlyphControl>())
                                        glyph.Top = showcase ? 1 : 6;
                                    foreach (var label in panel.Controls.OfType<Label>())
                                    {
                                        if (label.Text is "Instagram" or "Facebook" or "LinkedIn" or "GitHub" or "Email")
                                        {
                                            label.Width = Math.Max(120, panel.Width - 102);
                                            label.Height = panel.Height;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    // Bound the inner table to the ACTUAL compact viewport.
                    // The old auto-size calculation used unwrapped 700px hero
                    // labels and centered text outside a 480-600px window.
                    var inner = card.Controls.OfType<TableLayoutPanel>().FirstOrDefault();
                    if (inner is not null)
                    {
                        var contentWidth = Math.Max(250, available - card.Padding.Horizontal);
                        if (root.Controls.IndexOf(card) == 0)
                        {
                            var official = inner.Controls.OfType<PictureBox>().First();
                            official.Height = showcase ? 76 : 120;
                            official.Margin = new Padding(0, 2, 0, showcase ? 2 : 6);
                            foreach (var label in inner.Controls.OfType<Label>())
                            {
                                label.MaximumSize = new Size(contentWidth, 0);
                                label.Width = contentWidth;
                                if (label.Text == "LouderMe Desktop")
                                {
                                    label.AutoSize = false;
                                    label.Height = showcase ? 42 : 70;
                                    label.Margin = showcase ? new Padding(0) : new Padding(0, 12, 0, 7);
                                    label.Padding = new Padding(0, showcase ? 1 : 6, 0, showcase ? 1 : 6);
                                    label.Font = new Font("Segoe UI Semibold",
                                        showcase || contentWidth < 490 ? 21f : 26f, FontStyle.Bold);
                                    label.TextAlign = ContentAlignment.MiddleCenter;
                                    label.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                                }
                                else if (label.Text.StartsWith("System-wide gain",
                                    StringComparison.Ordinal))
                                {
                                    label.AutoSize = false;
                                    label.Height = showcase ? 27 : contentWidth < 490 ? 60 : 40;
                                    label.TextAlign = ContentAlignment.MiddleCenter;
                                    label.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                                }
                            }
                        }
                        if (root.Controls.IndexOf(card) == 1)
                        {
                            // Responsive author spread: a large real portrait
                            // and the approved studio logo, both beside the
                            // developer name. Preserve the social links below.
                            var portrait = inner.Controls.OfType<PictureBox>()
                                .FirstOrDefault(p => p.Name == "about-author-portrait");
                            var author = inner.Controls.OfType<FlowLayoutPanel>()
                                .FirstOrDefault(p => p.Name == "about-author-details");
                            var studio = author?.Controls.OfType<PictureBox>()
                                .FirstOrDefault(p => p.Name == "about-michels-lab-logo");
                            if (portrait is not null && author is not null && studio is not null)
                            {
                                var compact = contentWidth < 520;
                                var portraitWidth = showcase ? 160 : compact ? 148 : 196;
                                var portraitHeight = showcase ? 190 : compact ? 194 : 250;
                                var leftWidth = portraitWidth + 18;
                                inner.ColumnStyles[0].Width = leftWidth;
                                inner.RowStyles[0].Height = showcase ? 196 : compact ? 244 : 282;
                                portrait.Size = new Size(portraitWidth, portraitHeight);
                                author.Width = Math.Max(170, contentWidth - leftWidth - 2);
                                author.Height = showcase ? 194 : compact ? 242 : 280;
                                studio.Size = new Size(Math.Min(285, author.Width - 8),
                                    showcase || compact ? 80 : 110);
                                studio.Margin = new Padding(0, showcase ? 4 : 12, 0, 2);
                                var socials = inner.Controls.OfType<FlowLayoutPanel>()
                                    .FirstOrDefault(x => x.Name == "about-social-contacts");
                                if (socials is not null) socials.Margin = new Padding(0, showcase ? 2 : 12, 0, 0);
                                var name = author.Controls.OfType<Label>()
                                    .FirstOrDefault(p => p.Name == "about-author-name");
                                if (name is not null)
                                {
                                    name.MaximumSize = new Size(author.Width - 4, 0);
                                    name.Font = new Font("Segoe UI Semibold",
                                        compact && author.Width < 245 ? 17f : 21f,
                                        FontStyle.Bold);
                                }
                            }
                        }
                        inner.MaximumSize = new Size(contentWidth, 0);
                        inner.Width = contentWidth;
                        inner.PerformLayout();
                        var height = inner.GetPreferredSize(new Size(contentWidth, 0)).Height;
                        // Unlike AutoSize=True, these explicit bounds cannot
                        // expand horizontally beyond a narrow About window.
                        inner.AutoSize = false;
                        inner.Dock = DockStyle.Top;
                        inner.Height = Math.Max(100, height);
                        card.Height = Math.Max(150, inner.Height + card.Padding.Vertical + 10);
                    }
                }
            }
            finally
            {
                root.ResumeLayout(true);
                fittingCards = false;
            }
        }
        root.ClientSizeChanged += (_, _) => FitCardsToViewport();
        Shown += (_, _) =>
        {
            FitCardsToViewport();
            // An initially focused descendant must not open About scrolled
            // past the first half of its brand hero on compact windows.
            BeginInvoke((Action)(() =>
            {
                FitCardsToViewport();
                // WinForms initially focused a lower Check-for-updates/Close
                // button, scrolling the entire About hero offscreen.
                // Give initial focus to the top scroll container instead;
                // Tab navigation of real buttons remains enabled afterward.
                ActiveControl = root;
                root.Focus();
                root.AutoScrollPosition = Point.Empty;
                root.PerformLayout();
            }));
        };

        var close = BrandButton("Close", Cyan);
        close.Click += (_, _) => Close();
        close.Margin = new Padding(0, 2, 0, 20);
        root.Controls.Add(close);

        Controls.Add(root);
    }

    internal void AssertVisibleContent()
    {
        PerformLayout();
        Application.DoEvents();
        var root = Controls.OfType<FlowLayoutPanel>().FirstOrDefault()
            ?? throw new InvalidOperationException("About scroll container missing");
        if (!root.AutoScroll)
            throw new InvalidOperationException("About scroll is disabled");
        var cards = root.Controls.OfType<Panel>().ToArray();
        if (cards.Length != 4)
            throw new InvalidOperationException("About must contain four visible sections");
        foreach (var card in cards)
        {
            if (card.Width < 285 || card.Height < 105)
                throw new InvalidOperationException(
                    $"About card collapsed to {card.Width}x{card.Height}");
            var inner = card.Controls.OfType<Control>().FirstOrDefault()
                ?? throw new InvalidOperationException("About card is empty");
            if (inner.Width < 220 || inner.Height < 30)
                throw new InvalidOperationException("About content collapsed or invisible");
        }
        var authorCard = cards[1].Controls.OfType<TableLayoutPanel>().First();
        var portrait = authorCard.Controls.OfType<PictureBox>()
            .FirstOrDefault(p => p.Name == "about-author-portrait")
            ?? throw new InvalidOperationException("Large author photograph missing.");
        var details = authorCard.Controls.OfType<FlowLayoutPanel>()
            .FirstOrDefault(p => p.Name == "about-author-details");
        var studio = details?.Controls.OfType<PictureBox>()
            .FirstOrDefault(p => p.Name == "about-michels-lab-logo");
        if (portrait.Image is null || portrait.Width < 145 || portrait.Height < 185 ||
            studio?.Image is null || studio.Width < 160 || studio.Height < 70)
            throw new InvalidOperationException(
                "About must show large owner portrait and actual Michel's Lab logo.");
        if (portrait.Right > authorCard.ClientSize.Width ||
            details is null || details.Right > authorCard.ClientSize.Width)
            throw new InvalidOperationException(
                "About author portrait or official studio logo overflows the card.");
        var product = cards[0].Controls.OfType<TableLayoutPanel>().First();
        var logo = product.Controls.OfType<PictureBox>().FirstOrDefault()
            ?? throw new InvalidOperationException("About official logo is missing");
        if (logo.Image is null || logo.Width < 150 || logo.Height < 60)
            throw new InvalidOperationException("About product hero is not rendered");
        var view = root.RectangleToScreen(root.ClientRectangle);
        var brand = logo.RectangleToScreen(logo.ClientRectangle);
        if (brand.Top < view.Top - 3 || brand.Left < view.Left - 3 ||
            brand.Right > view.Right + 3)
            throw new InvalidOperationException(
                $"About hero clipped: logo={brand}, viewport={view}, scroll={root.AutoScrollPosition}, " +
                $"focus={ActiveControl?.Name ?? "(unnamed)"}");
        foreach (var label in product.Controls.OfType<Label>())
        {
            var bounds = label.RectangleToScreen(label.ClientRectangle);
            if (bounds.Left < view.Left - 3 || bounds.Right > view.Right + 3)
                throw new InvalidOperationException(
                    $"About text is horizontally clipped: {label.Text}");
            if (label.Text == "LouderMe Desktop" &&
                (bounds.Top <= brand.Top || bounds.Top < brand.Bottom - 8 ||
                 label.Height < label.Font.Height + label.Padding.Vertical))
                throw new InvalidOperationException(
                    "About product title is clipped or overlaps the product logo.");
        }
    }

    internal void AssertInitialShowcaseContacts()
    {
        var root = Controls.OfType<FlowLayoutPanel>().Single();
        root.AutoScrollPosition = Point.Empty;
        root.PerformLayout();
        Application.DoEvents();
        if (root.AutoScrollPosition.Y != 0 || root.ClientSize.Width < 980 ||
            root.ClientSize.Height < 620)
            throw new InvalidOperationException("Normal About viewport not at initial top.");
        var view = root.RectangleToScreen(root.ClientRectangle);
        var social = Controls.Find("about-social-contacts", true).OfType<FlowLayoutPanel>().Single();
        var rows = social.Controls.OfType<Panel>().ToArray();
        string[] names = ["Instagram", "Facebook", "LinkedIn", "GitHub", "Email"];
        if (rows.Length != names.Length) throw new InvalidOperationException("Missing social rows.");
        for (int i = 0; i < names.Length; ++i)
        {
            var label = rows[i].Controls.OfType<Label>().Single(x => x.Text == names[i]);
            var glyph = rows[i].Controls.OfType<SocialGlyphControl>().Single();
            foreach (Control target in new Control[] { rows[i], label, glyph })
            {
                var bounds = target.RectangleToScreen(target.ClientRectangle);
                if (!target.Visible || bounds.Width < 24 || bounds.Height < 24 ||
                    !view.Contains(bounds))
                    throw new InvalidOperationException($"Initial About contact clipped: {names[i]} {bounds}, viewport {view}");
            }
        }
        foreach (var name in new[] { "about-author-portrait", "about-michels-lab-logo", "about-author-name" })
        {
            var target = Controls.Find(name, true).Single();
            if (!target.Visible || !view.Contains(target.RectangleToScreen(target.ClientRectangle)))
                throw new InvalidOperationException($"Initial About identity clipped: {name}");
        }
    }

    private Control BuildProductHero()
    {
        var card = CardPanel(800);
        card.Padding = new Padding(24);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Color.Transparent,
        };

        // Display the same canonical SVG-derived logo as the main window.
        // Never reconstruct the LouderMe wordmark from loose labels.
        var officialLockup = new PictureBox
        {
            Name = "about-official-louderme-lockup",
            Image = BrandAssets.LoadBitmap("LouderMeDesktop.Assets.LouderMeOfficialDarkLockup.png"),
            Width = 280,
            Height = 120,
            Dock = DockStyle.Top,
            BackColor = BrandColors.Bg,
            SizeMode = PictureBoxSizeMode.Zoom,
            Margin = new Padding(0, 2, 0, 6),
            AccessibleName = "Official LouderMe logo",
        };
        layout.Controls.Add(officialLockup);

        layout.Controls.Add(new Label
        {
            AutoSize = true,
            Text = "LouderMe Desktop",
            ForeColor = TextPrimary,
            Font = new Font("Segoe UI Semibold", 26f, FontStyle.Bold),
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 12, 0, 7),
            Padding = new Padding(0, 4, 0, 4),
        });

        layout.Controls.Add(new Label
        {
            AutoSize = true,
            Text = StorePackageContext.IsPackaged
                ? $"v{_updates.CurrentVersionText} · MSIX native-engine preview (Boost/EQ inactive)"
                : $"v{_updates.CurrentVersionText} · Windows x64 · Stable channel",
            ForeColor = Cyan,
            Font = new Font("Consolas", 9f, FontStyle.Bold),
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 6, 0, 4),
        });

        layout.Controls.Add(new Label
        {
            AutoSize = true,
            MaximumSize = new Size(700, 0),
            TextAlign = ContentAlignment.MiddleCenter,
            Text = StorePackageContext.IsPackaged
                ? "Native Windows audio route under integration. System output volume works; Boost and EQ remain disabled until our own driver, C++ DSP and physical playback path are verified."
                : "System-wide gain, equalization and transparent diagnostics in a focused Michel's Lab audio workspace.",
            ForeColor = Muted,
            Anchor = AnchorStyles.None,
        });

        card.Controls.Add(layout);
        return card;
    }

    private Control BuildAuthorCard()
    {
        var card = CardPanel(800);
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = Color.Transparent,
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 214));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 282));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var portrait = new PictureBox
        {
            Name = "about-author-portrait",
            Width = 196,
            Height = 250,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Surface,
            Image = BrandAssets.LoadBitmap("LouderMeDesktop.Assets.MichelDuarte.jpg"),
            Margin = new Padding(0, 0, 16, 10),
            AccessibleName = "Michel Duarte portrait",
        };
        layout.Controls.Add(portrait, 0, 0);

        var author = new FlowLayoutPanel
        {
            Name = "about-author-details",
            Dock = DockStyle.Top,
            AutoSize = false,
            Height = 280,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Margin = new Padding(0),
        };
        author.Controls.Add(Eyebrow("ABOUT THE AUTHOR", Gold));
        author.Controls.Add(new Label
        {
            AutoSize = true,
            Name = "about-author-name",
            Text = DeveloperProfile.Developer,
            ForeColor = TextPrimary,
            Font = new Font("Segoe UI Semibold", 21f, FontStyle.Bold),
            Margin = new Padding(0, 7, 0, 2),
        });
        author.Controls.Add(new Label
        {
            AutoSize = true,
            Text = "Developer · Michel's Lab",
            ForeColor = Muted,
        });

        // The exact MichelsLabLockup.png sync target is checked against the master.
        // This separately named derivative is generated from the verified canonical source.
        // This is the canonical Michel's Lab lockup, not a typographic
        // substitute. The build precomposites its alpha against the actual
        // author-card surface to avoid WinForms magenta DrawToBitmap artifacts.
        author.Controls.Add(new PictureBox
        {
            Name = "about-michels-lab-logo",
            Width = 285,
            Height = 110,
            Image = BrandAssets.LoadBitmap(
                "LouderMeDesktop.Assets.MichelsLabDarkLockup.png"),
            BackColor = Surface,
            SizeMode = PictureBoxSizeMode.Zoom,
            Margin = new Padding(0, 12, 0, 2),
            AccessibleName = "Official Michel's Lab logo",
        });
        author.Controls.Add(new Label
        {
            AutoSize = true,
            Text = "TOOLS WITH IDENTITY.",
            ForeColor = Gold,
            Font = new Font("Consolas", 9f, FontStyle.Bold),
            Margin = new Padding(0, 4, 0, 4),
        });
        layout.Controls.Add(author, 1, 0);

        var socials = new FlowLayoutPanel
        {
            Name = "about-social-contacts",
            AutoSize = true,
            Dock = DockStyle.Top,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Margin = new Padding(0, 12, 0, 0),
        };
        socials.Controls.Add(SocialRow(SocialNetwork.Instagram, "Instagram", DeveloperProfile.Instagram));
        socials.Controls.Add(SocialRow(SocialNetwork.Facebook, "Facebook", DeveloperProfile.Facebook));
        socials.Controls.Add(SocialRow(SocialNetwork.LinkedIn, "LinkedIn", DeveloperProfile.LinkedIn));
        socials.Controls.Add(SocialRow(SocialNetwork.GitHub, "GitHub", DeveloperProfile.GitHub));
        socials.Controls.Add(SocialRow(SocialNetwork.Email, "Email", $"mailto:{DeveloperProfile.Email}"));
        layout.SetColumnSpan(socials, 2);
        layout.Controls.Add(socials, 0, 1);

        card.Controls.Add(layout);
        return card;
    }

    private Control BuildUpdateCard()
    {
        var card = CardPanel(800);
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 3,
            BackColor = Color.Transparent,
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        layout.Controls.Add(Eyebrow("SOFTWARE", Cyan), 0, 0);
        layout.SetColumnSpan(layout.GetControlFromPosition(0, 0)!, 2);

        _updateStatus.AutoSize = true;
        _updateStatus.ForeColor = Muted;
        _updateStatus.Text = $"Current version: v{_updates.CurrentVersionText}";
        _updateStatus.Margin = new Padding(0, 9, 10, 0);
        layout.Controls.Add(_updateStatus, 0, 1);

        _updateButton.Text = StorePackageContext.IsPackaged
            ? "Updates via Microsoft Store"
            : "Check for updates";
        if (StorePackageContext.IsPackaged)
        {
            _updateButton.Enabled = false;
            _updateStatus.Text = "Microsoft Store manages updates for this installation.";
        }
        _updateButton.AutoSize = true;
        _updateButton.FlatStyle = FlatStyle.Flat;
        _updateButton.ForeColor = Cyan;
        _updateButton.BackColor = Surface2;
        _updateButton.FlatAppearance.BorderColor = BrandColors.Line;
        _updateButton.Padding = new Padding(10, 5, 10, 5);
        _updateButton.Click += async (_, _) => await HandleUpdateActionAsync();
        layout.Controls.Add(_updateButton, 1, 1);

        var channel = new Label
        {
            AutoSize = true,
            MaximumSize = new Size(720, 0),
            ForeColor = Muted,
            Text = StorePackageContext.IsPackaged
                ? "Microsoft Store will manage MSIX updates after an approved public submission. The GitHub EXE updater is disabled for Store packages."
                : "LouderMe checks the public Michel's Lab stable Windows feed. Downloads are SHA-256 verified before Windows is asked to launch the installer.",
            Margin = new Padding(0, 9, 0, 0),
        };
        layout.SetColumnSpan(channel, 2);
        layout.Controls.Add(channel, 0, 2);

        card.Controls.Add(layout);
        return card;
    }

    private Control BuildPrivacyCard()
    {
        var card = CardPanel(800);
        var stack = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
        };

        stack.Controls.Add(Eyebrow("PRIVACY · LEGAL · THIRD-PARTY", Gold));
        if (StorePackageContext.IsPackaged)
        {
            stack.Controls.Add(Body(
                "LouderMe stores settings locally and does not record or upload your audio. " +
                "The Microsoft Store MSIX preflight contains the own C++ DSP and read-only native route diagnostic; " +
                "neither installs a driver nor starts global Boost/EQ. They remain disabled."));
            stack.Controls.Add(Body(
                "This preview does not use Equalizer APO. A signed and installed native virtual endpoint " +
                "and independently verified physical audio route are required before store publication."));
            stack.Controls.Add(Body(
                "This preflight package is not approved, signed or published by Microsoft Store. " +
                "Do not install it as a substitute for the working GitHub release."));
        }
        else
        {
            stack.Controls.Add(Body(
                "LouderMe processes its settings locally. The Desktop app does not record or upload your audio. " +
                "Global Boost and EQ are written to the local Windows audio-effects configuration."));
            stack.Controls.Add(Body(
                "System-wide boost above the native Windows endpoint maximum uses user-installed Equalizer APO 1.4.2. " +
                "Equalizer APO is not bundled or redistributed by LouderMe. ASIO and WASAPI exclusive streams can bypass Windows system effects."));
            stack.Controls.Add(Body(
                "This build publishes SHA-256 integrity data. Authenticode publisher signing is not configured yet, so Windows SmartScreen may still show a reputation warning."));
        }
        stack.Controls.Add(new Label
        {
            AutoSize = true,
            Text = DeveloperProfile.Copyright,
            ForeColor = TextPrimary,
            Margin = new Padding(0, 10, 0, 0),
        });
        stack.Controls.Add(new Label
        {
            AutoSize = true,
            Text = "Proprietary · All Rights Reserved",
            ForeColor = Gold,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
        });

        var apo = BrandButton("Equalizer APO official project", Cyan);
        apo.Margin = new Padding(0, 10, 0, 0);
        apo.Click += (_, _) => OpenUrl("https://sourceforge.net/projects/equalizerapo/files/1.4.2/");
        stack.Controls.Add(apo);

        card.Controls.Add(stack);
        return card;
    }

    private async Task HandleUpdateActionAsync()
    {
        if (StorePackageContext.IsPackaged) return;
        try
        {
            _updateButton.Enabled = false;

            if (_lastCheck?.UpdateAvailable == true && _lastCheck.Manifest is not null)
            {
                _updateStatus.Text = "Downloading verified installer…";
                var progress = new Progress<int>(p =>
                {
                    _updateStatus.Text = $"Downloading LouderMe v{_lastCheck.LatestVersion} · {p}%";
                });
                var manifest = _lastCheck.Manifest;
                var installer = await _updates.DownloadInstallerAsync(manifest, progress);
                _updateStatus.Text = "Installer verified. Opening Windows installer…";
                _updates.LaunchInstaller(installer, manifest);
                return;
            }

            _updateStatus.Text = "Checking stable channel…";
            _lastCheck = await _updates.CheckAsync();
            _updateStatus.Text = _lastCheck.Message;
            _updateStatus.ForeColor = _lastCheck.UpdateAvailable ? Gold : Cyan;
            _updateButton.Text = _lastCheck.UpdateAvailable
                ? $"Install v{_lastCheck.LatestVersion}"
                : "Check again";
        }
        catch (Exception ex)
        {
            _updateStatus.ForeColor = BrandColors.Red;
            _updateStatus.Text = "Update check failed: " + ex.Message;
            _updateButton.Text = "Retry";
        }
        finally
        {
            _updateButton.Enabled = true;
        }
    }

    private static Panel SocialRow(SocialNetwork network, string name, string url)
    {
        var row = new Panel
        {
            Width = 720,
            Height = 46,
            BackColor = Surface2,
            Margin = new Padding(0, 4, 0, 0),
            Cursor = Cursors.Hand,
        };

        var badge = new SocialGlyphControl
        {
            Network = network,
            Location = new Point(6, 6),
            Cursor = Cursors.Hand,
        };
        var label = new Label
        {
            Text = name,
            Location = new Point(50, 0),
            Width = 600,
            Height = 46,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = TextPrimary,
            Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold),
            Cursor = Cursors.Hand,
        };
        var arrow = new Label
        {
            Text = "↗",
            Dock = DockStyle.Right,
            Width = 36,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Cyan,
            Cursor = Cursors.Hand,
        };

        void Open(object? _, EventArgs __) => OpenUrl(url);
        row.Click += Open;
        badge.Click += Open;
        label.Click += Open;
        arrow.Click += Open;

        row.Controls.Add(badge);
        row.Controls.Add(label);
        row.Controls.Add(arrow);
        return row;
    }

    private static Panel CardPanel(int width)
    {
        var panel = new Panel
        {
            Width = width,
            Height = 230,
            AutoSize = false,
            BackColor = Surface,
            Padding = new Padding(18),
            Margin = new Padding(0, 0, 0, 14),
        };
        panel.Paint += (_, e) =>
        {
            using var pen = new Pen(BrandColors.Line);
            var rect = panel.ClientRectangle;
            rect.Width -= 1;
            rect.Height -= 1;
            e.Graphics.DrawRectangle(pen, rect);
        };
        return panel;
    }

    private static Label Eyebrow(string text, Color color) => new()
    {
        AutoSize = true,
        Text = text,
        ForeColor = color,
        Font = new Font("Consolas", 9f, FontStyle.Bold),
    };

    private static Label Body(string text) => new()
    {
        AutoSize = true,
        MaximumSize = new Size(720, 0),
        Text = text,
        ForeColor = Muted,
        Margin = new Padding(0, 9, 0, 0),
    };

    private static Button BrandButton(string text, Color accent) => new()
    {
        AutoSize = true,
        Text = text,
        FlatStyle = FlatStyle.Flat,
        ForeColor = accent,
        BackColor = Surface2,
        Padding = new Padding(10, 5, 10, 5),
        FlatAppearance = { BorderColor = BrandColors.Line, BorderSize = 1 },
    };

    private static void OpenUrl(string url)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = url,
            UseShellExecute = true,
        });
    }
}
