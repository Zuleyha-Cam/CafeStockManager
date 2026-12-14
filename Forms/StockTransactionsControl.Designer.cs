#nullable enable
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

partial class StockTransactionsControl
{
    private System.ComponentModel.IContainer? components = null;

    private GroupBox grpEntry = null!;
    private Label lblProduct = null!;
    private ComboBox cmbProduct = null!;
    private Label lblCurrentStockInfo = null!;
    private Label lblType = null!;
    private RadioButton rbIn = null!;
    private RadioButton rbOut = null!;
    private RadioButton rbWaste = null!;
    private Label lblQuantity = null!;
    private NumericUpDown nudQuantity = null!;
    private Label lblUnitPrice = null!;
    private NumericUpDown nudUnitPrice = null!;
    private Label lblDate = null!;
    private DateTimePicker dtpTransactionDate = null!;
    private Label lblNotes = null!;
    private TextBox txtNotes = null!;
    private Button btnSaveMovement = null!;

    private GroupBox grpHistory = null!;
    private Panel pnlHistoryFilter = null!;
    private Label lblStartDate = null!;
    private DateTimePicker dtpStartDate = null!;
    private Label lblEndDate = null!;
    private DateTimePicker dtpEndDate = null!;
    private Label lblFilterType = null!;
    private ComboBox cmbFilterType = null!;
    private TextBox txtSearch = null!;
    private Button btnRefresh = null!;
    private DataGridView dgvTransactions = null!;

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
        grpEntry = new GroupBox();
        btnSaveMovement = new Button();
        txtNotes = new TextBox();
        lblNotes = new Label();
        dtpTransactionDate = new DateTimePicker();
        lblDate = new Label();
        nudUnitPrice = new NumericUpDown();
        lblUnitPrice = new Label();
        nudQuantity = new NumericUpDown();
        lblQuantity = new Label();
        rbWaste = new RadioButton();
        rbOut = new RadioButton();
        rbIn = new RadioButton();
        lblType = new Label();
        lblCurrentStockInfo = new Label();
        cmbProduct = new ComboBox();
        lblProduct = new Label();
        grpHistory = new GroupBox();
        dgvTransactions = new DataGridView();
        pnlHistoryFilter = new Panel();
        btnRefresh = new Button();
        txtSearch = new TextBox();
        cmbFilterType = new ComboBox();
        lblFilterType = new Label();
        dtpEndDate = new DateTimePicker();
        lblEndDate = new Label();
        dtpStartDate = new DateTimePicker();
        lblStartDate = new Label();
        grpEntry.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudUnitPrice).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
        grpHistory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTransactions).BeginInit();
        pnlHistoryFilter.SuspendLayout();
        SuspendLayout();
        // 
        // grpEntry
        // 
        grpEntry.BackColor = ThemeHelper.CardSurface;
        grpEntry.Controls.Add(btnSaveMovement);
        grpEntry.Controls.Add(txtNotes);
        grpEntry.Controls.Add(lblNotes);
        grpEntry.Controls.Add(dtpTransactionDate);
        grpEntry.Controls.Add(lblDate);
        grpEntry.Controls.Add(nudUnitPrice);
        grpEntry.Controls.Add(lblUnitPrice);
        grpEntry.Controls.Add(nudQuantity);
        grpEntry.Controls.Add(lblQuantity);
        grpEntry.Controls.Add(rbWaste);
        grpEntry.Controls.Add(rbOut);
        grpEntry.Controls.Add(rbIn);
        grpEntry.Controls.Add(lblType);
        grpEntry.Controls.Add(lblCurrentStockInfo);
        grpEntry.Controls.Add(cmbProduct);
        grpEntry.Controls.Add(lblProduct);
        grpEntry.Dock = DockStyle.Left;
        grpEntry.Font = ThemeHelper.SubtitleFont;
        grpEntry.ForeColor = ThemeHelper.TextPrimary;
        grpEntry.Location = new Point(16, 16);
        grpEntry.Name = "grpEntry";
        grpEntry.Padding = new Padding(12);
        grpEntry.Size = new Size(340, 568);
        grpEntry.TabIndex = 0;
        grpEntry.TabStop = false;
        grpEntry.Text = "Yeni Stok Hareketi";
        // 
        // lblProduct
        // 
        lblProduct.AutoSize = true;
        lblProduct.Font = ThemeHelper.BodyBoldFont;
        lblProduct.Location = new Point(16, 32);
        lblProduct.Name = "lblProduct";
        lblProduct.Size = new Size(88, 17);
        lblProduct.TabIndex = 0;
        lblProduct.Text = "Ürün Seçimi:";
        // 
        // cmbProduct
        // 
        cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbProduct.Font = ThemeHelper.BodyFont;
        cmbProduct.FormattingEnabled = true;
        cmbProduct.Location = new Point(16, 52);
        cmbProduct.Name = "cmbProduct";
        cmbProduct.Size = new Size(306, 24);
        cmbProduct.TabIndex = 1;
        cmbProduct.SelectedIndexChanged += cmbProduct_SelectedIndexChanged;
        // 
        // lblCurrentStockInfo
        // 
        lblCurrentStockInfo.AutoSize = true;
        lblCurrentStockInfo.Font = ThemeHelper.CaptionFont;
        lblCurrentStockInfo.ForeColor = ThemeHelper.InfoBlue;
        lblCurrentStockInfo.Location = new Point(16, 80);
        lblCurrentStockInfo.Name = "lblCurrentStockInfo";
        lblCurrentStockInfo.Size = new Size(100, 15);
        lblCurrentStockInfo.TabIndex = 2;
        lblCurrentStockInfo.Text = "Mevcut Stok: -";
        // 
        // lblType
        // 
        lblType.AutoSize = true;
        lblType.Font = ThemeHelper.BodyBoldFont;
        lblType.Location = new Point(16, 108);
        lblType.Name = "lblType";
        lblType.Size = new Size(85, 17);
        lblType.TabIndex = 3;
        lblType.Text = "Hareket Tipi:";
        // 
        // rbIn
        // 
        rbIn.AutoSize = true;
        rbIn.Checked = true;
        rbIn.Font = ThemeHelper.BodyFont;
        rbIn.ForeColor = ThemeHelper.SuccessGreen;
        rbIn.Location = new Point(18, 130);
        rbIn.Name = "rbIn";
        rbIn.Size = new Size(165, 21);
        rbIn.TabIndex = 4;
        rbIn.TabStop = true;
        rbIn.Text = "Giriş (IN) - Mal Kabul";
        rbIn.UseVisualStyleBackColor = true;
        // 
        // rbOut
        // 
        rbOut.AutoSize = true;
        rbOut.Font = ThemeHelper.BodyFont;
        rbOut.ForeColor = ThemeHelper.InfoBlue;
        rbOut.Location = new Point(18, 155);
        rbOut.Name = "rbOut";
        rbOut.Size = new Size(195, 21);
        rbOut.TabIndex = 5;
        rbOut.Text = "Çıkış (OUT) - Satış / Tüketim";
        rbOut.UseVisualStyleBackColor = true;
        // 
        // rbWaste
        // 
        rbWaste.AutoSize = true;
        rbWaste.Font = ThemeHelper.BodyFont;
        rbWaste.ForeColor = ThemeHelper.DangerRed;
        rbWaste.Location = new Point(18, 180);
        rbWaste.Name = "rbWaste";
        rbWaste.Size = new Size(176, 21);
        rbWaste.TabIndex = 6;
        rbWaste.Text = "Fire (WASTE) - Zayi / İade";
        rbWaste.UseVisualStyleBackColor = true;
        // 
        // lblQuantity
        // 
        lblQuantity.AutoSize = true;
        lblQuantity.Font = ThemeHelper.BodyBoldFont;
        lblQuantity.Location = new Point(16, 214);
        lblQuantity.Name = "lblQuantity";
        lblQuantity.Size = new Size(54, 17);
        lblQuantity.TabIndex = 7;
        lblQuantity.Text = "Miktar:";
        // 
        // nudQuantity
        // 
        nudQuantity.DecimalPlaces = 2;
        nudQuantity.Font = ThemeHelper.BodyFont;
        nudQuantity.Location = new Point(16, 234);
        nudQuantity.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
        nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
        nudQuantity.Name = "nudQuantity";
        nudQuantity.Size = new Size(146, 24);
        nudQuantity.TabIndex = 8;
        nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // lblUnitPrice
        // 
        lblUnitPrice.AutoSize = true;
        lblUnitPrice.Font = ThemeHelper.BodyBoldFont;
        lblUnitPrice.Location = new Point(176, 214);
        lblUnitPrice.Name = "lblUnitPrice";
        lblUnitPrice.Size = new Size(105, 17);
        lblUnitPrice.TabIndex = 9;
        lblUnitPrice.Text = "Birim Fiyat (₺):";
        // 
        // nudUnitPrice
        // 
        nudUnitPrice.DecimalPlaces = 2;
        nudUnitPrice.Font = ThemeHelper.BodyFont;
        nudUnitPrice.Location = new Point(176, 234);
        nudUnitPrice.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
        nudUnitPrice.Name = "nudUnitPrice";
        nudUnitPrice.Size = new Size(146, 24);
        nudUnitPrice.TabIndex = 10;
        // 
        // lblDate
        // 
        lblDate.AutoSize = true;
        lblDate.Font = ThemeHelper.BodyBoldFont;
        lblDate.Location = new Point(16, 270);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(88, 17);
        lblDate.TabIndex = 11;
        lblDate.Text = "İşlem Tarihi:";
        // 
        // dtpTransactionDate
        // 
        dtpTransactionDate.CustomFormat = "dd.MM.yyyy HH:mm";
        dtpTransactionDate.Font = ThemeHelper.BodyFont;
        dtpTransactionDate.Format = DateTimePickerFormat.Custom;
        dtpTransactionDate.Location = new Point(16, 290);
        dtpTransactionDate.Name = "dtpTransactionDate";
        dtpTransactionDate.Size = new Size(306, 24);
        dtpTransactionDate.TabIndex = 12;
        // 
        // lblNotes
        // 
        lblNotes.AutoSize = true;
        lblNotes.Font = ThemeHelper.BodyBoldFont;
        lblNotes.Location = new Point(16, 326);
        lblNotes.Name = "lblNotes";
        lblNotes.Size = new Size(118, 17);
        lblNotes.TabIndex = 13;
        lblNotes.Text = "Açıklama / Not:";
        // 
        // txtNotes
        // 
        txtNotes.BorderStyle = BorderStyle.FixedSingle;
        txtNotes.Font = ThemeHelper.BodyFont;
        txtNotes.Location = new Point(16, 346);
        txtNotes.Multiline = true;
        txtNotes.Name = "txtNotes";
        txtNotes.PlaceholderText = "Örn: Haftalık teslimat, sabah bar kullanımı...";
        txtNotes.Size = new Size(306, 86);
        txtNotes.TabIndex = 14;
        // 
        // btnSaveMovement
        // 
        btnSaveMovement.Location = new Point(16, 448);
        btnSaveMovement.Name = "btnSaveMovement";
        btnSaveMovement.Size = new Size(306, 38);
        btnSaveMovement.TabIndex = 15;
        btnSaveMovement.Text = "Hareketi Kaydet";
        btnSaveMovement.Click += btnSaveMovement_Click;
        // 
        // grpHistory
        // 
        grpHistory.BackColor = ThemeHelper.CardSurface;
        grpHistory.Controls.Add(dgvTransactions);
        grpHistory.Controls.Add(pnlHistoryFilter);
        grpHistory.Dock = DockStyle.Fill;
        grpHistory.Font = ThemeHelper.SubtitleFont;
        grpHistory.ForeColor = ThemeHelper.TextPrimary;
        grpHistory.Location = new Point(356, 16);
        grpHistory.Name = "grpHistory";
        grpHistory.Padding = new Padding(12);
        grpHistory.Size = new Size(548, 568);
        grpHistory.TabIndex = 1;
        grpHistory.TabStop = false;
        grpHistory.Text = "Stok Hareket Geçmişi";
        // 
        // pnlHistoryFilter
        // 
        pnlHistoryFilter.Controls.Add(btnRefresh);
        pnlHistoryFilter.Controls.Add(txtSearch);
        pnlHistoryFilter.Controls.Add(cmbFilterType);
        pnlHistoryFilter.Controls.Add(lblFilterType);
        pnlHistoryFilter.Controls.Add(dtpEndDate);
        pnlHistoryFilter.Controls.Add(lblEndDate);
        pnlHistoryFilter.Controls.Add(dtpStartDate);
        pnlHistoryFilter.Controls.Add(lblStartDate);
        pnlHistoryFilter.Dock = DockStyle.Top;
        pnlHistoryFilter.Location = new Point(12, 23);
        pnlHistoryFilter.Name = "pnlHistoryFilter";
        pnlHistoryFilter.Size = new Size(524, 78);
        pnlHistoryFilter.TabIndex = 0;
        // 
        // lblStartDate
        // 
        lblStartDate.AutoSize = true;
        lblStartDate.Font = ThemeHelper.CaptionFont;
        lblStartDate.ForeColor = ThemeHelper.TextSecondary;
        lblStartDate.Location = new Point(2, 4);
        lblStartDate.Name = "lblStartDate";
        lblStartDate.Size = new Size(55, 15);
        lblStartDate.TabIndex = 0;
        lblStartDate.Text = "Başlangıç:";
        // 
        // dtpStartDate
        // 
        dtpStartDate.Font = ThemeHelper.BodyFont;
        dtpStartDate.Format = DateTimePickerFormat.Short;
        dtpStartDate.Location = new Point(2, 22);
        dtpStartDate.Name = "dtpStartDate";
        dtpStartDate.Size = new Size(108, 24);
        dtpStartDate.TabIndex = 1;
        dtpStartDate.ValueChanged += FilterChanged;
        // 
        // lblEndDate
        // 
        lblEndDate.AutoSize = true;
        lblEndDate.Font = ThemeHelper.CaptionFont;
        lblEndDate.ForeColor = ThemeHelper.TextSecondary;
        lblEndDate.Location = new Point(116, 4);
        lblEndDate.Name = "lblEndDate";
        lblEndDate.Size = new Size(34, 15);
        lblEndDate.TabIndex = 2;
        lblEndDate.Text = "Bitiş:";
        // 
        // dtpEndDate
        // 
        dtpEndDate.Font = ThemeHelper.BodyFont;
        dtpEndDate.Format = DateTimePickerFormat.Short;
        dtpEndDate.Location = new Point(116, 22);
        dtpEndDate.Name = "dtpEndDate";
        dtpEndDate.Size = new Size(108, 24);
        dtpEndDate.TabIndex = 3;
        dtpEndDate.ValueChanged += FilterChanged;
        // 
        // lblFilterType
        // 
        lblFilterType.AutoSize = true;
        lblFilterType.Font = ThemeHelper.CaptionFont;
        lblFilterType.ForeColor = ThemeHelper.TextSecondary;
        lblFilterType.Location = new Point(230, 4);
        lblFilterType.Name = "lblFilterType";
        lblFilterType.Size = new Size(27, 15);
        lblFilterType.TabIndex = 4;
        lblFilterType.Text = "Tip:";
        // 
        // cmbFilterType
        // 
        cmbFilterType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilterType.Font = ThemeHelper.BodyFont;
        cmbFilterType.FormattingEnabled = true;
        cmbFilterType.Location = new Point(230, 22);
        cmbFilterType.Name = "cmbFilterType";
        cmbFilterType.Size = new Size(92, 24);
        cmbFilterType.TabIndex = 5;
        cmbFilterType.SelectedIndexChanged += FilterChanged;
        // 
        // txtSearch
        // 
        txtSearch.BorderStyle = BorderStyle.FixedSingle;
        txtSearch.Font = ThemeHelper.BodyFont;
        txtSearch.Location = new Point(2, 50);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Ürün adı, SKU, personel veya not ara...";
        txtSearch.Size = new Size(320, 24);
        txtSearch.TabIndex = 6;
        txtSearch.TextChanged += FilterChanged;
        // 
        // btnRefresh
        // 
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.Location = new Point(432, 20);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(90, 30);
        btnRefresh.TabIndex = 7;
        btnRefresh.Text = "Yenile";
        btnRefresh.Click += btnRefresh_Click;
        // 
        // dgvTransactions
        // 
        dgvTransactions.Dock = DockStyle.Fill;
        dgvTransactions.Location = new Point(12, 101);
        dgvTransactions.Name = "dgvTransactions";
        dgvTransactions.Size = new Size(524, 455);
        dgvTransactions.TabIndex = 1;
        dgvTransactions.CellFormatting += dgvTransactions_CellFormatting;
        // 
        // StockTransactionsControl
        // 
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = ThemeHelper.CreamBackground;
        Controls.Add(grpHistory);
        Controls.Add(grpEntry);
        Name = "StockTransactionsControl";
        Padding = new Padding(16);
        Size = new Size(920, 600);
        grpEntry.ResumeLayout(false);
        grpEntry.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudUnitPrice).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
        grpHistory.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvTransactions).EndInit();
        pnlHistoryFilter.ResumeLayout(false);
        pnlHistoryFilter.PerformLayout();
        ResumeLayout(false);
    }

    #endregion
}
