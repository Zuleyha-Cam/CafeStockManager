using System.Drawing.Drawing2D;
using System.Globalization;
using CafeStockManager.Models;
using CafeStockManager.Services;
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

/// <summary>
/// Canlı KPI kartlarını, hızlı erişim kısayollarını, kritik stok uyarı tablosunu
/// ve özel çizimli kategori envanter dağılım grafiğini sunan etkileşimli Dashboard modülüdür.
/// </summary>
public partial class DashboardUserControl : UserControl
{
    private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");
    private readonly DashboardService _dashboardService;

    /// <summary>
    /// Kullanıcı hızlı erişim butonlarından birine tıkladığında ilgili modüle geçiş talebini tetikler.
    /// </summary>
    public event Action<AppModule>? QuickNavigateRequested;

    public DashboardUserControl() : this(new DashboardService())
    {
    }

    public DashboardUserControl(DashboardService dashboardService)
    {
        _dashboardService = dashboardService ?? throw new ArgumentNullException(nameof(dashboardService));
        InitializeComponent();
        ApplyTheme();
        ConfigureGridColumns();
        LoadDashboardData();
    }

    #region Tema ve Tablo Yapılandırması

    private void ApplyTheme()
    {
        ThemeHelper.StyleRefreshButton(btnRefresh);
        ThemeHelper.StyleAccentButton(btnQuickNewProduct);
        ThemeHelper.StyleAccentButton(btnQuickStockMovement);

        ThemeHelper.StyleCardPanel(pnlCardProducts);
        pnlCardProducts.TopAccentColor = ThemeHelper.RoastAccent;
        ThemeHelper.StyleCardPanel(pnlCardLowStock);
        pnlCardLowStock.TopAccentColor = ThemeHelper.DangerRed;
        ThemeHelper.StyleCardPanel(pnlCardValue);
        pnlCardValue.TopAccentColor = ThemeHelper.ChampagneGold;
        ThemeHelper.StyleCardPanel(pnlCardTransactions);
        pnlCardTransactions.TopAccentColor = ThemeHelper.InfoBlue;
        ThemeHelper.StyleCardPanel(grpLowStock);
        ThemeHelper.StyleCardPanel(grpCategoryChart);
    }

    // Kritik stok DataGridView sütunlarını modele bağlar ve sayısal hizalama/biçimlendirme ayarlarını tanımlar.
    private void ConfigureGridColumns()
    {
        ThemeHelper.StyleDataGridView(dgvLowStock);
        dgvLowStock.AutoGenerateColumns = false;
        dgvLowStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvLowStock.Columns.Clear();

        dgvLowStock.Columns.AddRange(
            ThemeHelper.CreateGridColumn("colSku", "SKU", nameof(Product.SKU), 68, 72),
            ThemeHelper.CreateGridColumn("colName", "Ürün Adı", nameof(Product.Name), 125, 155),
            ThemeHelper.CreateGridColumn("colCategory", "Kategori", nameof(Product.CategoryName), 110, 120),
            ThemeHelper.CreateGridColumn("colCurrentStock", "Mevcut", nameof(Product.CurrentStock), 68, 62, "N2", TrCulture, DataGridViewContentAlignment.MiddleRight),
            ThemeHelper.CreateGridColumn("colMinStock", "Min.", nameof(Product.MinStockLevel), 54, 52, "N2", TrCulture, DataGridViewContentAlignment.MiddleRight),
            ThemeHelper.CreateGridColumn("colUnit", "Birim", nameof(Product.Unit), 56, 54)
        );
    }

    #endregion

    #region Veri Yükleme ve Olaylar

    /// <summary>
    /// Veritabanından çekilen özet verilerle tüm KPI kartlarını, kritik stok tablosunu ve kategori grafiğini yeniler.
    /// </summary>
    public void LoadDashboardData()
    {
        try
        {
            DashboardSummary summary = _dashboardService.GetDashboardSummary();

            lblValueProducts.Text = summary.TotalProductsCount.ToString(TrCulture);
            lblValueLowStock.Text = summary.LowStockProductsCount.ToString(TrCulture);
            lblValueInventory.Text = summary.TotalInventoryValue.ToString("C2", TrCulture);
            lblValueTransactions.Text = summary.TotalTransactionsCount.ToString(TrCulture);
            lblSubTransactions.Text = $"Bugün: {summary.TodayTransactionsCount} işlem";

            bool hasLowStock = summary.LowStockProductsCount > 0;
            pnlCardLowStock.TopAccentColor = hasLowStock ? ThemeHelper.DangerRed : ThemeHelper.RoastAccent;
            lblValueLowStock.ForeColor = hasLowStock ? ThemeHelper.LowStockAlertText : ThemeHelper.SuccessText;

            dgvLowStock.DataSource = null;
            dgvLowStock.DataSource = summary.LowStockProducts;
            dgvLowStock.Visible = hasLowStock;
            lblNoLowStock.Visible = !hasLowStock;

            lblLowStockInfo.Text = hasLowStock
                ? $"{summary.LowStockProductsCount} ürün minimum stok seviyesinde veya altında"
                : "Tüm ürünlerin stok seviyeleri normal";

            pnlCategoryChart.SetData(summary.CategorySummaries, summary.TotalInventoryValue);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Dashboard verileri yenilenirken hata oluştu:\n{ex.Message}",
                "CafeStockManager - Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // Yenile butonuna basıldığında Dashboard metriklerini güncel veritabanı durumuyla tazeler.
    private void btnRefresh_Click(object? sender, EventArgs e)
    {
        LoadDashboardData();
    }

    // Ürün yönetimi modülüne hızlı geçiş sağlar.
    private void btnQuickNewProduct_Click(object? sender, EventArgs e)
    {
        QuickNavigateRequested?.Invoke(AppModule.Products);
    }

    // Stok hareketi (giriş/çıkış/fire) modülüne hızlı geçiş sağlar.
    private void btnQuickStockMovement_Click(object? sender, EventArgs e)
    {
        QuickNavigateRequested?.Invoke(AppModule.StockTransactions);
    }

    // Kritik stok tablosundaki tüm satırları uyarı rengiyle vurgular, mevcut stok hücresini kalın gösterir.
    private void dgvLowStock_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvLowStock.Rows.Count)
        {
            return;
        }

        if (dgvLowStock.Rows[e.RowIndex].DataBoundItem is Product)
        {
            ThemeHelper.HighlightLowStockRow(dgvLowStock, e, "colCurrentStock");
        }
    }

