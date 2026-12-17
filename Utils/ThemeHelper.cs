using System.Globalization;

namespace CafeStockManager.Utils;

/// <summary>
/// Uygulama genelindeki pastel renk paletini, tipografi tanımlarını ve WinForms bileşen stil yardımcılarını merkezileştirir.
/// </summary>
public static class ThemeHelper
{
    #region Pastel Renk Paleti ve Tipografi

    // Pastel kafe teması ana ve vurgu renkleri
    public static readonly Color EspressoDark = Color.FromArgb(239, 230, 218);       // #EFE6DA - Sıcak Latte (Yan Menü)
    public static readonly Color EspressoMedium = Color.FromArgb(228, 216, 200);     // #E4D8C8 - Yan Menü Hover
    public static readonly Color SidebarActiveBack = Color.FromArgb(99, 151, 120);   // #639778 - Aktif Sekme Adaçayı Yeşili
    public static readonly Color SidebarActiveBorder = Color.FromArgb(80, 128, 99);  // #508063 - Aktif Sekme Kenarlığı
    public static readonly Color SidebarActiveAccent = Color.FromArgb(248, 243, 236);// #F8F3EC - Aktif Sol Gösterge Çubuğu
    public static readonly Color SidebarText = Color.FromArgb(46, 37, 32);           // #2E2520 - Koyu Espresso Metin
    public static readonly Color ChampagneGold = Color.FromArgb(216, 153, 108);      // #D8996C - Sıcak Karamel Vurgu
    public static readonly Color ChampagneGoldHover = Color.FromArgb(196, 132, 88);  // #C48458 - Sıcak Karamel Hover
    public static readonly Color DustyRose = Color.FromArgb(214, 139, 132);          // #D68B84 - Gül Kurusu Vurgu
    public static readonly Color DustyRoseHover = Color.FromArgb(194, 118, 111);     // #C2766F - Gül Kurusu Hover
    public static readonly Color RoastAccent = Color.FromArgb(92, 145, 114);         // #5C9172 - Birincil Eylem Yeşili
    public static readonly Color RoastAccentHover = Color.FromArgb(74, 124, 95);     // #4A7C5F - Birincil Eylem Hover
    public static readonly Color CreamBackground = Color.FromArgb(235, 242, 236);    // #EBF2EC - Pastel Krem Zemin
    public static readonly Color CardSurface = Color.White;                          // #FFFFFF - Kart Yüzeyi
    public static readonly Color CardBorder = Color.FromArgb(214, 199, 184);         // #D6C7B8 - Kart Kenarlığı
    public static readonly Color SoftParchment = Color.FromArgb(239, 230, 218);      // #EFE6DA - İkincil Buton Yüzeyi
    public static readonly Color SoftParchmentHover = Color.FromArgb(228, 216, 200); // #E4D8C8 - İkincil Buton Hover
    public static readonly Color SubtleBorder = CardBorder;                          // #D6C7B8 - İnce Ayırıcı Çizgi
    public static readonly Color GridHeaderBack = Color.FromArgb(230, 217, 200);     // #E6D9C8 - Tablo Başlık Zemini
    public static readonly Color GridLineColor = Color.FromArgb(229, 217, 202);      // #E5D9CA - Tablo Çizgi Rengi
    public static readonly Color TextPrimary = Color.FromArgb(46, 37, 32);           // #2E2520 - Ana Metin Rengi
    public static readonly Color TextSecondary = Color.FromArgb(104, 91, 83);        // #685B53 - İkincil Metin Rengi

