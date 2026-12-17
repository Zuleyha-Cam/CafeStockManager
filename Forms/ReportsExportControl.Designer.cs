#nullable enable
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

partial class ReportsExportControl
{
    private System.ComponentModel.IContainer? components = null;
    private RoundedPanel pnlTopControls = null!;
    private Panel pnlTopSpacer = null!;
    private Label lblReportType = null!;
    private ComboBox cmbReportType = null!;
    private Label lblStartDate = null!;
    private DateTimePicker dtpStartDate = null!;
    private Label lblEndDate = null!;
    private DateTimePicker dtpEndDate = null!;
    private RoundedButton btnGenerate = null!;
    private RoundedButton btnExportCsv = null!;
    private RoundedButton btnExportPdf = null!;

    private RoundedPanel pnlSummary = null!;
    private Panel pnlSummarySpacer = null!;
    private Label lblSummaryTitle = null!;
    private Label lblSummary = null!;

    private RoundedPanel grpPreview = null!;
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
        pnlTopControls = new RoundedPanel();
        pnlTopSpacer = new Panel();
        btnExportPdf = new RoundedButton();
        btnExportCsv = new RoundedButton();
        btnGenerate = new RoundedButton();
        dtpEndDate = new DateTimePicker();
        lblEndDate = new Label();
        dtpStartDate = new DateTimePicker();
        lblStartDate = new Label();
        cmbReportType = new ComboBox();
        lblReportType = new Label();
        pnlSummary = new RoundedPanel();
        pnlSummarySpacer = new Panel();
        lblSummary = new Label();
        lblSummaryTitle = new Label();
        grpPreview = new RoundedPanel();
        dgvReportPreview = new DataGridView();
        pnlTopControls.SuspendLayout();
        pnlSummary.SuspendLayout();
        grpPreview.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvReportPreview).BeginInit();
        SuspendLayout();
        // 
        // pnlTopControls
        // 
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
        pnlTopControls.Size = new Size(888, 76);
        pnlTopControls.TabIndex = 0;
        // 
        // lblReportType
        // 
        lblReportType.AutoSize = true;
        lblReportType.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblReportType.ForeColor = Color.FromArgb(104, 91, 83);
        lblReportType.Location = new Point(16, 10);
        lblReportType.Name = "lblReportType";
        lblReportType.Size = new Size(68, 15);
        lblReportType.TabIndex = 0;
        lblReportType.Text = "Rapor Türü:";
        // 
        // cmbReportType
        // 
        cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbReportType.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        cmbReportType.FormattingEnabled = true;
        cmbReportType.Location = new Point(16, 28);
        cmbReportType.Name = "cmbReportType";
        cmbReportType.Size = new Size(230, 25);
        cmbReportType.TabIndex = 1;
        cmbReportType.SelectedIndexChanged += cmbReportType_SelectedIndexChanged;
        // 
        // lblStartDate
        // 
        lblStartDate.AutoSize = true;
        lblStartDate.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblStartDate.ForeColor = Color.FromArgb(104, 91, 83);
        lblStartDate.Location = new Point(258, 10);
        lblStartDate.Name = "lblStartDate";
        lblStartDate.Size = new Size(55, 15);
        lblStartDate.TabIndex = 2;
        lblStartDate.Text = "Başlangıç:";
        // 
        // dtpStartDate
        // 
        dtpStartDate.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        dtpStartDate.Format = DateTimePickerFormat.Short;
        dtpStartDate.Location = new Point(258, 28);
        dtpStartDate.Name = "dtpStartDate";
        dtpStartDate.Size = new Size(106, 25);
        dtpStartDate.TabIndex = 3;
        // 
        // lblEndDate
        // 
        lblEndDate.AutoSize = true;
        lblEndDate.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblEndDate.ForeColor = Color.FromArgb(104, 91, 83);
        lblEndDate.Location = new Point(374, 10);
        lblEndDate.Name = "lblEndDate";
        lblEndDate.Size = new Size(34, 15);
        lblEndDate.TabIndex = 4;
        lblEndDate.Text = "Bitiş:";
        // 
        // dtpEndDate
        // 
        dtpEndDate.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        dtpEndDate.Format = DateTimePickerFormat.Short;
        dtpEndDate.Location = new Point(374, 28);
        dtpEndDate.Name = "dtpEndDate";
        dtpEndDate.Size = new Size(106, 25);
        dtpEndDate.TabIndex = 5;
        // 
        // btnGenerate
        // 
        btnGenerate.Location = new Point(496, 22);
        btnGenerate.Name = "btnGenerate";
        btnGenerate.Size = new Size(124, 34);
        btnGenerate.TabIndex = 6;
        btnGenerate.Text = "↻ Rapor Oluştur";
        btnGenerate.Click += btnGenerate_Click;
        // 
        // btnExportCsv
        // 
        btnExportCsv.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExportCsv.Location = new Point(628, 22);
        btnExportCsv.Name = "btnExportCsv";
        btnExportCsv.Size = new Size(144, 34);
        btnExportCsv.TabIndex = 7;
        btnExportCsv.Text = "↓ Excel (CSV)";
        btnExportCsv.Click += btnExportCsv_Click;
        // 
        // btnExportPdf
        // 
        btnExportPdf.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExportPdf.Location = new Point(780, 22);
        btnExportPdf.Name = "btnExportPdf";
        btnExportPdf.Size = new Size(100, 34);
        btnExportPdf.TabIndex = 8;
        btnExportPdf.Text = "↓ PDF";
        btnExportPdf.Click += btnExportPdf_Click;
        // 
        // pnlTopSpacer
        // 
        pnlTopSpacer.BackColor = Color.FromArgb(235, 242, 236);
        pnlTopSpacer.Dock = DockStyle.Top;
        pnlTopSpacer.Location = new Point(16, 92);
        pnlTopSpacer.Name = "pnlTopSpacer";
        pnlTopSpacer.Size = new Size(888, 12);
        pnlTopSpacer.TabIndex = 3;
        // 
        // pnlSummary
        // 
        pnlSummary.Controls.Add(lblSummary);
        pnlSummary.Controls.Add(lblSummaryTitle);
        pnlSummary.Dock = DockStyle.Top;
        pnlSummary.Location = new Point(16, 104);
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Padding = new Padding(16, 10, 16, 10);
        pnlSummary.Size = new Size(888, 62);
        pnlSummary.TabIndex = 1;
        // 
        // lblSummaryTitle
        // 
        lblSummaryTitle.AutoSize = true;
        lblSummaryTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblSummaryTitle.ForeColor = Color.FromArgb(104, 91, 83);
        lblSummaryTitle.Location = new Point(16, 10);
        lblSummaryTitle.Name = "lblSummaryTitle";
        lblSummaryTitle.Size = new Size(76, 15);
        lblSummaryTitle.TabIndex = 0;
        lblSummaryTitle.Text = "Rapor Özeti";
        // 
        // lblSummary
        // 
        lblSummary.AutoSize = true;
        lblSummary.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblSummary.ForeColor = Color.FromArgb(46, 37, 32);
        lblSummary.Location = new Point(16, 30);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(16, 17);
        lblSummary.TabIndex = 1;
        lblSummary.Text = "-";
        // 
        // pnlSummarySpacer
        // 
        pnlSummarySpacer.BackColor = Color.FromArgb(235, 242, 236);
        pnlSummarySpacer.Dock = DockStyle.Top;
        pnlSummarySpacer.Location = new Point(16, 166);
        pnlSummarySpacer.Name = "pnlSummarySpacer";
        pnlSummarySpacer.Size = new Size(888, 12);
        pnlSummarySpacer.TabIndex = 4;
        // 
        // grpPreview
        // 
        grpPreview.Controls.Add(dgvReportPreview);
        grpPreview.Dock = DockStyle.Fill;
        grpPreview.Location = new Point(16, 178);
        grpPreview.Name = "grpPreview";
        grpPreview.Padding = new Padding(14, 46, 14, 14);
        grpPreview.Size = new Size(888, 406);
        grpPreview.TabIndex = 2;
        grpPreview.Text = "Rapor Önizleme";
        // 
        // dgvReportPreview
        // 
        dgvReportPreview.Dock = DockStyle.Fill;
        dgvReportPreview.Location = new Point(14, 46);
        dgvReportPreview.Name = "dgvReportPreview";
        dgvReportPreview.Size = new Size(860, 346);
        dgvReportPreview.TabIndex = 0;
        dgvReportPreview.CellFormatting += dgvReportPreview_CellFormatting;
        // 
        // ReportsExportControl
        // 
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(235, 242, 236);
        Controls.Add(grpPreview);
        Controls.Add(pnlSummarySpacer);
        Controls.Add(pnlSummary);
        Controls.Add(pnlTopSpacer);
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
