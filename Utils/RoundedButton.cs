using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace CafeStockManager.Utils;

/// <summary>
/// Double-buffered custom button with anti-aliased rounded corners, delicate 1px border,
/// subtle bottom elevation shadow, smooth hover tinting, and tactile pressed offset.
/// </summary>
public class RoundedButton : Button
{
    private bool _isHovered;
    private bool _isPressed;
    private int _cornerRadius = 12;
    private Color _fillColor = ThemeHelper.RoastAccent;
    private Color _hoverColor = ThemeHelper.RoastAccentHover;
    private Color _pressedColor = Color.FromArgb(118, 146, 126);
    private Color _borderColor = Color.FromArgb(132, 159, 140);
    private Color _shadowColor = Color.FromArgb(46, 133, 123, 116);
    private bool _showShadow = true;
    private bool _showActiveAccentBar;
    private bool _isActiveNav;
    private int _verticalInset;
    private Color _activeAccentBarColor = ThemeHelper.SidebarActiveAccent;

    public RoundedButton()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor |
            ControlStyles.OptimizedDoubleBuffer,
            true);

        DoubleBuffered = true;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        UseVisualStyleBackColor = false;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CornerRadius
    {
        get => _cornerRadius;
        set
        {
            _cornerRadius = Math.Max(2, value);
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color FillColor
    {
        get => _fillColor;
        set
        {
            _fillColor = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color HoverColor
    {
        get => _hoverColor;
        set
        {
            _hoverColor = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color PressedColor
    {
        get => _pressedColor;
        set
        {
            _pressedColor = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BorderColor
    {
        get => _borderColor;
        set
        {
            _borderColor = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ShadowColor
    {
        get => _shadowColor;
        set
        {
            _shadowColor = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowShadow
    {
        get => _showShadow;
        set
        {
            _showShadow = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowActiveAccentBar
    {
        get => _showActiveAccentBar;
        set
        {
            _showActiveAccentBar = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsActiveNav
    {
        get => _isActiveNav;
        set
        {
            _isActiveNav = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int VerticalInset
    {
        get => _verticalInset;
        set
        {
            _verticalInset = Math.Max(0, value);
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ActiveAccentBarColor
    {
        get => _activeAccentBarColor;
        set
        {
            _activeAccentBarColor = value;
            Invalidate();
        }
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _isHovered = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _isHovered = false;
        _isPressed = false;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        base.OnMouseDown(mevent);
        if (mevent.Button == MouseButtons.Left && Enabled)
        {
            _isPressed = true;
            Invalidate();
        }
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        base.OnMouseUp(mevent);
        if (_isPressed)
        {
            _isPressed = false;
            Invalidate();
        }
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        if (!Enabled)
        {
            _isHovered = false;
            _isPressed = false;
        }
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        Graphics g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;

        Color parentBg = Parent?.BackColor ?? ThemeHelper.CreamBackground;
        g.Clear(parentBg);

        int shadowOffset = _showShadow ? 2 : 0;
        int pressOffset = (_isPressed && Enabled) ? 1 : 0;

        int bodyWidth = Math.Max(4, Width - 1);
        int bodyHeight = Math.Max(4, Height - 1 - shadowOffset - (_verticalInset * 2));
        var bodyRect = new Rectangle(0, _verticalInset + pressOffset, bodyWidth, bodyHeight);

        if (_showShadow && Enabled && !_isPressed)
        {
            var shadowRect = new Rectangle(0, 2, bodyWidth, bodyHeight);
            using GraphicsPath shadowPath = CreateRoundedPath(shadowRect, _cornerRadius);
            using var shadowBrush = new SolidBrush(_shadowColor);
            g.FillPath(shadowBrush, shadowPath);
        }

        Color fill = !Enabled
            ? Color.FromArgb(242, 238, 232)
            : _isPressed
                ? _pressedColor
                : _isHovered
                    ? _hoverColor
                    : _fillColor;

        Color border = !Enabled
            ? Color.FromArgb(228, 221, 212)
            : _borderColor;

        Color textColor = !Enabled
            ? ThemeHelper.TextSecondary
            : ForeColor;

        using GraphicsPath bodyPath = CreateRoundedPath(bodyRect, _cornerRadius);
        using (var fillBrush = new SolidBrush(fill))
        {
            g.FillPath(fillBrush, bodyPath);
        }

        if (_showActiveAccentBar && _isActiveNav)
        {
            GraphicsState state = g.Save();
            g.SetClip(bodyPath);
            var barRect = new Rectangle(bodyRect.X + 4, bodyRect.Y + 7, 4, Math.Max(4, bodyRect.Height - 14));
            using GraphicsPath barPath = CreateRoundedPath(barRect, 2);
            using var barBrush = new SolidBrush(_activeAccentBarColor);
            g.FillPath(barBrush, barPath);
            g.Restore(state);
        }

        using (var borderPen = new Pen(border, 1f))
        {
            g.DrawPath(borderPen, bodyPath);
        }

        var textRect = new Rectangle(
            bodyRect.X + Padding.Left,
            bodyRect.Y + Padding.Top,
            Math.Max(1, bodyRect.Width - Padding.Horizontal),
            Math.Max(1, bodyRect.Height - Padding.Vertical));

        TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis;
        if (TextAlign is ContentAlignment.MiddleLeft or ContentAlignment.TopLeft or ContentAlignment.BottomLeft)
        {
            flags |= TextFormatFlags.Left;
        }
        else if (TextAlign is ContentAlignment.MiddleRight or ContentAlignment.TopRight or ContentAlignment.BottomRight)
        {
            flags |= TextFormatFlags.Right;
        }
        else
        {
            flags |= TextFormatFlags.HorizontalCenter;
        }

        TextRenderer.DrawText(g, Text, Font, textRect, textColor, flags);
    }

    internal static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        int diameter = Math.Min(Math.Max(2, radius * 2), Math.Min(rect.Width, rect.Height));
        if (diameter <= 2)
        {
            path.AddRectangle(rect);
            return path;
        }

        var arc = new Rectangle(rect.X, rect.Y, diameter, diameter);
        path.AddArc(arc, 180, 90);

        arc.X = rect.Right - diameter;
        path.AddArc(arc, 270, 90);

        arc.Y = rect.Bottom - diameter;
        path.AddArc(arc, 0, 90);

        arc.X = rect.Left;
        path.AddArc(arc, 90, 90);

        path.CloseFigure();
        return path;
    }
}
