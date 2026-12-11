using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace NT106_EmailSender.Ui;

public class RoundTextBox : UserControl
{
    private readonly TextBox _inner;
    private readonly Label _eyeLabel;
    private bool _focused;
    private bool _isPassword;
    private bool _passwordVisible;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CornerRadius { get; set; } = 8;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Value
    {
        get => _inner.Text;
        set => _inner.Text = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Placeholder
    {
        get => _inner.PlaceholderText;
        set => _inner.PlaceholderText = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsPassword
    {
        get => _isPassword;
        set
        {
            _isPassword = value;
            _passwordVisible = false;
            _inner.UseSystemPasswordChar = value;
            _eyeLabel.Visible = value;
            _eyeLabel.Text = "Hiện";
            LayoutChildren();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsMultiline
    {
        get => _inner.Multiline;
        set
        {
            _inner.Multiline = value;
            _inner.ScrollBars = value ? ScrollBars.Vertical : ScrollBars.None;
            _inner.AcceptsReturn = value;
            LayoutChildren();
        }
    }

    public RoundTextBox()
    {
        DoubleBuffered = true;
        BackColor = Theme.Surface;
        Cursor = Cursors.IBeam;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

        _eyeLabel = new Label
        {
            AutoSize = false,
            Text = "Hiện",
            TextAlign = ContentAlignment.MiddleCenter,
            Font = Theme.SmallFont,
            ForeColor = Theme.TextSecondary,
            BackColor = Theme.InputBg,
            Visible = false,
            Cursor = Cursors.Hand
        };
        _eyeLabel.Click += (_, _) => TogglePasswordVisibility();

        _inner = new TextBox
        {
            BorderStyle = BorderStyle.None,
            Font = Theme.BodyFont,
            ForeColor = Theme.TextPrimary,
            BackColor = Theme.InputBg
        };

        _inner.Enter += (_, _) => SetFocusVisual(true);
        _inner.Leave += (_, _) => SetFocusVisual(false);

        Controls.Add(_inner);
        Controls.Add(_eyeLabel);

        Height = 40;
        Click += (_, _) => _inner.Focus();
        LayoutChildren();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        LayoutChildren();
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        LayoutChildren();
    }

    private void SetFocusVisual(bool focused)
    {
        _focused = focused;
        var bg = focused ? Theme.InputFocusBg : Theme.InputBg;
        _inner.BackColor = bg;
        _eyeLabel.BackColor = bg;
        Invalidate();
    }

    private void TogglePasswordVisibility()
    {
        if (!_isPassword) return;
        _passwordVisible = !_passwordVisible;
        _inner.UseSystemPasswordChar = !_passwordVisible;
        _eyeLabel.Text = _passwordVisible ? "Ẩn" : "Hiện";
        _eyeLabel.ForeColor = _passwordVisible ? Theme.Primary : Theme.TextSecondary;
    }

    private void LayoutChildren()
    {
        if (_inner is null || _eyeLabel is null) return;

        int leftPad = LogicalToDeviceUnits(12);
        int rightPad = LogicalToDeviceUnits(12);

        if (_eyeLabel.Visible)
        {
            int measured = TextRenderer.MeasureText("Hiện", _eyeLabel.Font).Width + LogicalToDeviceUnits(14);
            _eyeLabel.Width = Math.Max(LogicalToDeviceUnits(48), measured);
            _eyeLabel.Height = Math.Max(16, Height - LogicalToDeviceUnits(6));
            _eyeLabel.Location = new Point(Width - _eyeLabel.Width - LogicalToDeviceUnits(6), LogicalToDeviceUnits(3));
            rightPad = _eyeLabel.Width + LogicalToDeviceUnits(12);
        }

        int textWidth = Math.Max(40, Width - leftPad - rightPad);

        if (_inner.Multiline)
        {
            int padV = LogicalToDeviceUnits(10);
            _inner.Location = new Point(leftPad, padV);
            _inner.Size = new Size(textWidth, Math.Max(24, Height - padV * 2));
        }
        else
        {
            int y = Math.Max(4, (Height - _inner.Height) / 2);
            _inner.Location = new Point(leftPad, y);
            _inner.Width = textWidth;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Theme.ResolveBackdrop(Parent, Theme.Surface));

        var rect = new Rectangle(1, 1, Width - 3, Height - 3);
        using var path = Theme.CreateRoundedPath(rect, CornerRadius);
        var fill = _focused ? Theme.InputFocusBg : Theme.InputBg;
        using var brush = new SolidBrush(fill);
        g.FillPath(brush, path);

        using var pen = new Pen(_focused ? Theme.Primary : Theme.BorderDefault, _focused ? 1.5f : 1f);
        g.DrawPath(pen, path);
    }
}