    // Anlamsal durum, tablo ve grafik renkleri
    public static readonly Color SuccessText = Color.FromArgb(74, 124, 95);          // #4A7C5F - Başarı / Normal Stok Metni
    public static readonly Color WarningAmber = Color.FromArgb(184, 118, 72);        // #B87648 - Uyarı / Çıkış Rengi
    public static readonly Color DangerRed = Color.FromArgb(201, 106, 98);           // #C96A62 - Silme / Kritik Vurgu
    public static readonly Color DangerRedHover = Color.FromArgb(179, 86, 78);       // #B3564E - Silme Butonu Hover
    public static readonly Color InfoBlue = Color.FromArgb(109, 158, 168);           // #6D9EA8 - Bilgi Vurgusu
    public static readonly Color LowStockRowBack = Color.FromArgb(247, 220, 216);    // #F7DCD8 - Kritik Stok Satır Zemini
    public static readonly Color LowStockAlertText = Color.FromArgb(168, 74, 67);    // #A84A43 - Kritik Stok Uyarı Metni
    public static readonly Color LowStockSelectionBack = Color.FromArgb(240, 198, 192);
    public static readonly Color AlternatingRowTint = Color.FromArgb(251, 247, 242); // #FBF7F2 - Zebra Satır Rengi
    public static readonly Color RowSelectionBack = Color.FromArgb(239, 229, 216);   // #EFE5D8 - Seçili Satır Zemini
    public static readonly Color InputFocusBack = Color.FromArgb(255, 252, 247);     // Aktif Girdi Odak Rengi

    // Kategori dağılım grafiği pastel tonları
    public static readonly Color ChartDustyRose = DustyRose;
    public static readonly Color ChartWarmChampagne = ChampagneGold;
    public static readonly Color ChartPeriwinkle = Color.FromArgb(168, 137, 168);
    public static readonly Color ChartPeachSand = InfoBlue;

    // Tipografi tanımları
    public static readonly Font SubtitleFont = new("Segoe UI Semibold", 11F, FontStyle.Regular);
    public static readonly Font BodyFont = new("Segoe UI", 9.5F, FontStyle.Regular);
    public static readonly Font BodyBoldFont = new("Segoe UI", 9.5F, FontStyle.Bold);
    public static readonly Font InputFont = new("Segoe UI", 10F, FontStyle.Regular);
    public static readonly Font CaptionFont = new("Segoe UI", 8.5F, FontStyle.Regular);
    public static readonly Font NavButtonFont = new("Segoe UI Semibold", 10F, FontStyle.Regular);
    public static readonly Font NavButtonActiveFont = new("Segoe UI", 10F, FontStyle.Bold);

    private const string CardBorderHookTag = "LuxuryCardBorder";

    #endregion

    #region Buton Stilleri

    /// <summary>
    /// Birincil eylem butonlarına (Kaydet, Ekle, Giriş, Dışa Aktar) adaçayı yeşili yuvarlak stil uygular.
    /// </summary>
    public static void StylePrimaryButton(Button button, int cornerRadius = 12) =>
        StyleActionButton(button, Color.White, RoastAccent, RoastAccentHover, Color.FromArgb(62, 106, 80), RoastAccentHover, cornerRadius);

    /// <summary>
    /// Vurgu butonlarına (Güncelle, Hızlı Kısayol, Oluştur) sıcak karamel tonunda yuvarlak stil uygular.
    /// </summary>
    public static void StyleAccentButton(Button button, int cornerRadius = 12) =>
        StyleActionButton(button, Color.White, ChampagneGold, ChampagneGoldHover, Color.FromArgb(178, 115, 73), ChampagneGoldHover, cornerRadius);

    /// <summary>
    /// Yenileme ve ikincil vurgu butonlarına gül kurusu tonunda yuvarlak stil uygular.
    /// </summary>
    public static void StyleRefreshButton(Button button, int cornerRadius = 12) =>
        StyleActionButton(button, Color.White, DustyRose, DustyRoseHover, Color.FromArgb(175, 102, 95), DustyRoseHover, cornerRadius);

    /// <summary>
    /// Nötr ikincil butonlara (Temizle, İptal, Çıkış) yumuşak latte tonunda yuvarlak stil uygular.
    /// </summary>
    public static void StyleSecondaryButton(Button button, int cornerRadius = 12) =>
        StyleActionButton(button, TextPrimary, SoftParchment, SoftParchmentHover, Color.FromArgb(214, 200, 182), CardBorder, cornerRadius);

