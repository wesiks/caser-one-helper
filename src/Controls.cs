using System.Collections.Concurrent;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace CaserOneHelper;

internal sealed class DoubleBufferedPanel : Panel
{
    public DoubleBufferedPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        UpdateStyles();
    }
}

internal sealed class HeaderPanel : Panel
{
    public HeaderPanel()
    {
        DoubleBuffered = true;
        Height = 64;
        Dock = DockStyle.Top;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using (var bg = new LinearGradientBrush(ClientRectangle, Color.FromArgb(16, 24, 30), Color.FromArgb(10, 16, 20), LinearGradientMode.Vertical))
            g.FillRectangle(bg, ClientRectangle);

        using (var line = new SolidBrush(Theme.Accent))
            g.FillRectangle(line, 0, Height - 3, Width, 3);

        using var font = Theme.UiFont(26f, FontStyle.Bold);
        using var accentBrush = new SolidBrush(Theme.Accent);
        using var textBrush = new SolidBrush(Theme.Text);
        g.DrawString("CASER", font, accentBrush, 20f, 12f);
        float w = g.MeasureString("CASER", font).Width;
        g.DrawString(".ONE HELPER", font, textBrush, 20f + w - 6f, 12f);
    }
}

internal sealed class LiveDropsStrip : Panel
{
    public const int CardWidth = 138;
    public const int CardHeight = 176;
    public const int IconSize = 68;
    public const int Gap = 10;
    public const int MaxCards = 14;

    private readonly List<DropItem> _items = new();
    private readonly ConcurrentDictionary<string, Image> _icons;
    public int VisibleSlots { get; private set; }

    public LiveDropsStrip(ConcurrentDictionary<string, Image> icons)
    {
        _icons = icons;
        DoubleBuffered = true;
        BackColor = Color.Transparent;
        Height = 200;
        Resize += (_, _) => Invalidate();
    }

    public void SetDrops(IEnumerable<DropItem> drops)
    {
        _items.Clear();
        _items.AddRange(drops.Take(MaxCards));
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBilinear;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(Theme.Panel);

        VisibleSlots = Math.Max(4, Math.Min(MaxCards, (Width - Gap) / (CardWidth + Gap)));
        for (int i = 0; i < VisibleSlots && i < _items.Count; i++)
        {
            var drop = _items[i];
            var tier = Theme.GetTier(drop.Price);
            int x = Gap + i * (CardWidth + Gap);
            int y = 8;
            var rect = new Rectangle(x, y, CardWidth, CardHeight);

            using (var fill = new SolidBrush(tier.Fill))
                Theme.FillRoundedRect(g, fill, rect, 8);
            using (var pen = new Pen(tier.Outline, 1.5f))
                Theme.DrawRoundedRect(g, pen, rect, 8);
            using (var bar = new SolidBrush(tier.Price))
                g.FillRectangle(bar, x, y + 10, 3, CardHeight - 20);

            if (!string.IsNullOrEmpty(drop.ImageUrl) && _icons.TryGetValue(drop.ImageUrl, out var icon))
                g.DrawImage(icon, x + (CardWidth - IconSize) / 2, y + 16, IconSize, IconSize);

            var title = drop.Name.Length <= 34 ? drop.Name : drop.Name[..32] + "…";
            using (var f = Theme.UiFont(8f))
            using (var b = new SolidBrush(Theme.Text))
                g.DrawString(title, f, b, new RectangleF(x + 10, y + 100, 120f, 38f));

            using (var f = Theme.UiFont(12f, FontStyle.Bold))
            using (var b = new SolidBrush(tier.Price))
            {
                var priceText = $"{drop.Price:0}₽";
                g.DrawString(priceText, f, b, x + (CardWidth - g.MeasureString(priceText, f).Width) / 2f, y + 142);
            }

            var badge = string.Equals(drop.Tag, "HOT", StringComparison.OrdinalIgnoreCase)
                ? "HOT"
                : (drop.Multiplier >= 3.0 ? $"×{drop.Multiplier:0.0}" : "");

            if (badge.Length > 0)
            {
                using var f = Theme.UiFont(7f, FontStyle.Bold);
                using var b = new SolidBrush(Theme.Accent);
                g.DrawString(badge, f, b, x + CardWidth - 36, y + 10);
            }
        }
    }
}

internal sealed class ScoreBar : Panel
{
    private double _value;
    private Color _color = Theme.Phases["COLD"].Bar;

    public ScoreBar()
    {
        Height = 12;
        DoubleBuffered = true;
    }

    public void SetValue(double value, Color color)
    {
        _value = value;
        _color = color;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var track = new Rectangle(0, 2, Width, Height - 4);
        using (var bg = new SolidBrush(Color.FromArgb(10, 10, 20)))
            Theme.FillRoundedRect(g, bg, track, 4);

        int w = Math.Max(4, (int)(Width * Math.Clamp(_value, 0.0, 100.0) / 100.0));
        var fillRect = new Rectangle(0, 2, w, Height - 4);
        using var fg = new SolidBrush(_color);
        Theme.FillRoundedRect(g, fg, fillRect, 4);
    }
}
