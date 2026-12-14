using CafeStockManager.Services;
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

/// <summary>
/// Module 5 (Raporlar & Dışa Aktarma) control providing report previews,
/// UTF-8 BOM CSV export for Excel, and formatted PDF export.
/// </summary>
public partial class ReportsExportControl : UserControl
{
    private readonly ReportExportService _reportService;
    private ReportData? _currentReport;

    public ReportsExportControl() : this(new ReportExportService())
    {
    }

    public ReportsExportControl(ReportExportService reportService)
    {
        _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));

        InitializeComponent();
        ApplyTheme();
        ConfigureControls();
        GenerateCurrentReport();
    }

    private void ApplyTheme()
    {
        ThemeHelper.StylePrimaryButton(btnGenerate);
        ThemeHelper.StyleSecondaryButton(btnExportCsv);
        ThemeHelper.StyleSecondaryButton(btnExportPdf);
        ThemeHelper.StyleDataGridView(dgvReportPreview);

        // Keep top action controls aligned cleanly even when resized
        pnlTopControls.Resize += (_, _) => PositionTopButtons();
        PositionTopButtons();
    }

    private void PositionTopButtons()
    {
        int rightMargin = 16;
        btnExportPdf.Location = new Point(pnlTopControls.ClientSize.Width - btnExportPdf.Width - rightMargin, 30);
        btnExportCsv.Location = new Point(btnExportPdf.Left - btnExportCsv.Width - 8, 30);
        btnGenerate.Location = new Point(Math.Max(556, btnExportCsv.Left - btnGenerate.Width - 10), 29);
    }

    private void ConfigureControls()
    {
        dtpStartDate.Value = DateTime.Today.AddDays(-30);
        dtpEndDate.Value = DateTime.Today;

        cmbReportType.DataSource = new List<ReportTypeItem>
        {
            new(ReportType.CurrentAndLowStock, "Mevcut Stok & Kritik Ürün Raporu"),
            new(ReportType.StockMovements, "Stok Hareketleri Raporu (Tarih Aralıklı)"),
            new(ReportType.CategoryStockValue, "Kategori Bazlı Stok Değeri Raporu")
        };
        cmbReportType.DisplayMember = nameof(ReportTypeItem.Label);
        cmbReportType.ValueMember = nameof(ReportTypeItem.Type);
        cmbReportType.SelectedIndex = 0;

        UpdateDateFilterState();
    }

    private void UpdateDateFilterState()
    {
        bool isMovements = cmbReportType.SelectedItem is ReportTypeItem item &&
                           item.Type == ReportType.StockMovements;
        dtpStartDate.Enabled = isMovements;
        dtpEndDate.Enabled = isMovements;
    }

    public void GenerateCurrentReport()
    {
        if (cmbReportType.SelectedItem is not ReportTypeItem selected)
        {
            return;
        }

        try
        {
            _currentReport = _reportService.GenerateReport(
                selected.Type,
                dtpStartDate.Value.Date,
                dtpEndDate.Value.Date);

            lblSummaryTitle.Text = $"{_currentReport.Title} • Oluşturulma: {_currentReport.GeneratedAt:dd.MM.yyyy HH:mm}";
            lblSummary.Text = _currentReport.SummaryText;
            grpPreview.Text = $"Rapor Önizleme ({_currentReport.RowCount} satır)";

            dgvReportPreview.DataSource = null;
            dgvReportPreview.DataSource = _currentReport.ToDataTable();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Rapor oluşturulurken hata oluştu:\n{ex.Message}",
                "CafeStockManager - Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void cmbReportType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateDateFilterState();
        GenerateCurrentReport();
    }

    private void btnGenerate_Click(object? sender, EventArgs e)
    {
        GenerateCurrentReport();
    }

    private void btnExportCsv_Click(object? sender, EventArgs e)
    {
        if (_currentReport is null)
        {
            GenerateCurrentReport();
        }

        if (_currentReport is null)
        {
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Excel (CSV) Olarak Kaydet",
            Filter = "CSV Dosyası (*.csv)|*.csv",
            DefaultExt = "csv",
            FileName = BuildDefaultFileName(_currentReport.Title, "csv")
        };

        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            _reportService.ExportToCsv(_currentReport, dialog.FileName);
            MessageBox.Show(
                $"Rapor CSV olarak başarıyla kaydedildi:\n{dialog.FileName}",
                "Dışa Aktarma Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Dışa Aktarma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnExportPdf_Click(object? sender, EventArgs e)
    {
        if (_currentReport is null)
        {
            GenerateCurrentReport();
        }

        if (_currentReport is null)
        {
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "PDF Olarak Kaydet",
            Filter = "PDF Dosyası (*.pdf)|*.pdf",
            DefaultExt = "pdf",
            FileName = BuildDefaultFileName(_currentReport.Title, "pdf")
        };

        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            _reportService.ExportToPdf(_currentReport, dialog.FileName);
            MessageBox.Show(
                $"Rapor PDF olarak başarıyla kaydedildi:\n{dialog.FileName}",
                "Dışa Aktarma Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Dışa Aktarma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string BuildDefaultFileName(string title, string ext)
    {
        string safeTitle = string.Concat(title.Select(ch => char.IsLetterOrDigit(ch) ? ch : '_'));
        return $"CafeStock_{safeTitle}_{DateTime.Now:yyyyMMdd_HHmm}.{ext}";
    }

    private void dgvReportPreview_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvReportPreview.Rows.Count)
        {
            return;
        }

        if (!dgvReportPreview.Columns.Contains("Durum"))
        {
            return;
        }

        object? statusValue = dgvReportPreview.Rows[e.RowIndex].Cells["Durum"].Value;
        if (string.Equals(statusValue?.ToString(), "KRİTİK", StringComparison.OrdinalIgnoreCase))
        {
            e.CellStyle ??= new DataGridViewCellStyle();
            e.CellStyle.BackColor = Color.FromArgb(255, 234, 236);
            e.CellStyle.SelectionBackColor = Color.FromArgb(252, 210, 214);
            if (dgvReportPreview.Columns[e.ColumnIndex].Name == "Durum")
            {
                e.CellStyle.ForeColor = ThemeHelper.DangerRed;
                e.CellStyle.Font = ThemeHelper.BodyBoldFont;
            }
        }
    }

    private sealed class ReportTypeItem
    {
        public ReportType Type { get; }
        public string Label { get; }

        public ReportTypeItem(ReportType type, string label)
        {
            Type = type;
            Label = label;
        }
    }
}
