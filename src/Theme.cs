using System.Drawing.Drawing2D;

namespace CaserOneHelper;

internal static class Theme
{
    public static readonly Color Bg = Color.FromArgb(12, 16, 24);
    public static readonly Color Panel = Color.FromArgb(18, 22, 32);
    public static readonly Color Surface = Color.FromArgb(24, 28, 40);
    public static readonly Color Border = Color.FromArgb(44, 52, 68);
    public static readonly Color Text = Color.FromArgb(245, 242, 240);
    public static readonly Color TextMuted = Color.FromArgb(168, 164, 176);
    public static readonly Color TextDim = Color.FromArgb(104, 102, 120);
    public static readonly Color Accent = Color.FromArgb(255, 168, 0);
    public static readonly Color AccentDark = Color.FromArgb(192, 120, 0);
    public static readonly Color AccentBright = Color.FromArgb(255, 176, 40);
    public static readonly Color AccentLight = Color.FromArgb(255, 192, 64);

    public static readonly (double Limit, Color Fill, Color Outline, Color Price, string Name, string Label)[] Tiers =
    [
        (50.0, Color.FromArgb(20, 22, 34), Color.FromArgb(58, 68, 88), Color.FromArgb(154, 166, 186), "trash", "<50₽"),
        (200.0, Color.FromArgb(18, 26, 24), Color.FromArgb(63, 112, 84), Color.FromArgb(125, 212, 164), "cheap", "50–200₽"),
        (500.0, Color.FromArgb(22, 20, 38), Color.FromArgb(111, 82, 168), Color.FromArgb(200, 160, 255), "mid", "200–500₽"),
        (1500.0, Color.FromArgb(28, 20, 32), Color.FromArgb(168, 85, 112), Color.FromArgb(255, 154, 184), "good", "500–1500₽"),
        (5000.0, Color.FromArgb(36, 20, 16), Color.FromArgb(212, 112, 48), Color.FromArgb(255, 160, 80), "fat", "1500–5000₽"),
        (1_000_000_000.0, Color.FromArgb(42, 26, 12), Color.FromArgb(232, 144, 24), Color.FromArgb(255, 200, 64), "god", "5000₽+")
    ];

    public static readonly Dictionary<string, (Color Bg, Color Fg, Color Bar)> Phases = new()
    {
        ["COLD"] = (Color.FromArgb(18, 18, 30), Color.FromArgb(154, 164, 191), Color.FromArgb(93, 103, 134)),
        ["WARM"] = (Color.FromArgb(28, 22, 24), Color.FromArgb(255, 192, 112), Color.FromArgb(224, 136, 48)),
        ["HOT"] = (Color.FromArgb(36, 22, 16), Color.FromArgb(255, 176, 64), Color.FromArgb(255, 168, 0)),
        ["FIRE"] = (Color.FromArgb(44, 22, 12), Color.FromArgb(255, 208, 96), Color.FromArgb(255, 176, 40))
    };

    public static Font UiFont(float size, FontStyle style = FontStyle.Regular)
    {
        foreach (var family in new[] { "Bahnschrift", "Cascadia Code", "Segoe UI Variable Display", "Segoe UI" })
        {
            try
            {
                return new Font(family, size, style);
            }
            catch
            {
            }
        }
        return new Font(FontFamily.GenericSansSerif, size, style);
    }

    public static Font MonoFont(float size, FontStyle style = FontStyle.Regular)
    {
        foreach (var family in new[] { "Cascadia Mono", "Consolas", "Bahnschrift" })
        {
            try
            {
                return new Font(family, size, style);
            }
            catch
            {
            }
        }
        return new Font(FontFamily.GenericMonospace, size, style);
    }

    public static (Color Fill, Color Outline, Color Price, string Name) GetTier(double price)
    {
        foreach (var tier in Tiers)
        {
            if (price < tier.Limit)
                return (tier.Fill, tier.Outline, tier.Price, tier.Name);
        }
        var last = Tiers[^1];
        return (last.Fill, last.Outline, last.Price, last.Name);
    }

    public static void FillRoundedRect(Graphics g, Brush brush, Rectangle rect, int radius)
    {
        using var path = CreateRoundedRect(rect, radius);
        g.FillPath(brush, path);
    }

    public static void DrawRoundedRect(Graphics g, Pen pen, Rectangle rect, int radius)
    {
        using var path = CreateRoundedRect(rect, radius);
        g.DrawPath(pen, path);
    }

    public static GraphicsPath CreateRoundedRect(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        int d = radius * 2;
        path.AddArc(rect.X, rect.Y, d, d, 180f, 90f);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270f, 90f);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0f, 90f);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90f, 90f);
        path.CloseFigure();
        return path;
    }
}
