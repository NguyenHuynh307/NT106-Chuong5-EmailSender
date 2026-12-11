using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace NT106_EmailSender.Ui;

public class RoundPanel : Panel
{
    private Color _fillColor = Theme.Surface;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CornerRadius { get; set; } = 16;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color FillColor
    {
        get => _fillColor;
        set
        {
            _fillColor = value;
            BackColor = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BorderColor { get; set; } = Theme.CardBorder;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public float BorderThickness { get; set; } = 1f;

    public RoundPanel()
    {
        DoubleBuffered = true;
        BackColor = _fillColor;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Theme.ResolveBackdrop(Parent, Theme.PageBg));

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = Theme.CreateRoundedPath(rect, CornerRadius);
        using var brush = new SolidBrush(_fillColor);
        g.FillPath(brush, path);

        if (BorderThickness > 0)
        {
            using var pen = new Pen(BorderColor, BorderThickness);
            g.DrawPath(pen, path);
        }
    }
}