    /// <summary>
    /// Silme gibi yıkıcı işlemlerin butonlarına mercan kırmızısı uyarı stili uygular.
    /// </summary>
    public static void StyleDangerButton(Button button, int cornerRadius = 12) =>
        StyleActionButton(button, Color.White, DangerRed, DangerRedHover, Color.FromArgb(157, 72, 65), DangerRedHover, cornerRadius);

    // Tüm eylem butonları için ortak tema ve yuvarlak köşe özelliklerini tek noktadan uygular.
    private static void StyleActionButton(
        Button button,
        Color foreColor,
        Color fillColor,
        Color hoverColor,
        Color pressedColor,
        Color borderColor,
        int cornerRadius)
    {
        button.Font = BodyBoldFont;
        button.ForeColor = foreColor;
        button.Cursor = Cursors.Hand;

        if (button is RoundedButton rb)
        {
            rb.CornerRadius = cornerRadius;
            rb.FillColor = fillColor;
            rb.HoverColor = hoverColor;
            rb.PressedColor = pressedColor;
            rb.BorderColor = borderColor;
            rb.ShowShadow = true;
            rb.ShowActiveAccentBar = false;
            return;
        }

        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = borderColor;
        button.FlatAppearance.MouseOverBackColor = hoverColor;
        button.BackColor = fillColor;
    }

    /// <summary>
    /// Yan menü gezinme butonlarını aktif seçime göre vurgulu veya pasif görünümle biçimlendirir.
    /// </summary>
    public static void StyleSidebarButton(Button button, bool isActive)
    {
        button.Font = isActive ? NavButtonActiveFont : NavButtonFont;
        button.ForeColor = isActive ? Color.White : SidebarText;
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.Padding = new Padding(20, 0, 12, 0);
        button.Cursor = Cursors.Hand;

        if (button is RoundedButton rb)
        {
            rb.CornerRadius = 14;
            rb.FillColor = isActive ? SidebarActiveBack : EspressoDark;
            rb.HoverColor = isActive ? Color.FromArgb(88, 138, 108) : EspressoMedium;
            rb.PressedColor = isActive ? SidebarActiveBorder : Color.FromArgb(216, 202, 185);
            rb.BorderColor = isActive ? SidebarActiveBorder : EspressoDark;
            rb.ShowShadow = false;
            rb.VerticalInset = 2;
            rb.ShowActiveAccentBar = true;
            rb.IsActiveNav = isActive;
            rb.ActiveAccentBarColor = SidebarActiveAccent;
            return;
        }

        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = isActive ? SidebarActiveBack : EspressoMedium;
        button.BackColor = isActive ? SidebarActiveBack : EspressoDark;
    }

    #endregion

    #region Panel, Girdi ve Tablo Stilleri