    #endregion
}

/// <summary>
/// Kategori bazlı envanter değer dağılımını yuvarlatılmış yatay çubuk grafik olarak çizen çift arabellekli özel paneldir.
/// </summary>
internal sealed class CategoryDistributionPanel : Panel
{
    private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");
    private static readonly Color[] BarPalette =
    [
        ThemeHelper.RoastAccent,
        ThemeHelper.ChartDustyRose,
        ThemeHelper.ChartWarmChampagne,
        ThemeHelper.ChartPeriwinkle,
        ThemeHelper.ChartPeachSand
    ];

    private IReadOnlyList<CategoryStockSummary> _items = Array.Empty<CategoryStockSummary>();
    private decimal _totalValue;

    public CategoryDistributionPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    public void SetData(IReadOnlyList<CategoryStockSummary> items, decimal totalValue)
    {
        _items = items ?? Array.Empty<CategoryStockSummary>();
        _totalValue = totalValue;
        Invalidate();
    }

    // Her kategorinin toplam envanter değeri içindeki payını oranlayarak yatay çubukları GDI+ ile çizer.
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(ThemeHelper.CardSurface);

        if (_items.Count == 0)
        {
            TextRenderer.DrawText(
                g,
                "Gösterilecek kategori verisi bulunamadı.",
                ThemeHelper.BodyFont,
                ClientRectangle,
                ThemeHelper.TextSecondary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        const int paddingX = 6;
        const int topOffset = 6;
        const int footerHeight = 28;

        int availableHeight = Math.Max(120, ClientSize.Height - topOffset - footerHeight);
        int rowHeight = Math.Min(64, Math.Max(46, availableHeight / _items.Count));
        int barWidth = Math.Max(80, ClientSize.Width - (paddingX * 2));
        decimal maxValue = Math.Max(1m, _items.Max(i => i.TotalInventoryValue));

        using var trackBrush = new SolidBrush(ThemeHelper.SoftParchment);

        for (int i = 0; i < _items.Count; i++)
        {
            int y = topOffset + (i * rowHeight);
            if (y + 38 > ClientSize.Height - footerHeight)
            {
                break;
            }

            DrawCategoryBar(g, _items[i], i, paddingX, y, barWidth, maxValue, trackBrush);
        }

        DrawFooter(g, paddingX, barWidth, footerHeight);
    }

    private void DrawCategoryBar(
        Graphics g,
        CategoryStockSummary item,
        int index,
        int paddingX,
        int y,
        int barWidth,
        decimal maxValue,
        Brush trackBrush)
    {
        string leftLabel = $"{item.CategoryName} ({item.ProductCount} ürün)";
        decimal pct = _totalValue > 0 ? (item.TotalInventoryValue / _totalValue) * 100m : 0m;
        string rightLabel = $"{item.TotalInventoryValue.ToString("C0", TrCulture)} ({pct:F0}%)";

        TextRenderer.DrawText(
            g,
            leftLabel,
            ThemeHelper.BodyBoldFont,
            new Rectangle(paddingX, y, barWidth - 115, 20),
            ThemeHelper.TextPrimary,
            TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter);

        TextRenderer.DrawText(
            g,
            rightLabel,
            ThemeHelper.CaptionFont,
            new Rectangle(paddingX + barWidth - 115, y, 115, 20),
            ThemeHelper.TextSecondary,
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

        var trackRect = new Rectangle(paddingX, y + 23, barWidth, 14);
        using GraphicsPath trackPath = RoundedButton.CreateRoundedPath(trackRect, 7);
        g.FillPath(trackBrush, trackPath);

        float ratio = (float)(item.TotalInventoryValue / maxValue);
        int fillWidth = item.TotalInventoryValue > 0
            ? Math.Max(14, (int)Math.Round(barWidth * ratio))
            : 0;

        if (fillWidth <= 0)
        {
            return;
        }

        Color barColor = BarPalette[index % BarPalette.Length];
        using var barBrush = new SolidBrush(barColor);
        var fillRect = new Rectangle(paddingX, y + 23, fillWidth, 14);
        using GraphicsPath fillPath = RoundedButton.CreateRoundedPath(fillRect, 7);
        g.FillPath(barBrush, fillPath);
    }

    private void DrawFooter(Graphics g, int paddingX, int barWidth, int footerHeight)
    {
        var footerRect = new Rectangle(paddingX, ClientSize.Height - footerHeight, barWidth, footerHeight - 4);
        using var dividerPen = new Pen(ThemeHelper.GridLineColor, 1);
        g.DrawLine(dividerPen, paddingX, footerRect.Top, paddingX + barWidth, footerRect.Top);

        TextRenderer.DrawText(
            g,
            $"Toplam {_items.Count} kategori • Tahmini Değer: {_totalValue.ToString("C2", TrCulture)}",
            ThemeHelper.CaptionFont,
            footerRect,
            ThemeHelper.TextSecondary,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
    }
}
