using System.Drawing.Drawing2D;

namespace NT106_EmailSender.Ui;

public static class Theme
{
    // Đồng bộ bảng màu phong cách Lab05 Bài 3 & Bài 4 (tông Cineplex đỏ rượu ấm, dịu mắt)
    public static readonly Color PageBg = ColorTranslator.FromHtml("#FAF6F5");
    public static readonly Color Surface = ColorTranslator.FromHtml("#FFFFFF");
    public static readonly Color InputBg = ColorTranslator.FromHtml("#FCFAFA");
    public static readonly Color InputFocusBg = Color.White;
    public static readonly Color Primary = ColorTranslator.FromHtml("#7A1F3D");
    public static readonly Color PrimaryHover = ColorTranslator.FromHtml("#641831");
    public static readonly Color PrimaryDisabled = ColorTranslator.FromHtml("#A66B7C");
    public static readonly Color PrimaryTint = ColorTranslator.FromHtml("#F6E9EC");
    public static readonly Color TabActiveBg = ColorTranslator.FromHtml("#EFE5E8");
    public static readonly Color BorderDefault = ColorTranslator.FromHtml("#DCD5D8");
    public static readonly Color CardBorder = ColorTranslator.FromHtml("#E6E0E2");
    public static readonly Color TextPrimary = ColorTranslator.FromHtml("#1F1A1C");
    public static readonly Color TextSecondary = ColorTranslator.FromHtml("#6F6266");
    public static readonly Color Success = ColorTranslator.FromHtml("#1B7A43");
    public static readonly Color Error = ColorTranslator.FromHtml("#B42318");
    public static readonly Color LogBg = ColorTranslator.FromHtml("#FAF8F9");
    public static readonly Color ServerLogText = ColorTranslator.FromHtml("#165B56");

    public static readonly Font BrandTagFont = new("Segoe UI Semibold", 8.25f, FontStyle.Bold);
    public static readonly Font BrandFont = new("Segoe UI", 15.5f, FontStyle.Bold);
    public static readonly Font HeadingFont = new("Segoe UI", 10.5f, FontStyle.Bold);
    public static readonly Font LabelFont = new("Segoe UI", 9f, FontStyle.Bold);
    public static readonly Font BodyFont = new("Segoe UI", 9.5f, FontStyle.Regular);
    public static readonly Font SmallFont = new("Segoe UI", 8.5f, FontStyle.Regular);
    public static readonly Font ButtonFont = new("Segoe UI", 9.5f, FontStyle.Bold);
    public static readonly Font MonoFont = new("Consolas", 9.25f, FontStyle.Regular);

    public static Color ResolveBackdrop(Control? parent, Color fallback)
    {
        if (parent is RoundPanel rp) return rp.FillColor;
        if (parent is null || parent.BackColor == Color.Transparent) return fallback;
        return parent.BackColor;
    }

    public static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        if (radius <= 0 || rect.Width <= 0 || rect.Height <= 0)
        {
            path.AddRectangle(rect);
            return path;
        }

        int d = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static string FormatFileSize(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:0.#} KB";
        return $"{bytes / (1024.0 * 1024.0):0.##} MB";
    }
}
