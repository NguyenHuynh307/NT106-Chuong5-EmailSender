using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace NT106_EmailSender.Ui;

public class SegmentedTabs : Control
{
    private int _selectedIndex;
    private int _hoveredIndex = -1;
    private string[] _tabs = ["Soạn thư", "Nhật ký SMTP"];

    public event EventHandler? SelectedIndexChanged;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string[] Tabs
    {
        get => _tabs;
        set
        {
            _tabs = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int SelectedIndex
    {
        get => _selectedIndex;
        set
        {
            if (value < 0 || value >= _tabs.Length || value == _selectedIndex) return;
            _selectedIndex = value;
            Invalidate();
            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public SegmentedTabs()
    {
        DoubleBuffered = true;
        Height = 44;
        Cursor = Cursors.Hand;
        Font = Theme.LabelFont;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (_tabs.Length == 0) return;
        int tabWidth = Width / _tabs.Length;
        int idx = Math.Clamp(e.X / Math.Max(1, tabWidth), 0, _tabs.Length - 1);
        if (idx != _hoveredIndex)
        {
            _hoveredIndex = idx;
            Invalidate();
        }
        base.OnMouseMove(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hoveredIndex = -1;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        if (_tabs.Length == 0) return;
        int tabWidth = Width / _tabs.Length;
        int idx = Math.Clamp(e.X / Math.Max(1, tabWidth), 0, _tabs.Length - 1);
        SelectedIndex = idx;
        base.OnMouseClick(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.PageBg);

        if (_tabs.Length == 0) return;

        // Đường kẻ mảnh dưới thanh tab
        using var bottomPen = new Pen(Theme.BorderDefault, 1f);
        g.DrawLine(bottomPen, 0, Height - 1, Width, Height - 1);

        int tabWidth = Width / _tabs.Length;
        for (int i = 0; i < _tabs.Length; i++)
        {
            int x = i * tabWidth;
            int w = (i == _tabs.Length - 1) ? Width - x : tabWidth;
            var rect = new Rectangle(x, 0, w, Height - 1);

            bool active = i == _selectedIndex;
            bool hovered = i == _hoveredIndex;

            if (active)
            {
                using var activeBg = new SolidBrush(Theme.TabActiveBg);
                using var path = Theme.CreateRoundedPath(new Rectangle(rect.X, rect.Y, rect.Width, rect.Height + 6), 8);
                g.SetClip(rect);
                g.FillPath(activeBg, path);
                g.ResetClip();

                using var lineBrush = new SolidBrush(Theme.Primary);
                g.FillRectangle(lineBrush, rect.X, Height - 3, rect.Width, 3);
            }
            else if (hovered)
            {
                using var hoverBg = new SolidBrush(Color.FromArgb(0xEF, 0xEC, 0xED));
                g.FillRectangle(hoverBg, rect);
            }

            TextRenderer.DrawText(
                g,
                _tabs[i],
                active ? Theme.LabelFont : Theme.BodyFont,
                rect,
                active ? Theme.TextPrimary : Theme.TextSecondary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            );
        }
    }
}
