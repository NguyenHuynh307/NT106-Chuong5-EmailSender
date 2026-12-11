using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace NT106_EmailSender.Ui;

public enum ButtonVariant
{
    Primary,
    Outline,
    Subtle
}

public class RoundButton : Button
{
    private bool _hovered;
    private bool _pressed;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ButtonVariant Variant { get; set; } = ButtonVariant.Primary;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CornerRadius { get; set; } = 10;

    public RoundButton()
    {
        DoubleBuffered = true;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        Font = Theme.ButtonFont;
        Height = 44;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hovered = false;
        _pressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        _pressed = true;
        Invalidate();
        base.OnMouseDown(mevent);
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        _pressed = false;
        Invalidate();
        base.OnMouseUp(mevent);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Theme.ResolveBackdrop(Parent, Theme.Surface));

        var rect = new Rectangle(1, 1, Width - 3, Height - 3);
        using var path = Theme.CreateRoundedPath(rect, CornerRadius);

        Color fill;
        Color border;
        Color fore;

        if (!Enabled)
        {
            fill = Variant == ButtonVariant.Primary ? Theme.PrimaryDisabled : Theme.TabActiveBg;
            border = Theme.BorderDefault;
            fore = Variant == ButtonVariant.Primary ? Color.White : Theme.TextSecondary;
        }
        else if (Variant == ButtonVariant.Primary)
        {
            fill = _pressed || _hovered ? Theme.PrimaryHover : Theme.Primary;
            border = fill;
            fore = Color.White;
        }
        else if (Variant == ButtonVariant.Outline)
        {
            fill = _hovered ? Theme.PrimaryTint : Theme.Surface;
            border = Theme.Primary;
            fore = Theme.Primary;
        }
        else
        {
            fill = _hovered ? Theme.TabActiveBg : Theme.Surface;
            border = Theme.BorderDefault;
            fore = Theme.TextPrimary;
        }

        using var brush = new SolidBrush(fill);
        g.FillPath(brush, path);

        if (Variant != ButtonVariant.Primary)
        {
            using var pen = new Pen(border, 1.1f);
            g.DrawPath(pen, path);
        }

        TextRenderer.DrawText(
            g,
            Text,
            Font,
            rect,
            fore,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
        );
    }
}
