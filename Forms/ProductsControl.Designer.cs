#nullable enable
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

partial class ProductsControl
{
    private System.ComponentModel.IContainer? components = null;
    private RoundedPanel pnlFilterBar = null!;
    private Label lblSearch = null!;
    private TextBox txtSearch = null!;
    private Label lblFilterCategory = null!;
    private ComboBox cmbFilterCategory = null!;
    private CheckBox chkLowStockOnly = null!;
    private RoundedButton btnRefresh = null!;

    private Panel pnlMainBody = null!;
    private Panel pnlBodySpacer = null!;
    private RoundedPanel grpGrid = null!;
    private DataGridView dgvProducts = null!;

    private RoundedPanel grpEditor = null!;
    private Label lblName = null!;
    private TextBox txtName = null!;
    private Label lblSku = null!;
    private TextBox txtSku = null!;
    private Label lblCategory = null!;
    private ComboBox cmbCategory = null!;
    private Label lblSupplier = null!;
    private ComboBox cmbSupplier = null!;
    private Label lblUnit = null!;
    private ComboBox cmbUnit = null!;
    private Label lblUnitPrice = null!;
    private NumericUpDown nudUnitPrice = null!;
    private Label lblCurrentStock = null!;
    private NumericUpDown nudCurrentStock = null!;
    private Label lblMinStock = null!;
    private NumericUpDown nudMinStock = null!;
    private Label lblRoleNotice = null!;
    private RoundedButton btnClear = null!;
    private RoundedButton btnAdd = null!;
    private RoundedButton btnUpdate = null!;
    private RoundedButton btnDelete = null!;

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
        pnlFilterBar = new RoundedPanel();
        btnRefresh = new RoundedButton();
        chkLowStockOnly = new CheckBox();
        cmbFilterCategory = new ComboBox();
        lblFilterCategory = new Label();
        txtSearch = new TextBox();
        lblSearch = new Label();
        pnlMainBody = new Panel();
        pnlBodySpacer = new Panel();
        grpGrid = new RoundedPanel();
        dgvProducts = new DataGridView();
        grpEditor = new RoundedPanel();
        btnDelete = new RoundedButton();
        btnUpdate = new RoundedButton();
        btnAdd = new RoundedButton();
        btnClear = new RoundedButton();
        lblRoleNotice = new Label();
        nudMinStock = new NumericUpDown();
        lblMinStock = new Label();
        nudCurrentStock = new NumericUpDown();
        lblCurrentStock = new Label();
        nudUnitPrice = new NumericUpDown();
        lblUnitPrice = new Label();
        cmbUnit = new ComboBox();
        lblUnit = new Label();
        cmbSupplier = new ComboBox();
        lblSupplier = new Label();
        cmbCategory = new ComboBox();
        lblCategory = new Label();
        txtSku = new TextBox();
        lblSku = new Label();
        txtName = new TextBox();
        lblName = new Label();
        pnlFilterBar.SuspendLayout();
        pnlMainBody.SuspendLayout();
        grpGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
        grpEditor.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudMinStock).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudCurrentStock).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudUnitPrice).BeginInit();
        SuspendLayout();
        // 
        // pnlFilterBar
        // 
        pnlFilterBar.Controls.Add(btnRefresh);
        pnlFilterBar.Controls.Add(chkLowStockOnly);
        pnlFilterBar.Controls.Add(cmbFilterCategory);
        pnlFilterBar.Controls.Add(lblFilterCategory);
        pnlFilterBar.Controls.Add(txtSearch);
        pnlFilterBar.Controls.Add(lblSearch);
        pnlFilterBar.Dock = DockStyle.Top;
        pnlFilterBar.Location = new Point(16, 16);
        pnlFilterBar.Name = "pnlFilterBar";
        pnlFilterBar.Size = new Size(888, 60);
        pnlFilterBar.TabIndex = 0;
        // 
        // lblSearch
        // 
        lblSearch.AutoSize = true;
        lblSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblSearch.ForeColor = Color.FromArgb(46, 37, 32);
        lblSearch.Location = new Point(16, 20);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(34, 17);
        lblSearch.TabIndex = 0;
        lblSearch.Text = "Ara:";
        // 
        // txtSearch
        // 
        txtSearch.BorderStyle = BorderStyle.FixedSingle;
        txtSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtSearch.Location = new Point(56, 16);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Ürün adı veya SKU...";
        txtSearch.Size = new Size(210, 26);
        txtSearch.TabIndex = 1;
        txtSearch.TextChanged += FilterChanged;
        // 
        // lblFilterCategory
        // 
        lblFilterCategory.AutoSize = true;
        lblFilterCategory.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblFilterCategory.ForeColor = Color.FromArgb(46, 37, 32);
        lblFilterCategory.Location = new Point(282, 20);
        lblFilterCategory.Name = "lblFilterCategory";
        lblFilterCategory.Size = new Size(65, 17);
        lblFilterCategory.TabIndex = 2;
        lblFilterCategory.Text = "Kategori:";
        // 
        // cmbFilterCategory
        // 
        cmbFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilterCategory.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        cmbFilterCategory.FormattingEnabled = true;
        cmbFilterCategory.Location = new Point(352, 16);
        cmbFilterCategory.Name = "cmbFilterCategory";
        cmbFilterCategory.Size = new Size(190, 25);
        cmbFilterCategory.TabIndex = 3;
        cmbFilterCategory.SelectedIndexChanged += FilterChanged;
        // 
        // chkLowStockOnly
        // 
        chkLowStockOnly.AutoSize = true;
        chkLowStockOnly.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        chkLowStockOnly.ForeColor = Color.FromArgb(168, 74, 67);
        chkLowStockOnly.Location = new Point(558, 19);
        chkLowStockOnly.Name = "chkLowStockOnly";
        chkLowStockOnly.Size = new Size(185, 21);
        chkLowStockOnly.TabIndex = 4;
        chkLowStockOnly.Text = "Sadece Kritik Stoktakiler";
        chkLowStockOnly.UseVisualStyleBackColor = true;
        chkLowStockOnly.CheckedChanged += FilterChanged;
        // 
        // btnRefresh
        // 
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.Location = new Point(776, 12);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(96, 34);
        btnRefresh.TabIndex = 5;
        btnRefresh.Text = "↻ Yenile";
        btnRefresh.Click += btnRefresh_Click;
        // 
        // pnlMainBody
        // 
        pnlMainBody.BackColor = Color.FromArgb(235, 242, 236);
        pnlMainBody.Controls.Add(grpGrid);
        pnlMainBody.Controls.Add(pnlBodySpacer);
        pnlMainBody.Controls.Add(grpEditor);
        pnlMainBody.Dock = DockStyle.Fill;
        pnlMainBody.Location = new Point(16, 76);
        pnlMainBody.Name = "pnlMainBody";
        pnlMainBody.Padding = new Padding(0, 14, 0, 0);
        pnlMainBody.Size = new Size(888, 508);
        pnlMainBody.TabIndex = 1;
        // 
        // grpGrid
        // 
        grpGrid.Controls.Add(dgvProducts);
        grpGrid.Dock = DockStyle.Fill;
        grpGrid.Location = new Point(0, 14);
        grpGrid.Name = "grpGrid";
        grpGrid.Padding = new Padding(14, 46, 14, 14);
        grpGrid.Size = new Size(530, 494);
        grpGrid.TabIndex = 0;
        grpGrid.Text = "Ürün Listesi";
        // 
        // dgvProducts
        // 
        dgvProducts.Dock = DockStyle.Fill;
        dgvProducts.Location = new Point(14, 46);
        dgvProducts.Name = "dgvProducts";
        dgvProducts.Size = new Size(502, 434);
        dgvProducts.TabIndex = 0;
        dgvProducts.CellClick += dgvProducts_CellClick;
        dgvProducts.CellFormatting += dgvProducts_CellFormatting;
        // 
        // pnlBodySpacer
        // 
        pnlBodySpacer.BackColor = Color.FromArgb(235, 242, 236);
        pnlBodySpacer.Dock = DockStyle.Right;
        pnlBodySpacer.Location = new Point(530, 14);
        pnlBodySpacer.Name = "pnlBodySpacer";
        pnlBodySpacer.Size = new Size(14, 494);
        pnlBodySpacer.TabIndex = 2;
        // 
        // grpEditor
        // 
        grpEditor.Controls.Add(btnDelete);
        grpEditor.Controls.Add(btnUpdate);
        grpEditor.Controls.Add(btnAdd);
        grpEditor.Controls.Add(btnClear);
        grpEditor.Controls.Add(lblRoleNotice);
        grpEditor.Controls.Add(nudMinStock);
        grpEditor.Controls.Add(lblMinStock);
        grpEditor.Controls.Add(nudCurrentStock);
        grpEditor.Controls.Add(lblCurrentStock);
        grpEditor.Controls.Add(nudUnitPrice);
        grpEditor.Controls.Add(lblUnitPrice);
        grpEditor.Controls.Add(cmbUnit);
        grpEditor.Controls.Add(lblUnit);
        grpEditor.Controls.Add(cmbSupplier);
        grpEditor.Controls.Add(lblSupplier);
        grpEditor.Controls.Add(cmbCategory);
        grpEditor.Controls.Add(lblCategory);
        grpEditor.Controls.Add(txtSku);
        grpEditor.Controls.Add(lblSku);
        grpEditor.Controls.Add(txtName);
        grpEditor.Controls.Add(lblName);
        grpEditor.Dock = DockStyle.Right;
        grpEditor.Location = new Point(544, 14);
        grpEditor.Name = "grpEditor";
        grpEditor.Padding = new Padding(16, 46, 16, 16);
        grpEditor.Size = new Size(344, 494);
        grpEditor.TabIndex = 1;
        grpEditor.Text = "Ürün Bilgileri";
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblName.ForeColor = Color.FromArgb(46, 37, 32);
        lblName.Location = new Point(16, 48);
        lblName.Name = "lblName";
        lblName.Size = new Size(66, 17);
        lblName.TabIndex = 0;
        lblName.Text = "Ürün Adı:";
        // 
        // txtName
        // 
        txtName.BorderStyle = BorderStyle.FixedSingle;
        txtName.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtName.Location = new Point(16, 67);
        txtName.Name = "txtName";
        txtName.Size = new Size(310, 26);
        txtName.TabIndex = 1;
        // 
        // lblSku
        // 
        lblSku.AutoSize = true;
        lblSku.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblSku.ForeColor = Color.FromArgb(46, 37, 32);
        lblSku.Location = new Point(16, 100);
        lblSku.Name = "lblSku";
        lblSku.Size = new Size(88, 17);
        lblSku.TabIndex = 2;
        lblSku.Text = "Stok Kodu (SKU):";
        // 
        // txtSku
        // 
        txtSku.BorderStyle = BorderStyle.FixedSingle;
        txtSku.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtSku.Location = new Point(16, 119);
        txtSku.Name = "txtSku";
        txtSku.Size = new Size(150, 26);
        txtSku.TabIndex = 3;
        // 
        // lblUnit
        // 
        lblUnit.AutoSize = true;
        lblUnit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblUnit.ForeColor = Color.FromArgb(46, 37, 32);
        lblUnit.Location = new Point(180, 100);
        lblUnit.Name = "lblUnit";
        lblUnit.Size = new Size(44, 17);
        lblUnit.TabIndex = 4;
        lblUnit.Text = "Birim:";
        // 
        // cmbUnit
        // 
        cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbUnit.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        cmbUnit.FormattingEnabled = true;
        cmbUnit.Location = new Point(180, 119);
        cmbUnit.Name = "cmbUnit";
        cmbUnit.Size = new Size(146, 25);
        cmbUnit.TabIndex = 5;
        // 
        // lblCategory
        // 
        lblCategory.AutoSize = true;
        lblCategory.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblCategory.ForeColor = Color.FromArgb(46, 37, 32);
        lblCategory.Location = new Point(16, 152);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(65, 17);
        lblCategory.TabIndex = 6;
        lblCategory.Text = "Kategori:";
        // 
        // cmbCategory
        // 
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        cmbCategory.FormattingEnabled = true;
        cmbCategory.Location = new Point(16, 171);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new Size(310, 25);
        cmbCategory.TabIndex = 7;
        // 
        // lblSupplier
        // 
        lblSupplier.AutoSize = true;
        lblSupplier.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblSupplier.ForeColor = Color.FromArgb(46, 37, 32);
        lblSupplier.Location = new Point(16, 204);
        lblSupplier.Name = "lblSupplier";
        lblSupplier.Size = new Size(73, 17);
        lblSupplier.TabIndex = 8;
        lblSupplier.Text = "Tedarikçi:";
        // 
        // cmbSupplier
        // 
        cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSupplier.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        cmbSupplier.FormattingEnabled = true;
        cmbSupplier.Location = new Point(16, 223);
        cmbSupplier.Name = "cmbSupplier";
        cmbSupplier.Size = new Size(310, 25);
        cmbSupplier.TabIndex = 9;
        // 
        // lblUnitPrice
        // 
        lblUnitPrice.AutoSize = true;
        lblUnitPrice.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblUnitPrice.ForeColor = Color.FromArgb(46, 37, 32);
        lblUnitPrice.Location = new Point(16, 256);
        lblUnitPrice.Name = "lblUnitPrice";
        lblUnitPrice.Size = new Size(105, 17);
        lblUnitPrice.TabIndex = 10;
        lblUnitPrice.Text = "Birim Fiyat (₺):";
        // 
        // nudUnitPrice
        // 
        nudUnitPrice.DecimalPlaces = 2;
        nudUnitPrice.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        nudUnitPrice.Location = new Point(16, 275);
        nudUnitPrice.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
        nudUnitPrice.Name = "nudUnitPrice";
        nudUnitPrice.Size = new Size(310, 26);
        nudUnitPrice.TabIndex = 11;
        // 
        // lblCurrentStock
        // 
        lblCurrentStock.AutoSize = true;
        lblCurrentStock.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblCurrentStock.ForeColor = Color.FromArgb(46, 37, 32);
        lblCurrentStock.Location = new Point(16, 308);
        lblCurrentStock.Name = "lblCurrentStock";
        lblCurrentStock.Size = new Size(88, 17);
        lblCurrentStock.TabIndex = 12;
        lblCurrentStock.Text = "Mevcut Stok:";
        // 
        // nudCurrentStock
        // 
        nudCurrentStock.DecimalPlaces = 2;
        nudCurrentStock.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        nudCurrentStock.Location = new Point(16, 327);
        nudCurrentStock.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
        nudCurrentStock.Name = "nudCurrentStock";
        nudCurrentStock.Size = new Size(148, 26);
        nudCurrentStock.TabIndex = 13;
        // 
        // lblMinStock
        // 
        lblMinStock.AutoSize = true;
        lblMinStock.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblMinStock.ForeColor = Color.FromArgb(46, 37, 32);
        lblMinStock.Location = new Point(178, 308);
        lblMinStock.Name = "lblMinStock";
        lblMinStock.Size = new Size(76, 17);
        lblMinStock.TabIndex = 14;
        lblMinStock.Text = "Min. Stok:";
        // 
        // nudMinStock
        // 
        nudMinStock.DecimalPlaces = 2;
        nudMinStock.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        nudMinStock.Location = new Point(178, 327);
        nudMinStock.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
        nudMinStock.Name = "nudMinStock";
        nudMinStock.Size = new Size(148, 26);
        nudMinStock.TabIndex = 15;
        // 
        // lblRoleNotice
        // 
        lblRoleNotice.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblRoleNotice.ForeColor = Color.FromArgb(184, 118, 72);
        lblRoleNotice.Location = new Point(16, 360);
        lblRoleNotice.Name = "lblRoleNotice";
        lblRoleNotice.Size = new Size(310, 32);
        lblRoleNotice.TabIndex = 16;
        lblRoleNotice.Text = "Salt okunur mod: Ürün ekleme, güncelleme ve silme yalnızca Admin yetkisindedir.";
        lblRoleNotice.Visible = false;
        // 
        // btnClear
        // 
        btnClear.Location = new Point(16, 400);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(148, 36);
        btnClear.TabIndex = 17;
        btnClear.Text = "Yeni / Temizle";
        btnClear.Click += btnClear_Click;
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(178, 400);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(148, 36);
        btnAdd.TabIndex = 18;
        btnAdd.Text = "+ Ekle";
        btnAdd.Click += btnAdd_Click;
        // 
        // btnUpdate
        // 
        btnUpdate.Location = new Point(16, 444);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(148, 36);
        btnUpdate.TabIndex = 19;
        btnUpdate.Text = "✎ Güncelle";
        btnUpdate.Click += btnUpdate_Click;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(178, 444);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(148, 36);
        btnDelete.TabIndex = 20;
        btnDelete.Text = "✕ Sil";
        btnDelete.Click += btnDelete_Click;
        // 
        // ProductsControl
        // 
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(235, 242, 236);
        Controls.Add(pnlMainBody);
        Controls.Add(pnlFilterBar);
        Name = "ProductsControl";
        Padding = new Padding(16);
        Size = new Size(920, 600);
        pnlFilterBar.ResumeLayout(false);
        pnlFilterBar.PerformLayout();
        pnlMainBody.ResumeLayout(false);
        grpGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
        grpEditor.ResumeLayout(false);
        grpEditor.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudMinStock).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudCurrentStock).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudUnitPrice).EndInit();
        ResumeLayout(false);
    }

    #endregion
}
