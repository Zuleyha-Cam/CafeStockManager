#nullable enable
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

partial class DashboardUserControl
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel tlpRoot = null!;
    private Panel pnlQuickActions = null!;
    private Label lblOverviewSubtitle = null!;
    private FlowLayoutPanel flpQuickActions = null!;
    private Label lblQuickActions = null!;
    private RoundedButton btnQuickNewProduct = null!;
    private RoundedButton btnQuickStockMovement = null!;
    private TableLayoutPanel tlpKpiRow = null!;
    private TableLayoutPanel tlpBodyRow = null!;

    // KPI Card 1: Total Products
    private RoundedPanel pnlCardProducts = null!;
    private Label lblTitleProducts = null!;
    private Label lblValueProducts = null!;
    private Label lblSubProducts = null!;

    // KPI Card 2: Low Stock
    private RoundedPanel pnlCardLowStock = null!;
    private Label lblTitleLowStock = null!;
    private Label lblValueLowStock = null!;
    private Label lblSubLowStock = null!;

    // KPI Card 3: Total Inventory Value
    private RoundedPanel pnlCardValue = null!;
    private Label lblTitleValue = null!;
    private Label lblValueInventory = null!;
    private Label lblSubValue = null!;

    // KPI Card 4: Transactions
    private RoundedPanel pnlCardTransactions = null!;
    private Label lblTitleTransactions = null!;
    private Label lblValueTransactions = null!;
    private Label lblSubTransactions = null!;

    // Left panel: Low Stock DataGridView
    private RoundedPanel grpLowStock = null!;
    private Panel pnlLowStockTop = null!;
    private Label lblLowStockInfo = null!;
    private RoundedButton btnRefresh = null!;
    private DataGridView dgvLowStock = null!;
    private Label lblNoLowStock = null!;

    // Right panel: Category Distribution Chart
    private RoundedPanel grpCategoryChart = null!;
    private CategoryDistributionPanel pnlCategoryChart = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        tlpRoot = new TableLayoutPanel();
        pnlQuickActions = new Panel();
        lblOverviewSubtitle = new Label();
        flpQuickActions = new FlowLayoutPanel();
        lblQuickActions = new Label();
        btnQuickNewProduct = new RoundedButton();
        btnQuickStockMovement = new RoundedButton();
        tlpKpiRow = new TableLayoutPanel();
        pnlCardProducts = new RoundedPanel();
        lblSubProducts = new Label();
        lblValueProducts = new Label();
        lblTitleProducts = new Label();
        pnlCardLowStock = new RoundedPanel();
        lblSubLowStock = new Label();
        lblValueLowStock = new Label();
        lblTitleLowStock = new Label();
        pnlCardValue = new RoundedPanel();
        lblSubValue = new Label();
        lblValueInventory = new Label();
        lblTitleValue = new Label();
        pnlCardTransactions = new RoundedPanel();
        lblSubTransactions = new Label();
        lblValueTransactions = new Label();
        lblTitleTransactions = new Label();
        tlpBodyRow = new TableLayoutPanel();
        grpLowStock = new RoundedPanel();
        lblNoLowStock = new Label();
        dgvLowStock = new DataGridView();
        pnlLowStockTop = new Panel();
        btnRefresh = new RoundedButton();
        lblLowStockInfo = new Label();
        grpCategoryChart = new RoundedPanel();
        pnlCategoryChart = new CategoryDistributionPanel();
        tlpRoot.SuspendLayout();
        pnlQuickActions.SuspendLayout();
        flpQuickActions.SuspendLayout();
        tlpKpiRow.SuspendLayout();
        pnlCardProducts.SuspendLayout();
        pnlCardLowStock.SuspendLayout();
        pnlCardValue.SuspendLayout();
        pnlCardTransactions.SuspendLayout();
        tlpBodyRow.SuspendLayout();
        grpLowStock.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLowStock).BeginInit();
        pnlLowStockTop.SuspendLayout();
        grpCategoryChart.SuspendLayout();
        SuspendLayout();
        // 
        // tlpRoot
        // 
        tlpRoot.BackColor = ThemeHelper.CreamBackground;
        tlpRoot.ColumnCount = 1;
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpRoot.Controls.Add(pnlQuickActions, 0, 0);
        tlpRoot.Controls.Add(tlpKpiRow, 0, 1);
        tlpRoot.Controls.Add(tlpBodyRow, 0, 2);
        tlpRoot.Dock = DockStyle.Fill;
        tlpRoot.Location = new Point(0, 0);
        tlpRoot.Name = "tlpRoot";
        tlpRoot.Padding = new Padding(20, 14, 20, 20);
        tlpRoot.RowCount = 3;
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 134F));
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpRoot.Size = new Size(920, 620);
        tlpRoot.TabIndex = 0;
        // 
        // pnlQuickActions
        // 
        pnlQuickActions.BackColor = ThemeHelper.CreamBackground;
        pnlQuickActions.Controls.Add(flpQuickActions);
        pnlQuickActions.Controls.Add(lblOverviewSubtitle);
        pnlQuickActions.Dock = DockStyle.Fill;
        pnlQuickActions.Location = new Point(20, 14);
        pnlQuickActions.Margin = new Padding(0, 0, 0, 8);
        pnlQuickActions.Name = "pnlQuickActions";
        pnlQuickActions.Size = new Size(880, 40);
        pnlQuickActions.TabIndex = 0;
        // 
        // lblOverviewSubtitle
        // 
        lblOverviewSubtitle.AutoSize = true;
        lblOverviewSubtitle.Font = ThemeHelper.BodyFont;
        lblOverviewSubtitle.ForeColor = ThemeHelper.TextSecondary;
        lblOverviewSubtitle.Location = new Point(0, 11);
        lblOverviewSubtitle.Name = "lblOverviewSubtitle";
        lblOverviewSubtitle.Size = new Size(288, 17);
        lblOverviewSubtitle.TabIndex = 0;
        lblOverviewSubtitle.Text = "Günlük kafe envanter özeti ve kritik stok durumu";
        // 
        // flpQuickActions
        // 
        flpQuickActions.AutoSize = true;
        flpQuickActions.Controls.Add(lblQuickActions);
        flpQuickActions.Controls.Add(btnQuickNewProduct);
        flpQuickActions.Controls.Add(btnQuickStockMovement);
        flpQuickActions.Dock = DockStyle.Right;
        flpQuickActions.Location = new Point(464, 0);
        flpQuickActions.Name = "flpQuickActions";
        flpQuickActions.Size = new Size(416, 40);
        flpQuickActions.TabIndex = 1;
        flpQuickActions.WrapContents = false;
        // 
        // lblQuickActions
        // 
        lblQuickActions.AutoSize = true;
        lblQuickActions.Font = ThemeHelper.CaptionFont;
        lblQuickActions.ForeColor = ThemeHelper.TextSecondary;
        lblQuickActions.Margin = new Padding(0, 11, 10, 0);
        lblQuickActions.Name = "lblQuickActions";
        lblQuickActions.Size = new Size(82, 15);
        lblQuickActions.TabIndex = 0;
        lblQuickActions.Text = "Hızlı İşlemler:";
        // 
        // btnQuickNewProduct
        // 
        btnQuickNewProduct.Location = new Point(92, 2);
        btnQuickNewProduct.Margin = new Padding(0, 2, 10, 0);
        btnQuickNewProduct.Name = "btnQuickNewProduct";
        btnQuickNewProduct.Size = new Size(128, 34);
        btnQuickNewProduct.TabIndex = 1;
        btnQuickNewProduct.Text = "+ Yeni Ürün";
        btnQuickNewProduct.Click += btnQuickNewProduct_Click;
        // 
        // btnQuickStockMovement
        // 
        btnQuickStockMovement.Location = new Point(230, 2);
        btnQuickStockMovement.Margin = new Padding(0, 2, 0, 0);
        btnQuickStockMovement.Name = "btnQuickStockMovement";
        btnQuickStockMovement.Size = new Size(168, 34);
        btnQuickStockMovement.TabIndex = 2;
        btnQuickStockMovement.Text = "⇄ Stok Hareketi Gir";
        btnQuickStockMovement.Click += btnQuickStockMovement_Click;
        // 
        // tlpKpiRow
        // 
        tlpKpiRow.ColumnCount = 4;
        tlpKpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpiRow.Controls.Add(pnlCardProducts, 0, 0);
        tlpKpiRow.Controls.Add(pnlCardLowStock, 1, 0);
        tlpKpiRow.Controls.Add(pnlCardValue, 2, 0);
        tlpKpiRow.Controls.Add(pnlCardTransactions, 3, 0);
        tlpKpiRow.Dock = DockStyle.Fill;
        tlpKpiRow.Location = new Point(20, 62);
        tlpKpiRow.Margin = new Padding(0, 0, 0, 16);
        tlpKpiRow.Name = "tlpKpiRow";
        tlpKpiRow.RowCount = 1;
        tlpKpiRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpKpiRow.Size = new Size(880, 118);
        tlpKpiRow.TabIndex = 1;
        // 
        // pnlCardProducts
        // 
        pnlCardProducts.CornerRadius = 14;
        pnlCardProducts.TopAccentColor = ThemeHelper.RoastAccent;
        pnlCardProducts.Controls.Add(lblSubProducts);
        pnlCardProducts.Controls.Add(lblValueProducts);
        pnlCardProducts.Controls.Add(lblTitleProducts);
        pnlCardProducts.Dock = DockStyle.Fill;
        pnlCardProducts.Location = new Point(0, 0);
        pnlCardProducts.Margin = new Padding(0, 0, 14, 0);
        pnlCardProducts.Name = "pnlCardProducts";
        pnlCardProducts.Size = new Size(206, 118);
        pnlCardProducts.TabIndex = 0;
        // 
        // lblTitleProducts
        // 
        lblTitleProducts.AutoSize = true;
        lblTitleProducts.Font = ThemeHelper.BodyBoldFont;
        lblTitleProducts.ForeColor = ThemeHelper.TextSecondary;
        lblTitleProducts.Location = new Point(16, 16);
        lblTitleProducts.Name = "lblTitleProducts";
        lblTitleProducts.Size = new Size(92, 17);
        lblTitleProducts.TabIndex = 1;
        lblTitleProducts.Text = "Toplam Ürün";
        // 
        // lblValueProducts
        // 
        lblValueProducts.AutoSize = true;
        lblValueProducts.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        lblValueProducts.ForeColor = ThemeHelper.TextPrimary;
        lblValueProducts.Location = new Point(14, 40);
        lblValueProducts.Name = "lblValueProducts";
        lblValueProducts.Size = new Size(34, 38);
        lblValueProducts.TabIndex = 2;
        lblValueProducts.Text = "0";
        // 
        // lblSubProducts
        // 
        lblSubProducts.AutoSize = true;
        lblSubProducts.Font = ThemeHelper.CaptionFont;
        lblSubProducts.ForeColor = ThemeHelper.TextSecondary;
        lblSubProducts.Location = new Point(16, 86);
        lblSubProducts.Name = "lblSubProducts";
        lblSubProducts.Size = new Size(106, 15);
        lblSubProducts.TabIndex = 3;
        lblSubProducts.Text = "Aktif envanter kalemi";
        // 
        // pnlCardLowStock
        // 
        pnlCardLowStock.CornerRadius = 14;
        pnlCardLowStock.TopAccentColor = ThemeHelper.DangerRed;
        pnlCardLowStock.Controls.Add(lblSubLowStock);
        pnlCardLowStock.Controls.Add(lblValueLowStock);
        pnlCardLowStock.Controls.Add(lblTitleLowStock);
        pnlCardLowStock.Dock = DockStyle.Fill;
        pnlCardLowStock.Location = new Point(220, 0);
        pnlCardLowStock.Margin = new Padding(0, 0, 14, 0);
        pnlCardLowStock.Name = "pnlCardLowStock";
        pnlCardLowStock.Size = new Size(206, 118);
        pnlCardLowStock.TabIndex = 1;
        // 
        // lblTitleLowStock
        // 
        lblTitleLowStock.AutoSize = true;
        lblTitleLowStock.Font = ThemeHelper.BodyBoldFont;
        lblTitleLowStock.ForeColor = ThemeHelper.TextSecondary;
        lblTitleLowStock.Location = new Point(16, 16);
        lblTitleLowStock.Name = "lblTitleLowStock";
        lblTitleLowStock.Size = new Size(127, 17);
        lblTitleLowStock.TabIndex = 1;
        lblTitleLowStock.Text = "Kritik Stok Uyarısı";
        // 
        // lblValueLowStock
        // 
        lblValueLowStock.AutoSize = true;
        lblValueLowStock.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        lblValueLowStock.ForeColor = ThemeHelper.LowStockAlertText;
        lblValueLowStock.Location = new Point(14, 40);
        lblValueLowStock.Name = "lblValueLowStock";
        lblValueLowStock.Size = new Size(34, 38);
        lblValueLowStock.TabIndex = 2;
        lblValueLowStock.Text = "0";
        // 
        // lblSubLowStock
        // 
        lblSubLowStock.AutoSize = true;
        lblSubLowStock.Font = ThemeHelper.CaptionFont;
        lblSubLowStock.ForeColor = ThemeHelper.TextSecondary;
        lblSubLowStock.Location = new Point(16, 86);
        lblSubLowStock.Name = "lblSubLowStock";
        lblSubLowStock.Size = new Size(141, 15);
        lblSubLowStock.TabIndex = 3;
        lblSubLowStock.Text = "Min. stok seviyesi altı/eşit";
        // 
        // pnlCardValue
        // 
        pnlCardValue.CornerRadius = 14;
        pnlCardValue.TopAccentColor = ThemeHelper.ChampagneGold;
        pnlCardValue.Controls.Add(lblSubValue);
        pnlCardValue.Controls.Add(lblValueInventory);
        pnlCardValue.Controls.Add(lblTitleValue);
        pnlCardValue.Dock = DockStyle.Fill;
        pnlCardValue.Location = new Point(440, 0);
        pnlCardValue.Margin = new Padding(0, 0, 14, 0);
        pnlCardValue.Name = "pnlCardValue";
        pnlCardValue.Size = new Size(206, 118);
        pnlCardValue.TabIndex = 2;
        // 
        // lblTitleValue
        // 
        lblTitleValue.AutoSize = true;
        lblTitleValue.Font = ThemeHelper.BodyBoldFont;
        lblTitleValue.ForeColor = ThemeHelper.TextSecondary;
        lblTitleValue.Location = new Point(16, 16);
        lblTitleValue.Name = "lblTitleValue";
        lblTitleValue.Size = new Size(125, 17);
        lblTitleValue.TabIndex = 1;
        lblTitleValue.Text = "Toplam Stok Değeri";
        // 
        // lblValueInventory
        // 
        lblValueInventory.AutoSize = true;
        lblValueInventory.Font = new Font("Segoe UI", 17.5F, FontStyle.Bold);
        lblValueInventory.ForeColor = ThemeHelper.TextPrimary;
        lblValueInventory.Location = new Point(14, 43);
        lblValueInventory.Name = "lblValueInventory";
        lblValueInventory.Size = new Size(88, 32);
        lblValueInventory.TabIndex = 2;
        lblValueInventory.Text = "₺0,00";
        // 
        // lblSubValue
        // 
        lblSubValue.AutoSize = true;
        lblSubValue.Font = ThemeHelper.CaptionFont;
        lblSubValue.ForeColor = ThemeHelper.TextSecondary;
        lblSubValue.Location = new Point(16, 86);
        lblSubValue.Name = "lblSubValue";
        lblSubValue.Size = new Size(141, 15);
        lblSubValue.TabIndex = 3;
        lblSubValue.Text = "Tahmini envanter maliyeti";
        // 
        // pnlCardTransactions
        // 
        pnlCardTransactions.CornerRadius = 14;
        pnlCardTransactions.TopAccentColor = ThemeHelper.InfoBlue;
        pnlCardTransactions.Controls.Add(lblSubTransactions);
        pnlCardTransactions.Controls.Add(lblValueTransactions);
        pnlCardTransactions.Controls.Add(lblTitleTransactions);
        pnlCardTransactions.Dock = DockStyle.Fill;
        pnlCardTransactions.Location = new Point(660, 0);
        pnlCardTransactions.Margin = new Padding(0);
        pnlCardTransactions.Name = "pnlCardTransactions";
        pnlCardTransactions.Size = new Size(220, 118);
        pnlCardTransactions.TabIndex = 3;
        // 
        // lblTitleTransactions
        // 
        lblTitleTransactions.AutoSize = true;
        lblTitleTransactions.Font = ThemeHelper.BodyBoldFont;
        lblTitleTransactions.ForeColor = ThemeHelper.TextSecondary;
        lblTitleTransactions.Location = new Point(16, 16);
        lblTitleTransactions.Name = "lblTitleTransactions";
        lblTitleTransactions.Size = new Size(110, 17);
        lblTitleTransactions.TabIndex = 1;
        lblTitleTransactions.Text = "Stok Hareketleri";
        // 
        // lblValueTransactions
        // 
        lblValueTransactions.AutoSize = true;
        lblValueTransactions.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        lblValueTransactions.ForeColor = ThemeHelper.TextPrimary;
        lblValueTransactions.Location = new Point(14, 40);
        lblValueTransactions.Name = "lblValueTransactions";
        lblValueTransactions.Size = new Size(34, 38);
        lblValueTransactions.TabIndex = 2;
        lblValueTransactions.Text = "0";
        // 
        // lblSubTransactions
        // 
        lblSubTransactions.AutoSize = true;
        lblSubTransactions.Font = ThemeHelper.CaptionFont;
        lblSubTransactions.ForeColor = ThemeHelper.TextSecondary;
        lblSubTransactions.Location = new Point(16, 86);
        lblSubTransactions.Name = "lblSubTransactions";
        lblSubTransactions.Size = new Size(92, 15);
        lblSubTransactions.TabIndex = 3;
        lblSubTransactions.Text = "Bugün: 0 işlem";
        // 
        // tlpBodyRow
        // 
        tlpBodyRow.ColumnCount = 2;
        tlpBodyRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
        tlpBodyRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
        tlpBodyRow.Controls.Add(grpLowStock, 0, 0);
        tlpBodyRow.Controls.Add(grpCategoryChart, 1, 0);
        tlpBodyRow.Dock = DockStyle.Fill;
        tlpBodyRow.Location = new Point(20, 196);
        tlpBodyRow.Margin = new Padding(0);
        tlpBodyRow.Name = "tlpBodyRow";
        tlpBodyRow.RowCount = 1;
        tlpBodyRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpBodyRow.Size = new Size(880, 404);
        tlpBodyRow.TabIndex = 2;
        // 
        // grpLowStock
        // 
        grpLowStock.CornerRadius = 14;
        grpLowStock.Controls.Add(lblNoLowStock);
        grpLowStock.Controls.Add(dgvLowStock);
        grpLowStock.Controls.Add(pnlLowStockTop);
        grpLowStock.Dock = DockStyle.Fill;
        grpLowStock.Location = new Point(0, 0);
        grpLowStock.Margin = new Padding(0, 0, 16, 0);
        grpLowStock.Name = "grpLowStock";
        grpLowStock.Padding = new Padding(14, 44, 14, 14);
        grpLowStock.Size = new Size(476, 404);
        grpLowStock.TabIndex = 0;
        grpLowStock.Text = "Kritik Stok Uyarıları";
        // 
        // pnlLowStockTop
        // 
        pnlLowStockTop.BackColor = ThemeHelper.CardSurface;
        pnlLowStockTop.Controls.Add(btnRefresh);
        pnlLowStockTop.Controls.Add(lblLowStockInfo);
        pnlLowStockTop.Dock = DockStyle.Top;
        pnlLowStockTop.Location = new Point(14, 44);
        pnlLowStockTop.Name = "pnlLowStockTop";
        pnlLowStockTop.Size = new Size(448, 42);
        pnlLowStockTop.TabIndex = 0;
        // 
        // lblLowStockInfo
        // 
        lblLowStockInfo.AutoSize = true;
        lblLowStockInfo.Font = ThemeHelper.CaptionFont;
        lblLowStockInfo.ForeColor = ThemeHelper.TextSecondary;
        lblLowStockInfo.Location = new Point(2, 13);
        lblLowStockInfo.Name = "lblLowStockInfo";
        lblLowStockInfo.Size = new Size(264, 15);
        lblLowStockInfo.TabIndex = 0;
        lblLowStockInfo.Text = "Minimum stok seviyesinin altındaki veya eşit ürünler";
        // 
        // btnRefresh
        // 
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.Location = new Point(352, 4);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(96, 34);
        btnRefresh.TabIndex = 1;
        btnRefresh.Text = "↻ Yenile";
        btnRefresh.Click += btnRefresh_Click;
        // 
        // dgvLowStock
        // 
        dgvLowStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvLowStock.Dock = DockStyle.Fill;
        dgvLowStock.Location = new Point(14, 86);
        dgvLowStock.Name = "dgvLowStock";
        dgvLowStock.Size = new Size(448, 304);
        dgvLowStock.TabIndex = 1;
        dgvLowStock.CellFormatting += dgvLowStock_CellFormatting;
        // 
        // lblNoLowStock
        // 
        lblNoLowStock.BackColor = ThemeHelper.CardSurface;
        lblNoLowStock.Dock = DockStyle.Fill;
        lblNoLowStock.Font = ThemeHelper.BodyFont;
        lblNoLowStock.ForeColor = ThemeHelper.SuccessText;
        lblNoLowStock.Location = new Point(14, 86);
        lblNoLowStock.Name = "lblNoLowStock";
        lblNoLowStock.Size = new Size(448, 304);
        lblNoLowStock.TabIndex = 2;
        lblNoLowStock.Text = "Tüm ürünlerin stok seviyeleri minimum eşiğin üzerindedir.";
        lblNoLowStock.TextAlign = ContentAlignment.MiddleCenter;
        lblNoLowStock.Visible = false;
        // 
        // grpCategoryChart
        // 
        grpCategoryChart.CornerRadius = 14;
        grpCategoryChart.Controls.Add(pnlCategoryChart);
        grpCategoryChart.Dock = DockStyle.Fill;
        grpCategoryChart.Location = new Point(492, 0);
        grpCategoryChart.Margin = new Padding(0);
        grpCategoryChart.Name = "grpCategoryChart";
        grpCategoryChart.Padding = new Padding(14, 46, 14, 14);
        grpCategoryChart.Size = new Size(388, 404);
        grpCategoryChart.TabIndex = 1;
        grpCategoryChart.Text = "Kategori Bazlı Stok Dağılımı";
        // 
        // pnlCategoryChart
        // 
        pnlCategoryChart.BackColor = ThemeHelper.CardSurface;
        pnlCategoryChart.Dock = DockStyle.Fill;
        pnlCategoryChart.Location = new Point(14, 46);
        pnlCategoryChart.Name = "pnlCategoryChart";
        pnlCategoryChart.Size = new Size(360, 344);
        pnlCategoryChart.TabIndex = 0;
        // 
        // DashboardUserControl
        // 
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = ThemeHelper.CreamBackground;
        Controls.Add(tlpRoot);
        Name = "DashboardUserControl";
        Size = new Size(920, 620);
        tlpRoot.ResumeLayout(false);
        pnlQuickActions.ResumeLayout(false);
        pnlQuickActions.PerformLayout();
        flpQuickActions.ResumeLayout(false);
        flpQuickActions.PerformLayout();
        tlpKpiRow.ResumeLayout(false);
        pnlCardProducts.ResumeLayout(false);
        pnlCardProducts.PerformLayout();
        pnlCardLowStock.ResumeLayout(false);
        pnlCardLowStock.PerformLayout();
        pnlCardValue.ResumeLayout(false);
        pnlCardValue.PerformLayout();
        pnlCardTransactions.ResumeLayout(false);
        pnlCardTransactions.PerformLayout();
        tlpBodyRow.ResumeLayout(false);
        grpLowStock.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvLowStock).EndInit();
        pnlLowStockTop.ResumeLayout(false);
        pnlLowStockTop.PerformLayout();
        grpCategoryChart.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion
}
