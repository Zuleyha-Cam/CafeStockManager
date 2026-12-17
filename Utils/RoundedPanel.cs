using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Drawing2D;

namespace CafeStockManager.Utils;

/// <summary>
/// Kart görünümlü arayüzler için yuvarlatılmış köşeli, hafif gölgeli, isteğe bağlı başlık
/// ve üst vurgu şeridi destekleyen çift arabellekli özel kapsayıcı paneldir.
/// </summary>
public class RoundedPanel : Panel
{
    private int _cornerRadius = 14;
    private Color _cardBackColor = ThemeHelper.CardSurface;
    private Color _borderColor = ThemeHelper.CardBorder;
    private Color _topAccentColor = Color.Empty;
    private string _cardTitle = string.Empty;
    private bool _showShadow = true;

    public RoundedPanel()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor |
            ControlStyles.OptimizedDoubleBuffer,
            true);

        DoubleBuffered = true;
        BackColor = ThemeHelper.CardSurface;
        BorderStyle = BorderStyle.None;
    }

    #region Özellikler

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CornerRadius
    {
        get => _cornerRadius;
        set
        {
            _cornerRadius = Math.Max(4, value);
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color CardBackColor
    {
        get => _cardBackColor;
        set
        {
            _cardBackColor = value;
            BackColor = value;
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
    public Color TopAccentColor
    {
        get => _topAccentColor;
        set
        {
            _topAccentColor = value;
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

    [Browsable(true)]
    [AllowNull]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public override string Text
    {
        get => _cardTitle;
        set
        {
            _cardTitle = value ?? string.Empty;
            Invalidate();
        }
    }

    #endregion

    #region Çizim İşlemleri

    // Köşe dışındaki boşlukların ebeveyn arka plan rengiyle uyumlu görünmesi için arka planı temizler.
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        Color parentBg = Parent?.BackColor ?? ThemeHelper.CreamBackground;
        e.Graphics.Clear(parentBg);
    }

    /// <summary>
    /// Kart gövdesini, alt gölgeyi, üst vurgu şeridini ve varsa kart başlığı ile ayırıcı çizgiyi çizer.
    /// </summary>
    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;

        int shadowOffset = _showShadow ? 2 : 0;
        var cardRect = new Rectangle(0, 0, Math.Max(8, Width - 1), Math.Max(8, Height - 1 - shadowOffset));

        if (_showShadow)
        {
            var shadowRect = new Rectangle(0, 2, cardRect.Width, cardRect.Height);
            using GraphicsPath shadowPath = RoundedButton.CreateRoundedPath(shadowRect, _cornerRadius);
            using var shadowBrush = new SolidBrush(Color.FromArgb(24, 133, 123, 116));
            g.FillPath(shadowBrush, shadowPath);
        }

        using GraphicsPath cardPath = RoundedButton.CreateRoundedPath(cardRect, _cornerRadius);
        using (var bgBrush = new SolidBrush(_cardBackColor))
        {
            g.FillPath(bgBrush, cardPath);
        }

        if (_topAccentColor != Color.Empty && _topAccentColor.A > 0)
        {
            GraphicsState state = g.Save();
            g.SetClip(cardPath);
            using var accentBrush = new SolidBrush(_topAccentColor);
            g.FillRectangle(accentBrush, cardRect.X, cardRect.Y, cardRect.Width + 1, 5);
            g.Restore(state);
        }

        if (!string.IsNullOrWhiteSpace(_cardTitle))
        {
            var titleRect = new Rectangle(16, 10, Math.Max(10, cardRect.Width - 32), 24);
            TextRenderer.DrawText(
                g,
                _cardTitle,
                ThemeHelper.SubtitleFont,
                titleRect,
                ThemeHelper.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            using var dividerPen = new Pen(ThemeHelper.GridLineColor, 1f);
            g.DrawLine(dividerPen, 14, 38, Math.Max(14, cardRect.Width - 14), 38);
        }

        using (var borderPen = new Pen(_borderColor, 1f))
        {
            g.DrawPath(borderPen, cardPath);
        }
    }

    #endregion
}