    /// <summary>
    /// Kart panellerine beyaz yüzey, yumuşak kenarlık ve yuvarlatılmış köşe görünümü kazandırır.
    /// </summary>
    public static void StyleCardPanel(Panel panel, int cornerRadius = 14)
    {
        if (panel is RoundedPanel rp)
        {
            rp.CornerRadius = cornerRadius;
            rp.CardBackColor = CardSurface;
            rp.BorderColor = CardBorder;
            rp.ShowShadow = true;
            return;
        }

        panel.BackColor = CardSurface;
        panel.BorderStyle = BorderStyle.None;

        if (panel.Tag as string == CardBorderHookTag)
        {
            panel.Invalidate();
            return;
        }

        panel.Tag = CardBorderHookTag;
        panel.Paint += (_, e) =>
        {
            using var pen = new Pen(CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        };
        panel.Resize += (_, _) => panel.Invalidate();
    }

    /// <summary>
    /// Kapsayıcı içindeki metin, sayı ve seçim alanlarına özyinelemeli olarak odaklanma vurgusu ekler.
    /// </summary>
    public static void ApplyInputFocusFeedback(Control container)
    {
        foreach (Control child in container.Controls)
        {
            if (child is TextBox tb && !tb.ReadOnly)
            {
                tb.BackColor = CardSurface;
                tb.ForeColor = TextPrimary;
                tb.Font = InputFont;
                tb.Enter += (_, _) => tb.BackColor = InputFocusBack;
                tb.Leave += (_, _) => tb.BackColor = CardSurface;
            }
            else if (child is NumericUpDown nud)
            {
                nud.BackColor = CardSurface;
                nud.ForeColor = TextPrimary;
                nud.Font = InputFont;
                nud.Enter += (_, _) => nud.BackColor = InputFocusBack;
                nud.Leave += (_, _) => nud.BackColor = CardSurface;
            }
            else if (child is ComboBox cmb)
            {
                cmb.BackColor = CardSurface;
                cmb.ForeColor = TextPrimary;
                cmb.Font = InputFont;
            }

            if (child.HasChildren)
            {
                ApplyInputFocusFeedback(child);
            }
        }
    }

    /// <summary>
    /// Salt okunur DataGridView tablolarına tema renkleri, satır aralığı ve başlık stilini uygular.
    /// </summary>
    public static void StyleDataGridView(DataGridView grid)
    {
        grid.BackgroundColor = CardSurface;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.EnableHeadersVisualStyles = false;
        grid.GridColor = GridLineColor;

        grid.ColumnHeadersDefaultCellStyle.BackColor = GridHeaderBack;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = TextPrimary;
        grid.ColumnHeadersDefaultCellStyle.Font = BodyBoldFont;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 6, 10, 6);
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        grid.ColumnHeadersHeight = 38;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        grid.DefaultCellStyle.BackColor = CardSurface;
        grid.DefaultCellStyle.ForeColor = TextPrimary;
        grid.DefaultCellStyle.Font = BodyFont;
        grid.DefaultCellStyle.SelectionBackColor = RowSelectionBack;
        grid.DefaultCellStyle.SelectionForeColor = TextPrimary;
        grid.DefaultCellStyle.Padding = new Padding(10, 6, 10, 6);

        grid.AlternatingRowsDefaultCellStyle.BackColor = AlternatingRowTint;
        grid.AlternatingRowsDefaultCellStyle.ForeColor = TextPrimary;
        grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = RowSelectionBack;
        grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextPrimary;

        grid.RowTemplate.Height = 34;
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    /// <summary>
    /// Tekrarlanan sütun tanımlama kodlarını azaltmak için standart DataGridView metin sütunu üretir.
    /// </summary>
    public static DataGridViewTextBoxColumn CreateGridColumn(
        string name,
        string headerText,
        string dataPropertyName,
        int minimumWidth,
        float fillWeight,
        string? format = null,
        CultureInfo? formatProvider = null,
        DataGridViewContentAlignment alignment = DataGridViewContentAlignment.NotSet)
    {
        var column = new DataGridViewTextBoxColumn
        {
            Name = name,
            HeaderText = headerText,
            DataPropertyName = dataPropertyName,
            MinimumWidth = minimumWidth,
            FillWeight = fillWeight
        };

        if (!string.IsNullOrEmpty(format))
        {
            column.DefaultCellStyle.Format = format;
        }

        if (formatProvider is not null)
        {
            column.DefaultCellStyle.FormatProvider = formatProvider;
        }

        if (alignment != DataGridViewContentAlignment.NotSet)
        {
            column.DefaultCellStyle.Alignment = alignment;
        }

        return column;
    }

    /// <summary>
    /// Kritik stok satırını uyarı rengiyle vurgular ve belirtilen stok hücresini kalın kırmızı gösterir.
    /// </summary>
    public static void HighlightLowStockRow(
        DataGridView grid,
        DataGridViewCellFormattingEventArgs e,
        string stockColumnName)
    {
        e.CellStyle ??= new DataGridViewCellStyle();
        e.CellStyle.BackColor = LowStockRowBack;
        e.CellStyle.SelectionBackColor = LowStockSelectionBack;

        if (grid.Columns[e.ColumnIndex].Name == stockColumnName)
        {
            e.CellStyle.ForeColor = LowStockAlertText;
            e.CellStyle.Font = BodyBoldFont;
        }
    }

    #endregion
}
