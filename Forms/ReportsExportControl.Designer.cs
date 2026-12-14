#nullable enable
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

partial class ReportsExportControl
{
    private System.ComponentModel.IContainer? components = null;
    private Panel pnlTopControls = null!;
    private Label lblReportType = null!;
    private ComboBox cmbReportType = null!;
    private Label lblStartDate = null!;
    private DateTimePicker dtpStartDate = null!;
    private Label lblEndDate = null!;
    private DateTimePicker dtpEndDate = null!;
    private Button btnGenerate = null!;
    private Button btnExportCsv = null!;
    private Button btnExportPdf = null!;

    private Panel pnlSummary = null!;
    private Label lblSummaryTitle = null!;
    private Label lblSummary = null!;

    private GroupBox grpPreview = null!;
    private DataGridView dgvReportPreview = null!;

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
        pnlTopControls = new Panel();
        btnExportPdf = new Button();
        btnExportCsv = new Button();
        btnGenerate = new Button();
        dtpEndDate = new DateTimePicker();
        lblEndDate = new Label();
        dtpStartDate = new DateTimePicker();
        lblStartDate = new Label();
        cmbReportType = new ComboBox();
        lblReportType = new Label();
        pnlSummary = new Panel();
        lblSummary = new Label();
        lblSummaryTitle = new Label();
        grpPreview = new GroupBox();
        dgvReportPreview = new DataGridView();
        pnlTopControls.SuspendLayout();
        pnlSummary.SuspendLayout();
        grpPreview.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvReportPreview).BeginInit();
        SuspendLayout();
        // 
        // pnlTopControls
        // 
        pnlTopControls.BackColor = ThemeHelper.CardSurface;
        pnlTopControls.BorderStyle = BorderStyle.FixedSingle;
        pnlTopControls.Controls.Add(btnExportPdf);
        pnlTopControls.Controls.Add(btnExportCsv);
        pnlTopControls.Controls.Add(btnGenerate);
        pnlTopControls.Controls.Add(dtpEndDate);
        pnlTopControls.Controls.Add(lblEndDate);
        pnlTopControls.Controls.Add(dtpStartDate);
        pnlTopControls.Controls.Add(lblStartDate);
        pnlTopControls.Controls.Add(cmbReportType);
        pnlTopControls.Controls.Add(lblReportType);
        pnlTopControls.Dock = DockStyle.Top;
        pnlTopControls.Location = new Point(16, 16);
        pnlTopControls.Name = "pnlTopControls";
        pnlTopControls.Size = new Size(888, 96);
        pnlTopControls.TabIndex = 0;
        // 
        // lblReportType
        // 
        lblReportType.AutoSize = true;
        lblReportType.Font = ThemeHelper.BodyBoldFont;
        lblReportType.ForeColor = ThemeHelper.TextPrimary;
        lblReportType.Location = new Point(16, 14);
        lblReportType.Name = "lblReportType";
        lblReportType.Size = new Size(84, 17);
        lblReportType.TabIndex = 0;
        lblReportType.Text = "Rapor Türü:";
        // 
        // cmbReportType
        // 
        cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbReportType.Font = ThemeHelper.BodyFont;
        cmbReportType.FormattingEnabled = true;
        cmbReportType.Location = new Point(16, 34);
        cmbReportType.Name = "cmbReportType";
        cmbReportType.Size = new Size(276, 24);
        cmbReportType.TabIndex = 1;
        cmbReportType.SelectedIndexChanged += cmbReportType_SelectedIndexChanged;
        // 
        // lblStartDate
        // 
        lblStartDate.AutoSize = true;
        lblStartDate.Font = ThemeHelper.BodyBoldFont;
        lblStartDate.ForeColor = ThemeHelper.TextPrimary;
        lblStartDate.Location = new Point(308, 14);
        lblStartDate.Name = "lblStartDate";
        lblStartDate.Size = new Size(68, 17);
        lblStartDate.TabIndex = 2;
        lblStartDate.Text = "Başlangıç:";
        // 
        // dtpStartDate
        // 
        dtpStartDate.Font = ThemeHelper.BodyFont;
        dtpStartDate.Format = DateTimePickerFormat.Short;
        dtpStartDate.Location = new Point(308, 34);
        dtpStartDate.Name = "dtpStartDate";
        dtpStartDate.Size = new Size(112, 24);
        dtpStartDate.TabIndex = 3;
        // 
        // lblEndDate
        // 
        lblEndDate.AutoSize = true;
        lblEndDate.Font = ThemeHelper.BodyBoldFont;
        lblEndDate.ForeColor = ThemeHelper.TextPrimary;
        lblEndDate.Location = new Point(430, 14);
        lblEndDate.Name = "lblEndDate";
        lblEndDate.Size = new Size(41, 17);
        lblEndDate.TabIndex = 4;
        lblEndDate.Text = "Bitiş:";
        // 
        // dtpEndDate
        // 
        dtpEndDate.Font = ThemeHelper.BodyFont;
        dtpEndDate.Format = DateTimePickerFormat.Short;
        dtpEndDate.Location = new Point(430, 34);
        dtpEndDate.Name = "dtpEndDate";
        dtpEndDate.Size = new Size(112, 24);
        dtpEndDate.TabIndex = 5;
        // 
        // btnGenerate
        // 
        btnGenerate.Location = new Point(558, 28);
        btnGenerate.Name = "btnGenerate";
        btnGenerate.Size = new Size(118, 34);
        btnGenerate.TabIndex = 6;
        btnGenerate.Text = "Rapor Oluştur";
        btnGenerate.Click += btnGenerate_Click;
        // 
        // btnExportCsv
        // 
        btnExportCsv.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExportCsv.Location = new Point(620, 56);
        btnExportCsv.Name = "btnExportCsv";
        btnExportCsv.Size = new Size(146, 32);
        btnExportCsv.TabIndex = 7;
        btnExportCsv.Text = "Excel'e Aktar (CSV)";
        btnExportCsv.Click += btnExportCsv_Click;
        // 
        // btnExportPdf
        // 
        btnExportPdf.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExportPdf.Location = new Point(774, 56);
        btnExportPdf.Name = "btnExportPdf";
        btnExportPdf.Size = new Size(100, 32);
        btnExportPdf.TabIndex = 8;
        btnExportPdf.Text = "PDF'e Aktar";
        btnExportPdf.Click += btnExportPdf_Click;
        // 
        // pnlSummary
        // 
        pnlSummary.BackColor = ThemeHelper.CardSurface;
        pnlSummary.BorderStyle = BorderStyle.FixedSingle;
        pnlSummary.Controls.Add(lblSummary);
        pnlSummary.Controls.Add(lblSummaryTitle);
        pnlSummary.Dock = DockStyle.Top;
        pnlSummary.Location = new Point(16, 112);
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Padding = new Padding(16, 10, 16, 10);
        pnlSummary.Size = new Size(888, 62);
        pnlSummary.TabIndex = 1;
        // 
        // lblSummaryTitle
        // 
        lblSummaryTitle.AutoSize = true;
        lblSummaryTitle.Font = ThemeHelper.CaptionFont;
        lblSummaryTitle.ForeColor = ThemeHelper.TextSecondary;
        lblSummaryTitle.Location = new Point(16, 10);
        lblSummaryTitle.Name = "lblSummaryTitle";
        lblSummaryTitle.Size = new Size(76, 15);
        lblSummaryTitle.TabIndex = 0;
        lblSummaryTitle.Text = "Rapor Özeti";
        // 
        // lblSummary
        // 
        lblSummary.AutoSize = true;
        lblSummary.Font = ThemeHelper.BodyBoldFont;
        lblSummary.ForeColor = ThemeHelper.TextPrimary;
        lblSummary.Location = new Point(16, 30);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(16, 17);
        lblSummary.TabIndex = 1;
        lblSummary.Text = "-";
        // 
        // grpPreview
        // 
        grpPreview.BackColor = ThemeHelper.CardSurface;
        grpPreview.Controls.Add(dgvReportPreview);
        grpPreview.Dock = DockStyle.Fill;
        grpPreview.Font = ThemeHelper.SubtitleFont;
        grpPreview.ForeColor = ThemeHelper.TextPrimary;
        grpPreview.Location = new Point(16, 174);
        grpPreview.Name = "grpPreview";
        grpPreview.Padding = new Padding(12);
        grpPreview.Size = new Size(888, 410);
        grpPreview.TabIndex = 2;
        grpPreview.TabStop = false;
        grpPreview.Text = "Rapor Önizleme";
        // 
        // dgvReportPreview
        // 
        dgvReportPreview.Dock = DockStyle.Fill;
        dgvReportPreview.Location = new Point(12, 26);
        dgvReportPreview.Name = "dgvReportPreview";
        dgvReportPreview.Size = new Size(864, 372);
        dgvReportPreview.TabIndex = 0;
        dgvReportPreview.CellFormatting += dgvReportPreview_CellFormatting;
        // 
        // ReportsExportControl
        // 
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = ThemeHelper.CreamBackground;
        Controls.Add(grpPreview);
        Controls.Add(pnlSummary);
        Controls.Add(pnlTopControls);
        Name = "ReportsExportControl";
        Padding = new Padding(16);
        Size = new Size(920, 600);
        pnlTopControls.ResumeLayout(false);
        pnlTopControls.PerformLayout();
        pnlSummary.ResumeLayout(false);
        pnlSummary.PerformLayout();
        grpPreview.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvReportPreview).EndInit();
        ResumeLayout(false);
    }

    #endregion
}
