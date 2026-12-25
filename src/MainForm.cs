using System.Collections.Concurrent;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace CaserOneHelper;

internal sealed class MainForm : Form
{
    private const int MaxLogLines = 140;
    private const int WmSetRedraw = 11;
    private const string LicenseText = "Лицензия: Навсегда (Активна)";

    private readonly ScoringEngine _engine;
    private AppConfig _config;
    private WebViewFeed? _feed;

    private readonly ConcurrentQueue<(string Kind, object Payload)> _queue = new();
    private readonly ConcurrentDictionary<string, Image> _icons = new();
    private readonly LinkedList<DropItem> _recentDrops = new();
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(3.0) };
    private readonly HashSet<string> _loadingIcons = new();
    private readonly object _loadingLock = new();

    private readonly LiveDropsStrip _strip;
    private readonly Label _stripStats;
    private readonly RichTextBox _logBox;
    private readonly Label _statusLabel;
    private readonly Label _licenseLabel;
    private readonly Button _domainButton;
    private readonly Panel _statusBar;
    private readonly Label _scoreValueLabel;
    private readonly Label _phaseLabel;
    private readonly Label _reasonLabel;
    private readonly Label _headlineLabel;
    private readonly Label _statsLabel;
    private readonly Panel _scoreCard;
    private readonly ScoreBar _scoreBar;
    private readonly System.Windows.Forms.Timer _uiTimer;

    public MainForm(ScoringEngine engine, AppConfig config)
    {
        _engine = engine;
        _config = config;

        DoubleBuffered = true;
        Text = "Caser.One Helper";
        BackColor = Theme.Bg;
        ForeColor = Theme.Text;
        ClientSize = new Size(1240, 780);
        MinimumSize = new Size(980, 660);
        StartPosition = FormStartPosition.CenterScreen;
        Font = Theme.UiFont(9f);

        LoadIcon();
        ApplyHttpHeaders();

        var header = new HeaderPanel();

        _statusBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 36,
            BackColor = Theme.Bg
        };
        _licenseLabel = new Label
        {
            Text = LicenseText,
            ForeColor = Theme.AccentLight,
            AutoSize = true,
            BackColor = Theme.Bg,
            Font = Theme.UiFont(9f)
        };
        _domainButton = new Button
        {
            Text = $"Домен: {_config.NormalizedDomain}",
            AutoSize = true,
            Height = 24,
            FlatStyle = FlatStyle.Flat,
            BackColor = Theme.Surface,
            ForeColor = Theme.Text,
            Font = Theme.UiFont(8.5f, FontStyle.Bold),
            Padding = new Padding(8, 0, 8, 0),
            Cursor = Cursors.Hand
        };
        _domainButton.FlatAppearance.BorderColor = Theme.Border;
        _domainButton.FlatAppearance.BorderSize = 1;
        _domainButton.Click += (_, _) => OpenDomainDialog();

        _statusLabel = new Label
        {
            ForeColor = Theme.AccentBright,
            AutoSize = true,
            BackColor = Theme.Bg,
            Font = Theme.UiFont(9f)
        };
        _statusBar.Controls.Add(_statusLabel);
        _statusBar.Controls.Add(_domainButton);
        _statusBar.Controls.Add(_licenseLabel);
        _statusBar.Resize += (_, _) => LayoutStatusBar();

        var legendBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 34,
            BackColor = Theme.Bg,
            Padding = new Padding(18, 4, 18, 4),
            WrapContents = false
        };
        foreach (var tier in Theme.Tiers)
        {
            var badge = new Label
            {
                Text = $"  {tier.Label}  ",
                ForeColor = tier.Price,
                BackColor = tier.Fill,
                Font = Theme.UiFont(8f, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 2, 8, 2),
                Padding = new Padding(2)
            };
            var outlineColor = tier.Outline;
            badge.Paint += (_, e) =>
            {
                using var pen = new Pen(outlineColor);
                e.Graphics.DrawRectangle(pen, 0, 0, badge.Width - 1, badge.Height - 1);
            };
            legendBar.Controls.Add(badge);
        }

        var body = new DoubleBufferedPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.Bg,
            Padding = new Padding(18, 8, 18, 14)
        };

        var rightPanel = CreateRoundedCard(Theme.Panel);
        rightPanel.Dock = DockStyle.Right;
        rightPanel.Width = 320;

        var cold = Theme.Phases["COLD"];
        _scoreCard = new DoubleBufferedPanel
        {
            Location = new Point(14, 14),
            Size = new Size(292, 220),
            BackColor = cold.Bg,
            Padding = new Padding(14)
        };
        _scoreCard.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Theme.AccentDark, 1.5f);
            Theme.DrawRoundedRect(e.Graphics, pen, new Rectangle(1, 1, _scoreCard.Width - 3, _scoreCard.Height - 3), 10);
        };

        var scoreCaption = new Label
        {
            Text = "SCORE",
            ForeColor = Theme.TextDim,
            Font = Theme.UiFont(9f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(16, 16),
            BackColor = cold.Bg
        };
        _scoreValueLabel = new Label
        {
            Text = "—",
            ForeColor = cold.Fg,
            Font = Theme.UiFont(48f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(14, 36),
            BackColor = cold.Bg
        };
        _phaseLabel = new Label
        {
            Text = "COLD",
            ForeColor = cold.Fg,
            Font = Theme.UiFont(18f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(16, 108),
            BackColor = cold.Bg
        };
        _scoreBar = new ScoreBar
        {
            Location = new Point(16, 148),
            Size = new Size(260, 12),
            BackColor = cold.Bg
        };
        _reasonLabel = new Label
        {
            Text = $"Ждём ленту {_config.NormalizedDomain}…",
            ForeColor = Theme.TextMuted,
            Font = Theme.UiFont(10f),
            AutoSize = false,
            Size = new Size(260, 44),
            Location = new Point(16, 166),
            BackColor = cold.Bg
        };
        _scoreCard.Controls.AddRange([scoreCaption, _scoreValueLabel, _phaseLabel, _scoreBar, _reasonLabel]);

        _headlineLabel = new Label
        {
            ForeColor = Theme.TextMuted,
            Font = Theme.UiFont(9f),
            AutoSize = false,
            Size = new Size(280, 78),
            Location = new Point(16, 246),
            BackColor = Theme.Panel
        };
        _statsLabel = new Label
        {
            ForeColor = Theme.TextDim,
            Font = Theme.MonoFont(8.5f),
            AutoSize = false,
            Size = new Size(280, 90),
            Location = new Point(16, 330),
            BackColor = Theme.Panel
        };
        rightPanel.Controls.AddRange([_scoreCard, _headlineLabel, _statsLabel]);

        var leftPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.Bg,
            Padding = new Padding(0, 0, 14, 0)
        };

        var liveCard = CreateRoundedCard(Theme.Panel);
        liveCard.Dock = DockStyle.Top;
        liveCard.Height = 232;

        var liveHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 32,
            BackColor = Theme.Panel,
            Padding = new Padding(14, 8, 14, 0)
        };
        var liveBadge = new Label
        {
            Text = "● LIVE",
            ForeColor = Theme.AccentBright,
            Font = Theme.UiFont(9f, FontStyle.Bold),
            AutoSize = true,
            Dock = DockStyle.Left,
            BackColor = Theme.Panel
        };
        _stripStats = new Label
        {
            Text = "",
            ForeColor = Theme.TextDim,
            Font = Theme.UiFont(8f),
            AutoSize = true,
            Dock = DockStyle.Right,
            BackColor = Theme.Panel
        };
        liveHeader.Controls.Add(_stripStats);
        liveHeader.Controls.Add(liveBadge);

        _strip = new LiveDropsStrip(_icons) { Dock = DockStyle.Fill };
        liveCard.Controls.Add(_strip);
        liveCard.Controls.Add(liveHeader);

        var activityHeader = new Label
        {
            Text = "ACTIVITY",
            ForeColor = Theme.TextDim,
            Font = Theme.UiFont(9f, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 24,
            BackColor = Theme.Bg,
            Padding = new Padding(2, 6, 0, 0)
        };

        var logCard = CreateRoundedCard(Theme.Panel);
        logCard.Dock = DockStyle.Fill;
        logCard.Padding = new Padding(2);

        _logBox = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            BackColor = Theme.Panel,
            ForeColor = Theme.TextMuted,
            Font = Theme.MonoFont(9f),
            DetectUrls = false,
            HideSelection = true,
            MaxLength = 0,
            ScrollBars = RichTextBoxScrollBars.Vertical
        };
        logCard.Controls.Add(_logBox);

        leftPanel.Controls.Add(logCard);
        leftPanel.Controls.Add(activityHeader);
        leftPanel.Controls.Add(liveCard);

        body.Controls.Add(leftPanel);
        body.Controls.Add(rightPanel);

        Controls.Add(body);
        Controls.Add(legendBar);
        Controls.Add(_statusBar);
        Controls.Add(header);

        _uiTimer = new System.Windows.Forms.Timer { Interval = 35 };
        _uiTimer.Tick += (_, _) => DrainQueue();
        _uiTimer.Start();

        FormClosed += (_, _) =>
        {
            _uiTimer.Stop();
            _http.Dispose();
        };
        Shown += (_, _) => BeginInvoke(LayoutStatusBar);
    }

    public void BindFeed(WebViewFeed feed) => _feed = feed;
    public void EnqueueDrop(DropItem drop) => _queue.Enqueue(("drop", drop));
    public void EnqueueStatus(string status) => _queue.Enqueue(("status", status));
    public void EnqueueLog(string message) => _queue.Enqueue(("log", message));

    private void OpenDomainDialog()
    {
        using var dialog = new DomainDialog(_config);
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.ResultConfig == null)
            return;

        _config = dialog.ResultConfig;
        var savedPath = _config.Save();
        _domainButton.Text = $"Домен: {_config.NormalizedDomain}";
        if (_engine.LastResult == null)
            _reasonLabel.Text = $"Ждём ленту {_config.NormalizedDomain}…";

        ApplyHttpHeaders();
        LayoutStatusBar();
        EnqueueLog($"Конфиг сохранён: {savedPath}");
        _feed?.ApplyConfig(_config);
    }

    private void ApplyHttpHeaders()
    {
        _http.DefaultRequestHeaders.Remove("User-Agent");
        _http.DefaultRequestHeaders.Remove("Referer");
        _http.DefaultRequestHeaders.Remove("Origin");
        _http.DefaultRequestHeaders.Remove("Accept");

        _http.DefaultRequestHeaders.TryAddWithoutValidation(
            "User-Agent",
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36");
        _http.DefaultRequestHeaders.TryAddWithoutValidation("Referer", _config.Referer);
        _http.DefaultRequestHeaders.TryAddWithoutValidation("Origin", _config.Origin);
        _http.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "image/*,*/*;q=0.8");
    }

    private static DoubleBufferedPanel CreateRoundedCard(Color backColor)
    {
        var panel = new DoubleBufferedPanel { BackColor = backColor };
        panel.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var bg = new SolidBrush(panel.BackColor))
                g.FillRectangle(bg, panel.ClientRectangle);
            using var pen = new Pen(Theme.Border, 1f);
            Theme.DrawRoundedRect(g, pen, new Rectangle(0, 0, panel.Width - 1, panel.Height - 1), 10);
        };
        return panel;
    }

    private void LoadIcon()
    {
        try
        {
            var icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            if (icon != null)
            {
                Icon = icon;
                return;
            }
        }
        catch { }

        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "favicon.ico");
            if (File.Exists(path))
                Icon = new Icon(path);
        }
        catch { }
    }

    private void LayoutStatusBar()
    {
        _licenseLabel.Location = new Point(22, 8);
        _domainButton.Location = new Point(_licenseLabel.Right + 16, 6);

        int statusX = _statusBar.ClientSize.Width - _statusLabel.Width - 22;
        if (statusX < _domainButton.Right + 16)
            statusX = _domainButton.Right + 16;
        _statusLabel.Location = new Point(statusX, 8);
    }

    private void DrainQueue()
    {
        var drops = new List<DropItem>();
        while (_queue.TryDequeue(out var entry))
        {
            if (entry.Kind == "drop" && entry.Payload is DropItem d)
                drops.Add(d);
            else if (entry.Kind == "status" && entry.Payload is string status)
            {
                _statusLabel.Text = status.Length > 100 ? status[..100] : status;
                LayoutStatusBar();
            }
            else if (entry.Kind == "log" && entry.Payload is string line)
                AppendLog(line, Theme.TextMuted);
        }

        if (drops.Count == 0)
            return;

        var result = _engine.AddBatch(drops);
        foreach (var drop in drops)
        {
            _recentDrops.AddFirst(drop);
            FetchIconAsync(drop.ImageUrl);
        }
        while (_recentDrops.Count > LiveDropsStrip.MaxCards)
            _recentDrops.RemoveLast();

        _strip.SetDrops(_recentDrops);

        if (result != null)
        {
            UpdateScoreCard(result);
            foreach (var drop in drops)
            {
                var tier = Theme.GetTier(drop.Price);
                var multText = drop.Multiplier > 0.0 ? $" ×{drop.Multiplier:0.0}" : "";
                var tagText = string.IsNullOrEmpty(drop.Tag) ? "" : $" [{drop.Tag}]";
                var nameText = drop.Name.Length > 48 ? drop.Name[..48] : drop.Name;
                AppendLog($"{drop.Price,7:0}₽{multText}  [{result.Score,3:0}]  {nameText}{tagText}", tier.Price);
            }
        }

        _stripStats.Text = $"slots {_strip.VisibleSlots}  ·  +{drops.Count}  ·  icons live";
    }

    private void FetchIconAsync(string url)
    {
        if (string.IsNullOrEmpty(url) || _icons.ContainsKey(url))
            return;

        lock (_loadingLock)
        {
            if (!_loadingIcons.Add(url))
                return;
        }

        _ = Task.Run(async () =>
        {
            try
            {
                byte[]? bytes = null;
                foreach (var candidate in DropItem.GetImageCandidates(url))
                {
                    try
                    {
                        using var resp = await _http.GetAsync(candidate);
                        if (!resp.IsSuccessStatusCode)
                            continue;

                        var media = resp.Content.Headers.ContentType?.MediaType ?? "";
                        if (media.Length == 0 || media.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                        {
                            var data = await resp.Content.ReadAsByteArrayAsync();
                            if (data.Length > 200)
                            {
                                bytes = data;
                                break;
                            }
                        }
                    }
                    catch
                    {
                    }
                }

                if (bytes == null || bytes.Length == 0)
                    return;

                await using var ms = new MemoryStream(bytes);
                using var img = Image.FromStream(ms);
                var resized = ResizeIcon(img, LiveDropsStrip.IconSize);

                if (IsHandleCreated && !IsDisposed)
                {
                    BeginInvoke(() =>
                    {
                        _icons[url] = resized;
                        _strip.Invalidate();
                    });
                }
                else
                {
                    resized.Dispose();
                }
            }
            catch
            {
            }
            finally
            {
                lock (_loadingLock)
                    _loadingIcons.Remove(url);
            }
        });
    }

    private static Image ResizeIcon(Image src, int size)
    {
        var bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        g.InterpolationMode = InterpolationMode.HighQualityBilinear;
        float scale = Math.Min((float)size / src.Width, (float)size / src.Height);
        int w = (int)(src.Width * scale);
        int h = (int)(src.Height * scale);
        g.DrawImage(src, (size - w) / 2, (size - h) / 2, w, h);
        return bmp;
    }

    private void UpdateScoreCard(ScoreResult res)
    {
        var phaseColors = Theme.Phases.GetValueOrDefault(res.Phase, Theme.Phases["COLD"]);
        foreach (var ctrl in new Control[] { _scoreCard, _scoreValueLabel, _phaseLabel, _reasonLabel, _scoreBar })
            ctrl.BackColor = phaseColors.Bg;
        foreach (Control child in _scoreCard.Controls)
            child.BackColor = phaseColors.Bg;

        _scoreValueLabel.ForeColor = phaseColors.Fg;
        _phaseLabel.ForeColor = phaseColors.Fg;
        _reasonLabel.ForeColor = phaseColors.Fg;

        _scoreValueLabel.Text = $"{res.Score:0}";
        _phaseLabel.Text = res.Phase;
        _reasonLabel.Text = res.Reason;
        _headlineLabel.Text = res.Headline;
        _scoreBar.SetValue(res.Score, phaseColors.Bar);

        var stats = _engine.GetStats();
        _statsLabel.Text =
            $"window n={stats["n"]:0}   avg {stats["avg_price"]:0}₽\n" +
            $"momentum ×{stats["momentum"]:0.00}   ×3+ {stats["high_mult_share"] * 100:0}%\n" +
            $"fat {stats["fat_share"] * 100:0}%   кейсы {stats["case_open_rate"] * 100:0}%\n" +
            $"темп ~{_engine.DropsPerMinute():0}/мин   total {_engine.TotalCount}";
    }

    [DllImport("user32.dll")]
    private static extern nint SendMessage(nint hWnd, int msg, nint wParam, nint lParam);

    private void AppendLog(string message, Color color)
    {
        WithRedrawSuspended(() =>
        {
            _logBox.SelectionStart = _logBox.TextLength;
            _logBox.SelectionLength = 0;
            _logBox.SelectionColor = color;
            _logBox.AppendText(message + "\n");
            _logBox.SelectionLength = 0;
            TrimLogLines();
            _logBox.SelectionStart = _logBox.TextLength;
            _logBox.SelectionLength = 0;
        });
        _logBox.ScrollToCaret();
    }

    private void WithRedrawSuspended(Action action)
    {
        if (!_logBox.IsHandleCreated)
        {
            action();
            return;
        }
        SendMessage(_logBox.Handle, WmSetRedraw, IntPtr.Zero, IntPtr.Zero);
        try
        {
            action();
        }
        finally
        {
            SendMessage(_logBox.Handle, WmSetRedraw, 1, IntPtr.Zero);
            _logBox.Invalidate();
        }
    }

    private void TrimLogLines()
    {
        int total = _logBox.Lines.Length;
        if (total <= MaxLogLines)
            return;

        int cutoff = _logBox.GetFirstCharIndexFromLine(total - MaxLogLines);
        if (cutoff <= 0)
            return;

        bool wasReadOnly = _logBox.ReadOnly;
        _logBox.ReadOnly = false;
        try
        {
            _logBox.Select(0, cutoff);
            _logBox.SelectedText = "";
        }
        finally
        {
            _logBox.ReadOnly = wasReadOnly;
        }
    }
}
