#nullable enable
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

partial class DashboardUserControl
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel tlpRoot = null!;
    private TableLayoutPanel tlpKpiRow = null!;
    private TableLayoutPanel tlpBodyRow = null!;

    // KPI Card 1: Total Products
    private Panel pnlCardProducts = null!;
    private Panel pnlAccentProducts = null!;
    private Label lblTitleProducts = null!;
    private Label lblValueProducts = null!;
    private Label lblSubProducts = null!;

    // KPI Card 2: Low Stock
    private Panel pnlCardLowStock = null!;
    private Panel pnlAccentLowStock = null!;
    private Label lblTitleLowStock = null!;
    private Label lblValueLowStock = null!;
    private Label lblSubLowStock = null!;

    // KPI Card 3: Total Inventory Value
    private Panel pnlCardValue = null!;
    private Panel pnlAccentValue = null!;
    private Label lblTitleValue = null!;
    private Label lblValueInventory = null!;
    private Label lblSubValue = null!;

    // KPI Card 4: Transactions
    private Panel pnlCardTransactions = null!;
    private Panel pnlAccentTransactions = null!;
    private Label lblTitleTransactions = null!;
    private Label lblValueTransactions = null!;
    private Label lblSubTransactions = null!;

    // Left panel: Low Stock DataGridView
    private GroupBox grpLowStock = null!;
    private Panel pnlLowStockTop = null!;
    private Label lblLowStockInfo = null!;
    private Button btnRefresh = null!;
    private DataGridView dgvLowStock = null!;
    private Label lblNoLowStock = null!;

    // Right panel: Category Distribution Chart
    private GroupBox grpCategoryChart = null!;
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
        tlpKpiRow = new TableLayoutPanel();
        pnlCardProducts = new Panel();
        lblSubProducts = new Label();
        lblValueProducts = new Label();
        lblTitleProducts = new Label();
        pnlAccentProducts = new Panel();
        pnlCardLowStock = new Panel();
        lblSubLowStock = new Label();
        lblValueLowStock = new Label();
        lblTitleLowStock = new Label();
        pnlAccentLowStock = new Panel();
        pnlCardValue = new Panel();
        lblSubValue = new Label();
        lblValueInventory = new Label();
        lblTitleValue = new Label();
        pnlAccentValue = new Panel();
        pnlCardTransactions = new Panel();
        lblSubTransactions = new Label();
        lblValueTransactions = new Label();
        lblTitleTransactions = new Label();
        pnlAccentTransactions = new Panel();
        tlpBodyRow = new TableLayoutPanel();
        grpLowStock = new GroupBox();
        lblNoLowStock = new Label();
        dgvLowStock = new DataGridView();
        pnlLowStockTop = new Panel();
        btnRefresh = new Button();
        lblLowStockInfo = new Label();
        grpCategoryChart = new GroupBox();
        pnlCategoryChart = new CategoryDistributionPanel();
        tlpRoot.SuspendLayout();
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
        tlpRoot.Controls.Add(tlpKpiRow, 0, 0);
        tlpRoot.Controls.Add(tlpBodyRow, 0, 1);
        tlpRoot.Dock = DockStyle.Fill;
        tlpRoot.Location = new Point(0, 0);
        tlpRoot.Name = "tlpRoot";
        tlpRoot.Padding = new Padding(20);
        tlpRoot.RowCount = 2;
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 134F));
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpRoot.Size = new Size(920, 600);
        tlpRoot.TabIndex = 0;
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
        tlpKpiRow.Location = new Point(20, 20);
        tlpKpiRow.Margin = new Padding(0, 0, 0, 16);
        tlpKpiRow.Name = "tlpKpiRow";
        tlpKpiRow.RowCount = 1;
        tlpKpiRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpKpiRow.Size = new Size(880, 114);
        tlpKpiRow.TabIndex = 0;
        // 
        // pnlCardProducts
        // 
        pnlCardProducts.BackColor = ThemeHelper.CardSurface;
        pnlCardProducts.BorderStyle = BorderStyle.FixedSingle;
        pnlCardProducts.Controls.Add(lblSubProducts);
        pnlCardProducts.Controls.Add(lblValueProducts);
        pnlCardProducts.Controls.Add(lblTitleProducts);
        pnlCardProducts.Controls.Add(pnlAccentProducts);
        pnlCardProducts.Dock = DockStyle.Fill;
        pnlCardProducts.Location = new Point(0, 0);
        pnlCardProducts.Margin = new Padding(0, 0, 12, 0);
        pnlCardProducts.Name = "pnlCardProducts";
        pnlCardProducts.Size = new Size(208, 114);
        pnlCardProducts.TabIndex = 0;
        // 
        // pnlAccentProducts
        // 
        pnlAccentProducts.BackColor = ThemeHelper.RoastAccent;
        pnlAccentProducts.Dock = DockStyle.Top;
        pnlAccentProducts.Location = new Point(0, 0);
        pnlAccentProducts.Name = "pnlAccentProducts";
        pnlAccentProducts.Size = new Size(206, 5);
        pnlAccentProducts.TabIndex = 0;
        // 
        // lblTitleProducts
        // 
        lblTitleProducts.AutoSize = true;
        lblTitleProducts.Font = ThemeHelper.BodyBoldFont;
        lblTitleProducts.ForeColor = ThemeHelper.TextSecondary;
        lblTitleProducts.Location = new Point(14, 16);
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
        lblValueProducts.Location = new Point(12, 40);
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
        lblSubProducts.Location = new Point(14, 84);
        lblSubProducts.Name = "lblSubProducts";
        lblSubProducts.Size = new Size(106, 15);
        lblSubProducts.TabIndex = 3;
        lblSubProducts.Text = "Aktif envanter kalemi";
        // 
        // pnlCardLowStock
        // 
        pnlCardLowStock.BackColor = ThemeHelper.CardSurface;
        pnlCardLowStock.BorderStyle = BorderStyle.FixedSingle;
        pnlCardLowStock.Controls.Add(lblSubLowStock);
        pnlCardLowStock.Controls.Add(lblValueLowStock);
        pnlCardLowStock.Controls.Add(lblTitleLowStock);
        pnlCardLowStock.Controls.Add(pnlAccentLowStock);
        pnlCardLowStock.Dock = DockStyle.Fill;
        pnlCardLowStock.Location = new Point(220, 0);
        pnlCardLowStock.Margin = new Padding(0, 0, 12, 0);
        pnlCardLowStock.Name = "pnlCardLowStock";
        pnlCardLowStock.Size = new Size(208, 114);
        pnlCardLowStock.TabIndex = 1;
        // 
        // pnlAccentLowStock
        // 
        pnlAccentLowStock.BackColor = ThemeHelper.DangerRed;
        pnlAccentLowStock.Dock = DockStyle.Top;
        pnlAccentLowStock.Location = new Point(0, 0);
        pnlAccentLowStock.Name = "pnlAccentLowStock";
        pnlAccentLowStock.Size = new Size(206, 5);
        pnlAccentLowStock.TabIndex = 0;
        // 
        // lblTitleLowStock
        // 
        lblTitleLowStock.AutoSize = true;
        lblTitleLowStock.Font = ThemeHelper.BodyBoldFont;
        lblTitleLowStock.ForeColor = ThemeHelper.TextSecondary;
        lblTitleLowStock.Location = new Point(14, 16);
        lblTitleLowStock.Name = "lblTitleLowStock";
        lblTitleLowStock.Size = new Size(127, 17);
        lblTitleLowStock.TabIndex = 1;
        lblTitleLowStock.Text = "Kritik Stok Uyarısı";
        // 
        // lblValueLowStock
        // 
        lblValueLowStock.AutoSize = true;
        lblValueLowStock.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        lblValueLowStock.ForeColor = ThemeHelper.DangerRed;
        lblValueLowStock.Location = new Point(12, 40);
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
        lblSubLowStock.Location = new Point(14, 84);
        lblSubLowStock.Name = "lblSubLowStock";
        lblSubLowStock.Size = new Size(141, 15);
        lblSubLowStock.TabIndex = 3;
        lblSubLowStock.Text = "Min. stok seviyesi altı/eşit";
        // 
        // pnlCardValue
        // 
        pnlCardValue.BackColor = ThemeHelper.CardSurface;
        pnlCardValue.BorderStyle = BorderStyle.FixedSingle;
        pnlCardValue.Controls.Add(lblSubValue);
        pnlCardValue.Controls.Add(lblValueInventory);
        pnlCardValue.Controls.Add(lblTitleValue);
        pnlCardValue.Controls.Add(pnlAccentValue);
        pnlCardValue.Dock = DockStyle.Fill;
        pnlCardValue.Location = new Point(440, 0);
        pnlCardValue.Margin = new Padding(0, 0, 12, 0);
        pnlCardValue.Name = "pnlCardValue";
        pnlCardValue.Size = new Size(208, 114);
        pnlCardValue.TabIndex = 2;
        // 
        // pnlAccentValue
        // 
        pnlAccentValue.BackColor = ThemeHelper.SuccessGreen;
        pnlAccentValue.Dock = DockStyle.Top;
        pnlAccentValue.Location = new Point(0, 0);
        pnlAccentValue.Name = "pnlAccentValue";
        pnlAccentValue.Size = new Size(206, 5);
        pnlAccentValue.TabIndex = 0;
        // 
        // lblTitleValue
        // 
        lblTitleValue.AutoSize = true;
        lblTitleValue.Font = ThemeHelper.BodyBoldFont;
        lblTitleValue.ForeColor = ThemeHelper.TextSecondary;
        lblTitleValue.Location = new Point(14, 16);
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
        lblValueInventory.Location = new Point(12, 43);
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
        lblSubValue.Location = new Point(14, 84);
        lblSubValue.Name = "lblSubValue";
        lblSubValue.Size = new Size(141, 15);
        lblSubValue.TabIndex = 3;
        lblSubValue.Text = "Tahmini envanter maliyeti";
        // 
        // pnlCardTransactions
        // 
        pnlCardTransactions.BackColor = ThemeHelper.CardSurface;
        pnlCardTransactions.BorderStyle = BorderStyle.FixedSingle;
        pnlCardTransactions.Controls.Add(lblSubTransactions);
        pnlCardTransactions.Controls.Add(lblValueTransactions);
        pnlCardTransactions.Controls.Add(lblTitleTransactions);
        pnlCardTransactions.Controls.Add(pnlAccentTransactions);
        pnlCardTransactions.Dock = DockStyle.Fill;
        pnlCardTransactions.Location = new Point(660, 0);
        pnlCardTransactions.Margin = new Padding(0);
        pnlCardTransactions.Name = "pnlCardTransactions";
        pnlCardTransactions.Size = new Size(220, 114);
        pnlCardTransactions.TabIndex = 3;
        // 
        // pnlAccentTransactions
        // 
        pnlAccentTransactions.BackColor = ThemeHelper.InfoBlue;
        pnlAccentTransactions.Dock = DockStyle.Top;
        pnlAccentTransactions.Location = new Point(0, 0);
        pnlAccentTransactions.Name = "pnlAccentTransactions";
        pnlAccentTransactions.Size = new Size(218, 5);
        pnlAccentTransactions.TabIndex = 0;
        // 
        // lblTitleTransactions
        // 
        lblTitleTransactions.AutoSize = true;
        lblTitleTransactions.Font = ThemeHelper.BodyBoldFont;
        lblTitleTransactions.ForeColor = ThemeHelper.TextSecondary;
        lblTitleTransactions.Location = new Point(14, 16);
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
        lblValueTransactions.Location = new Point(12, 40);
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
        lblSubTransactions.Location = new Point(14, 84);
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
        tlpBodyRow.Location = new Point(20, 170);
        tlpBodyRow.Margin = new Padding(0, 16, 0, 0);
        tlpBodyRow.Name = "tlpBodyRow";
        tlpBodyRow.RowCount = 1;
        tlpBodyRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpBodyRow.Size = new Size(880, 410);
        tlpBodyRow.TabIndex = 1;
        // 
        // grpLowStock
        // 
        grpLowStock.BackColor = ThemeHelper.CardSurface;
        grpLowStock.Controls.Add(lblNoLowStock);
        grpLowStock.Controls.Add(dgvLowStock);
        grpLowStock.Controls.Add(pnlLowStockTop);
        grpLowStock.Dock = DockStyle.Fill;
        grpLowStock.Font = ThemeHelper.SubtitleFont;
        grpLowStock.ForeColor = ThemeHelper.TextPrimary;
        grpLowStock.Location = new Point(0, 0);
        grpLowStock.Margin = new Padding(0, 0, 14, 0);
        grpLowStock.Name = "grpLowStock";
        grpLowStock.Padding = new Padding(12);
        grpLowStock.Size = new Size(478, 410);
        grpLowStock.TabIndex = 0;
        grpLowStock.TabStop = false;
        grpLowStock.Text = "Kritik Stok Uyarıları";
        // 
        // pnlLowStockTop
        // 
        pnlLowStockTop.Controls.Add(btnRefresh);
        pnlLowStockTop.Controls.Add(lblLowStockInfo);
        pnlLowStockTop.Dock = DockStyle.Top;
        pnlLowStockTop.Location = new Point(12, 23);
        pnlLowStockTop.Name = "pnlLowStockTop";
        pnlLowStockTop.Size = new Size(454, 40);
        pnlLowStockTop.TabIndex = 0;
        // 
        // lblLowStockInfo
        // 
        lblLowStockInfo.AutoSize = true;
        lblLowStockInfo.Font = ThemeHelper.CaptionFont;
        lblLowStockInfo.ForeColor = ThemeHelper.TextSecondary;
        lblLowStockInfo.Location = new Point(2, 12);
        lblLowStockInfo.Name = "lblLowStockInfo";
        lblLowStockInfo.Size = new Size(264, 15);
        lblLowStockInfo.TabIndex = 0;
        lblLowStockInfo.Text = "Minimum stok seviyesinin altındaki veya eşit ürünler";
        // 
        // btnRefresh
        // 
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.Location = new Point(362, 4);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(90, 30);
        btnRefresh.TabIndex = 1;
        btnRefresh.Text = "Yenile";
        btnRefresh.Click += btnRefresh_Click;
        // 
        // dgvLowStock
        // 
        dgvLowStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvLowStock.Dock = DockStyle.Fill;
        dgvLowStock.Location = new Point(12, 63);
        dgvLowStock.Name = "dgvLowStock";
        dgvLowStock.Size = new Size(454, 335);
        dgvLowStock.TabIndex = 1;
        dgvLowStock.CellFormatting += dgvLowStock_CellFormatting;
        // 
        // lblNoLowStock
        // 
        lblNoLowStock.BackColor = ThemeHelper.CardSurface;
        lblNoLowStock.Dock = DockStyle.Fill;
        lblNoLowStock.Font = ThemeHelper.BodyFont;
        lblNoLowStock.ForeColor = ThemeHelper.SuccessGreen;
        lblNoLowStock.Location = new Point(12, 63);
        lblNoLowStock.Name = "lblNoLowStock";
        lblNoLowStock.Size = new Size(454, 335);
        lblNoLowStock.TabIndex = 2;
        lblNoLowStock.Text = "Tüm ürünlerin stok seviyeleri minimum eşiğin üzerindedir.";
        lblNoLowStock.TextAlign = ContentAlignment.MiddleCenter;
        lblNoLowStock.Visible = false;
        // 
        // grpCategoryChart
        // 
        grpCategoryChart.BackColor = ThemeHelper.CardSurface;
        grpCategoryChart.Controls.Add(pnlCategoryChart);
        grpCategoryChart.Dock = DockStyle.Fill;
        grpCategoryChart.Font = ThemeHelper.SubtitleFont;
        grpCategoryChart.ForeColor = ThemeHelper.TextPrimary;
        grpCategoryChart.Location = new Point(492, 0);
        grpCategoryChart.Margin = new Padding(0);
        grpCategoryChart.Name = "grpCategoryChart";
        grpCategoryChart.Padding = new Padding(12);
        grpCategoryChart.Size = new Size(388, 410);
        grpCategoryChart.TabIndex = 1;
        grpCategoryChart.TabStop = false;
        grpCategoryChart.Text = "Kategori Bazlı Stok Dağılımı";
        // 
        // pnlCategoryChart
        // 
        pnlCategoryChart.BackColor = ThemeHelper.CardSurface;
        pnlCategoryChart.Dock = DockStyle.Fill;
        pnlCategoryChart.Location = new Point(12, 23);
        pnlCategoryChart.Name = "pnlCategoryChart";
        pnlCategoryChart.Size = new Size(364, 375);
        pnlCategoryChart.TabIndex = 0;
        // 
        // DashboardUserControl
        // 
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = ThemeHelper.CreamBackground;
        Controls.Add(tlpRoot);
        Name = "DashboardUserControl";
        Size = new Size(920, 600);
        tlpRoot.ResumeLayout(false);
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
