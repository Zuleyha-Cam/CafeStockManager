using System.Drawing.Drawing2D;
using System.Globalization;
using CafeStockManager.Models;
using CafeStockManager.Services;
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

/// <summary>
/// Interactive Dashboard module displaying live KPI cards, quick action shortcuts,
/// highlighted critical stock alerts, and a custom-rendered category inventory distribution bar chart.
/// </summary>
public partial class DashboardUserControl : UserControl
{
    private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");
    private readonly DashboardService _dashboardService;

    /// <summary>
    /// Raised when the user clicks a quick-action shortcut button to switch modules.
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

    private void ApplyTheme()
    {
        ThemeHelper.StyleRefreshButton(btnRefresh);
        ThemeHelper.StyleAccentButton(btnQuickNewProduct);
        ThemeHelper.StyleAccentButton(btnQuickStockMovement);

        ThemeHelper.StyleCardPanel(pnlCardProducts);
        ThemeHelper.StyleCardPanel(pnlCardLowStock);
        ThemeHelper.StyleCardPanel(pnlCardValue);
        ThemeHelper.StyleCardPanel(pnlCardTransactions);
        ThemeHelper.StyleCardPanel(grpLowStock);
        ThemeHelper.StyleCardPanel(grpCategoryChart);
    }

    private void ConfigureGridColumns()
    {
        ThemeHelper.StyleDataGridView(dgvLowStock);
        dgvLowStock.AutoGenerateColumns = false;
        dgvLowStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvLowStock.Columns.Clear();

        dgvLowStock.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colSku",
            HeaderText = "SKU",
            DataPropertyName = nameof(Product.SKU),
            MinimumWidth = 68,
            FillWeight = 72
        });

        dgvLowStock.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colName",
            HeaderText = "Ürün Adı",
            DataPropertyName = nameof(Product.Name),
            MinimumWidth = 125,
            FillWeight = 155
        });

        dgvLowStock.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colCategory",
            HeaderText = "Kategori",
            DataPropertyName = nameof(Product.CategoryName),
            MinimumWidth = 110,
            FillWeight = 120
        });

        var colCurrent = new DataGridViewTextBoxColumn
        {
            Name = "colCurrentStock",
            HeaderText = "Mevcut",
            DataPropertyName = nameof(Product.CurrentStock),
            MinimumWidth = 68,
            FillWeight = 62
        };
        colCurrent.DefaultCellStyle.Format = "N2";
        colCurrent.DefaultCellStyle.FormatProvider = TrCulture;
        colCurrent.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dgvLowStock.Columns.Add(colCurrent);

        var colMin = new DataGridViewTextBoxColumn
        {
            Name = "colMinStock",
            HeaderText = "Min.",
            DataPropertyName = nameof(Product.MinStockLevel),
            MinimumWidth = 54,
            FillWeight = 52
        };
        colMin.DefaultCellStyle.Format = "N2";
        colMin.DefaultCellStyle.FormatProvider = TrCulture;
        colMin.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dgvLowStock.Columns.Add(colMin);

        dgvLowStock.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colUnit",
            HeaderText = "Birim",
            DataPropertyName = nameof(Product.Unit),
            MinimumWidth = 56,
            FillWeight = 54
        });
    }

    /// <summary>
    /// Refreshes all Dashboard KPI cards, low-stock table rows, and category bar chart from cafestock_db.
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

    private void btnRefresh_Click(object? sender, EventArgs e)
    {
        LoadDashboardData();
    }

    private void btnQuickNewProduct_Click(object? sender, EventArgs e)
    {
        QuickNavigateRequested?.Invoke(AppModule.Products);
    }

    private void btnQuickStockMovement_Click(object? sender, EventArgs e)
    {
        QuickNavigateRequested?.Invoke(AppModule.StockTransactions);
    }

    private void dgvLowStock_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvLowStock.Rows.Count)
        {
            return;
        }

        if (dgvLowStock.Rows[e.RowIndex].DataBoundItem is not Product)
        {
            return;
        }

        e.CellStyle ??= new DataGridViewCellStyle();
        e.CellStyle.BackColor = ThemeHelper.LowStockRowBack;
        e.CellStyle.SelectionBackColor = ThemeHelper.LowStockSelectionBack;

        if (dgvLowStock.Columns[e.ColumnIndex].Name == "colCurrentStock")
        {
            e.CellStyle.ForeColor = ThemeHelper.LowStockAlertText;
            e.CellStyle.Font = ThemeHelper.BodyBoldFont;
        }
    }
}

/// <summary>
/// Double-buffered custom chart panel rendering proportional rounded horizontal category stock value bars.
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

        int paddingX = 6;
        int topOffset = 6;
        int footerHeight = 28;
        int availableHeight = Math.Max(120, ClientSize.Height - topOffset - footerHeight);
        int rowHeight = Math.Min(64, Math.Max(46, availableHeight / _items.Count));
        int barWidth = Math.Max(80, ClientSize.Width - (paddingX * 2));
        decimal maxValue = Math.Max(1m, _items.Max(i => i.TotalInventoryValue));

        using var trackBrush = new SolidBrush(ThemeHelper.SoftParchment);

        for (int i = 0; i < _items.Count; i++)
        {
            CategoryStockSummary item = _items[i];
            int y = topOffset + (i * rowHeight);
            if (y + 38 > ClientSize.Height - footerHeight)
            {
                break;
            }

            string leftLabel = $"{item.CategoryName} ({item.ProductCount} ürün)";
            decimal pct = _totalValue > 0 ? (item.TotalInventoryValue / _totalValue) * 100m : 0m;
            string rightLabel = $"{item.TotalInventoryValue.ToString("C0", TrCulture)} ({pct:F0}%)";

            var leftRect = new Rectangle(paddingX, y, barWidth - 115, 20);
            var rightRect = new Rectangle(paddingX + barWidth - 115, y, 115, 20);

            TextRenderer.DrawText(
                g,
                leftLabel,
                ThemeHelper.BodyBoldFont,
                leftRect,
                ThemeHelper.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter);

            TextRenderer.DrawText(
                g,
                rightLabel,
                ThemeHelper.CaptionFont,
                rightRect,
                ThemeHelper.TextSecondary,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

            var trackRect = new Rectangle(paddingX, y + 23, barWidth, 14);
            using GraphicsPath trackPath = RoundedButton.CreateRoundedPath(trackRect, 7);
            g.FillPath(trackBrush, trackPath);

            float ratio = (float)(item.TotalInventoryValue / maxValue);
            int fillWidth = item.TotalInventoryValue > 0
                ? Math.Max(14, (int)Math.Round(barWidth * ratio))
                : 0;

            if (fillWidth > 0)
            {
                Color barColor = BarPalette[i % BarPalette.Length];
                using var barBrush = new SolidBrush(barColor);
                var fillRect = new Rectangle(paddingX, y + 23, fillWidth, 14);
                using GraphicsPath fillPath = RoundedButton.CreateRoundedPath(fillRect, 7);
                g.FillPath(barBrush, fillPath);
            }
        }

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
