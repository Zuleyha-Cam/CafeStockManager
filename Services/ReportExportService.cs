using System.Data;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Text;
using CafeStockManager.DataAccess;
using CafeStockManager.Models;
using CafeStockManager.Utils;
using MySqlConnector;

namespace CafeStockManager.Services;

/// <summary>
/// Supported report types for preview, CSV export, and PDF export.
/// </summary>
public enum ReportType
{
    CurrentAndLowStock,
    StockMovements,
    CategoryStockValue
}

/// <summary>
/// Structured tabular report payload shared by UI preview, CSV exporter, and PDF exporter.
/// </summary>
public sealed class ReportData
{
    public string Title { get; init; } = string.Empty;
    public string Subtitle { get; init; } = string.Empty;
    public DateTime GeneratedAt { get; init; } = DateTime.Now;
    public string SummaryText { get; init; } = string.Empty;
    public IReadOnlyList<string> Columns { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string[]> Rows { get; init; } = Array.Empty<string[]>();

    public int RowCount => Rows.Count;

    public DataTable ToDataTable()
    {
        var table = new DataTable();
        foreach (string col in Columns)
        {
            table.Columns.Add(col, typeof(string));
        }

        foreach (string[] row in Rows)
        {
            object[] values = new object[Columns.Count];
            for (int i = 0; i < Columns.Count; i++)
            {
                values[i] = i < row.Length ? row[i] : string.Empty;
            }
            table.Rows.Add(values);
        }

        return table;
    }
}

/// <summary>
/// Generates live inventory reports from cafestock_db and exports them to UTF-8 BOM CSV and PDF 1.4.
/// </summary>
public sealed class ReportExportService
{
    private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

    private readonly ProductRepository _productRepository;
    private readonly StockTransactionService _transactionService;
    private readonly DashboardService _dashboardService;

    public ReportExportService() : this(
        new ProductRepository(),
        new StockTransactionService(),
        new DashboardService())
    {
    }

    public ReportExportService(
        ProductRepository productRepository,
        StockTransactionService transactionService,
        DashboardService dashboardService)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        _transactionService = transactionService ?? throw new ArgumentNullException(nameof(transactionService));
        _dashboardService = dashboardService ?? throw new ArgumentNullException(nameof(dashboardService));
    }

    /// <summary>
    /// Builds the requested report from live MySQL data.
    /// </summary>
    public ReportData GenerateReport(ReportType reportType, DateTime? startDate = null, DateTime? endDate = null)
    {
        try
        {
            return reportType switch
            {
                ReportType.CurrentAndLowStock => BuildCurrentStockReport(),
                ReportType.StockMovements => BuildMovementsReport(startDate ?? DateTime.Today.AddDays(-30), endDate ?? DateTime.Today),
                ReportType.CategoryStockValue => BuildCategoryValueReport(),
                _ => throw new ArgumentOutOfRangeException(nameof(reportType), "Geçersiz rapor türü.")
            };
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, "Rapor oluşturulurken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Rapor oluşturulurken hata oluştu.", ex);
        }
    }

    private ReportData BuildCurrentStockReport()
    {
        List<Product> products = _productRepository.GetAll();
        int lowStockCount = products.Count(p => p.IsLowStock);
        decimal totalValue = products.Sum(p => p.CurrentStock * p.UnitPrice);

        var rows = products.Select(p => new[]
        {
            p.SKU,
            p.Name,
            p.CategoryName,
            p.SupplierName,
            p.CurrentStock.ToString("N2", TrCulture),
            p.MinStockLevel.ToString("N2", TrCulture),
            p.Unit,
            p.UnitPrice.ToString("C2", TrCulture),
            (p.CurrentStock * p.UnitPrice).ToString("C2", TrCulture),
            p.IsLowStock ? "KRİTİK" : "Normal"
        }).ToList();

        return new ReportData
        {
            Title = "Mevcut Stok & Kritik Ürün Raporu",
            Subtitle = "Tüm aktif ürünler ve minimum stok eşiği değerlendirmesi",
            GeneratedAt = DateTime.Now,
            SummaryText = $"Toplam Ürün: {products.Count}  |  Kritik Seviyede: {lowStockCount}  |  Toplam Stok Değeri: {totalValue.ToString("C2", TrCulture)}",
            Columns = ["SKU", "Ürün Adı", "Kategori", "Tedarikçi", "Mevcut", "Min.", "Birim", "Birim Fiyat", "Stok Değeri", "Durum"],
            Rows = rows
        };
    }

    private ReportData BuildMovementsReport(DateTime startDate, DateTime endDate)
    {
        DateTime effectiveStart = startDate.Date;
        DateTime effectiveEnd = endDate.Date < effectiveStart ? effectiveStart : endDate.Date;

        List<StockTransaction> transactions = _transactionService.GetFilteredTransactions(
            effectiveStart,
            effectiveEnd);

        decimal totalInQty = transactions.Where(t => t.TransactionType == "IN").Sum(t => t.Quantity);
        decimal totalOutQty = transactions.Where(t => t.TransactionType == "OUT").Sum(t => t.Quantity);
        decimal totalWasteQty = transactions.Where(t => t.TransactionType == "WASTE").Sum(t => t.Quantity);
        decimal totalWasteCost = transactions.Where(t => t.TransactionType == "WASTE").Sum(t => t.Quantity * t.UnitPrice);

        var rows = transactions.Select(t => new[]
        {
            t.Id.ToString(TrCulture),
            t.TransactionDate.ToString("dd.MM.yyyy HH:mm", TrCulture),
            t.ProductName,
            t.TransactionType,
            t.Quantity.ToString("N2", TrCulture),
            t.UnitPrice.ToString("C2", TrCulture),
            (t.Quantity * t.UnitPrice).ToString("C2", TrCulture),
            t.UserFullName,
            t.Notes
        }).ToList();

        return new ReportData
        {
            Title = "Stok Hareketleri Raporu",
            Subtitle = $"Tarih Aralığı: {effectiveStart:dd.MM.yyyy} - {effectiveEnd:dd.MM.yyyy}",
            GeneratedAt = DateTime.Now,
            SummaryText = $"Kayıt: {transactions.Count}  |  Giriş: {totalInQty:N2}  |  Çıkış: {totalOutQty:N2}  |  Fire: {totalWasteQty:N2} ({totalWasteCost.ToString("C2", TrCulture)})",
            Columns = ["ID", "Tarih", "Ürün Adı", "Tip", "Miktar", "Birim Fiyat", "Tutar", "Personel", "Açıklama"],
            Rows = rows
        };
    }

    private ReportData BuildCategoryValueReport()
    {
        DashboardSummary summary = _dashboardService.GetDashboardSummary();
        decimal totalValue = summary.TotalInventoryValue;

        var rows = summary.CategorySummaries.Select(c =>
        {
            decimal share = totalValue > 0 ? (c.TotalInventoryValue / totalValue) * 100m : 0m;
            return new[]
            {
                c.CategoryName,
                c.ProductCount.ToString(TrCulture),
                c.TotalStockQuantity.ToString("N2", TrCulture),
                c.TotalInventoryValue.ToString("C2", TrCulture),
                $"%{share:N1}"
            };
        }).ToList();

        return new ReportData
        {
            Title = "Kategori Bazlı Stok Değeri Raporu",
            Subtitle = "Kategorilere göre ürün adedi, stok miktarı ve envanter maliyet payı",
            GeneratedAt = DateTime.Now,
            SummaryText = $"Kategori Sayısı: {summary.CategorySummaries.Count}  |  Toplam Ürün: {summary.TotalProductsCount}  |  Toplam Değer: {totalValue.ToString("C2", TrCulture)}",
            Columns = ["Kategori Adı", "Ürün Sayısı", "Toplam Miktar", "Toplam Değer", "Pay (%)"],
            Rows = rows
        };
    }

    /// <summary>
    /// Exports report data to a UTF-8 BOM semicolon-delimited CSV file compatible with Turkish Microsoft Excel.
    /// </summary>
    public void ExportToCsv(ReportData report, string filePath)
    {
        ArgumentNullException.ThrowIfNull(report);
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Geçerli bir dosya yolu belirtilmelidir.", nameof(filePath));
        }

        try
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(';', report.Columns.Select(EscapeCsvField)));

            foreach (string[] row in report.Rows)
            {
                var padded = Enumerable.Range(0, report.Columns.Count)
                    .Select(i => i < row.Length ? EscapeCsvField(row[i]) : string.Empty);
                sb.AppendLine(string.Join(';', padded));
            }

            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"CSV dosyası kaydedilirken hata oluştu:\n{ex.Message}", ex);
        }
    }

    private static string EscapeCsvField(string? value)
    {
        string text = value ?? string.Empty;
        if (text.Contains(';') || text.Contains('"') || text.Contains('\r') || text.Contains('\n'))
        {
            return $"\"{text.Replace("\"", "\"\"")}\"";
        }
        return text;
    }

    /// <summary>
    /// Exports report data to a valid, multi-page A4 landscape PDF 1.4 document with full Turkish Unicode rendering.
    /// </summary>
    public void ExportToPdf(ReportData report, string filePath)
    {
        ArgumentNullException.ThrowIfNull(report);
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Geçerli bir dosya yolu belirtilmelidir.", nameof(filePath));
        }

        try
        {
            List<byte[]> pageJpegs = RenderReportPagesAsJpegs(report);
            WritePdfDocument(filePath, pageJpegs, pageWidthPt: 842, pageHeightPt: 595, pixelWidth: 1684, pixelHeight: 1190);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"PDF dosyası oluşturulurken hata oluştu:\n{ex.Message}", ex);
        }
    }

    private static List<byte[]> RenderReportPagesAsJpegs(ReportData report)
    {
        const int pageW = 1684; // A4 landscape at ~144 DPI
        const int pageH = 1190;
        const int marginX = 64;
        const int marginBottom = 64;
        const int rowHeight = 36;
        const int headerBarHeight = 40;

        var pages = new List<byte[]>();
        int colCount = Math.Max(1, report.Columns.Count);
        int tableWidth = pageW - (marginX * 2);
        int colWidth = tableWidth / colCount;

        int rowIndex = 0;
        int totalRows = report.Rows.Count;

        // First compute total pages
        int firstPageStartY = 235 + headerBarHeight;
        int firstPageRows = Math.Max(1, (pageH - marginBottom - 40 - firstPageStartY) / rowHeight);
        int nextPageStartY = 120 + headerBarHeight;
        int nextPageRows = Math.Max(1, (pageH - marginBottom - 40 - nextPageStartY) / rowHeight);

        int remaining = Math.Max(0, totalRows - firstPageRows);
        int totalPages = totalRows == 0 ? 1 : 1 + (int)Math.Ceiling(remaining / (double)nextPageRows);

        ImageCodecInfo jpegCodec = ImageCodecInfo.GetImageEncoders()
            .First(c => c.FormatID == ImageFormat.Jpeg.Guid);
        using var encoderParams = new EncoderParameters(1);
        encoderParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 90L);

        for (int pageNum = 1; pageNum <= totalPages; pageNum++)
        {
            using var bitmap = new Bitmap(pageW, pageH);
            using var g = Graphics.FromImage(bitmap);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.White);

            int cursorY = 48;

            if (pageNum == 1)
            {
                // Top cashmere header band
                using var headerBrush = new SolidBrush(ThemeHelper.EspressoDark);
                using var headerBorderPen = new Pen(ThemeHelper.SidebarActiveAccent, 2);
                g.FillRectangle(headerBrush, marginX, cursorY, tableWidth, 92);
                g.DrawLine(headerBorderPen, marginX, cursorY + 92, marginX + tableWidth, cursorY + 92);

                using var titleFont = new Font("Segoe UI", 22F, FontStyle.Bold);
                using var subFont = new Font("Segoe UI", 12F, FontStyle.Regular);
                using var metaFont = new Font("Segoe UI", 10.5F, FontStyle.Regular);

                TextRenderer.DrawText(
                    g,
                    $"CafeStockManager — {report.Title}",
                    titleFont,
                    new Rectangle(marginX + 20, cursorY + 12, tableWidth - 40, 38),
                    ThemeHelper.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                TextRenderer.DrawText(
                    g,
                    report.Subtitle,
                    subFont,
                    new Rectangle(marginX + 20, cursorY + 52, tableWidth - 300, 28),
                    ThemeHelper.TextSecondary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                TextRenderer.DrawText(
                    g,
                    $"Oluşturulma: {report.GeneratedAt:dd.MM.yyyy HH:mm}",
                    metaFont,
                    new Rectangle(pageW - marginX - 280, cursorY + 52, 260, 28),
                    ThemeHelper.TextSecondary,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

                cursorY += 108;

                // Summary bar
                using var summaryBrush = new SolidBrush(ThemeHelper.CreamBackground);
                using var summaryPen = new Pen(ThemeHelper.SubtleBorder, 1);
                var summaryRect = new Rectangle(marginX, cursorY, tableWidth, 44);
                g.FillRectangle(summaryBrush, summaryRect);
                g.DrawRectangle(summaryPen, summaryRect);

                using var summaryFont = new Font("Segoe UI", 11F, FontStyle.Bold);
                TextRenderer.DrawText(
                    g,
                    report.SummaryText,
                    summaryFont,
                    new Rectangle(marginX + 14, cursorY, tableWidth - 28, 44),
                    ThemeHelper.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                cursorY += 62;
            }
            else
            {
                using var contFont = new Font("Segoe UI", 13F, FontStyle.Bold);
                TextRenderer.DrawText(
                    g,
                    $"{report.Title} (Devam)",
                    contFont,
                    new Rectangle(marginX, cursorY, tableWidth, 36),
                    ThemeHelper.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                cursorY += 52;
            }

            // Table column header bar
            using var colHeaderBrush = new SolidBrush(ThemeHelper.RoastAccent);
            g.FillRectangle(colHeaderBrush, marginX, cursorY, tableWidth, headerBarHeight);

            using var colHeaderFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            for (int c = 0; c < colCount; c++)
            {
                var cellRect = new Rectangle(marginX + (c * colWidth) + 8, cursorY, colWidth - 16, headerBarHeight);
                TextRenderer.DrawText(
                    g,
                    report.Columns[c],
                    colHeaderFont,
                    cellRect,
                    Color.White,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }

            cursorY += headerBarHeight;

            // Table rows
            using var rowFont = new Font("Segoe UI", 10F, FontStyle.Regular);
            using var zebraBrush = new SolidBrush(ThemeHelper.AlternatingRowTint);
            using var gridPen = new Pen(ThemeHelper.SubtleBorder, 1);

            if (totalRows == 0)
            {
                TextRenderer.DrawText(
                    g,
                    "Seçilen kriterlere uygun kayıt bulunamadı.",
                    rowFont,
                    new Rectangle(marginX, cursorY + 20, tableWidth, 40),
                    ThemeHelper.TextSecondary,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            else
            {
                while (rowIndex < totalRows && cursorY + rowHeight <= pageH - marginBottom - 30)
                {
                    if (rowIndex % 2 == 1)
                    {
                        g.FillRectangle(zebraBrush, marginX, cursorY, tableWidth, rowHeight);
                    }

                    string[] row = report.Rows[rowIndex];
                    for (int c = 0; c < colCount; c++)
                    {
                        string val = c < row.Length ? row[c] : string.Empty;
                        var cellRect = new Rectangle(marginX + (c * colWidth) + 8, cursorY, colWidth - 16, rowHeight);
                        TextRenderer.DrawText(
                            g,
                            val,
                            rowFont,
                            cellRect,
                            ThemeHelper.TextPrimary,
                            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                    }

                    g.DrawLine(gridPen, marginX, cursorY + rowHeight, marginX + tableWidth, cursorY + rowHeight);
                    cursorY += rowHeight;
                    rowIndex++;
                }
            }

            // Footer
            using var footerFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            TextRenderer.DrawText(
                g,
                $"CafeStockManager Rapor Çıktısı  •  Sayfa {pageNum} / {totalPages}",
                footerFont,
                new Rectangle(marginX, pageH - marginBottom, tableWidth, 30),
                ThemeHelper.TextSecondary,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

            using var ms = new MemoryStream();
            bitmap.Save(ms, jpegCodec, encoderParams);
            pages.Add(ms.ToArray());
        }

        return pages;
    }

    /// <summary>
    /// Writes a standards-compliant PDF 1.4 file embedding rendered JPEG pages as XObject images.
    /// </summary>
    private static void WritePdfDocument(
        string filePath,
        IReadOnlyList<byte[]> pageJpegs,
        int pageWidthPt,
        int pageHeightPt,
        int pixelWidth,
        int pixelHeight)
    {
        using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
        var offsets = new List<long> { 0 }; // Object 0 is free

        void WriteAscii(string text)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(text);
            fs.Write(bytes, 0, bytes.Length);
        }

        int BeginObj()
        {
            offsets.Add(fs.Position);
            int objId = offsets.Count - 1;
            WriteAscii($"{objId} 0 obj\n");
            return objId;
        }

        void EndObj() => WriteAscii("endobj\n");

        WriteAscii("%PDF-1.4\n");
        fs.Write(new byte[] { 0x25, 0xE2, 0xE3, 0xCF, 0xD3, 0x0A });

        int catalogId = 1;
        int pagesId = 2;
        int firstPageRelatedObjId = 3;

        // Reserve object 1 (Catalog) and object 2 (Pages) by writing them in order
        // For each page i: 3 objects => Page, ContentStream, ImageXObject
        var pageObjectIds = new List<int>();
        for (int i = 0; i < pageJpegs.Count; i++)
        {
            pageObjectIds.Add(firstPageRelatedObjId + (i * 3));
        }

        // Obj 1: Catalog
        BeginObj();
        WriteAscii($"<< /Type /Catalog /Pages {pagesId} 0 R >>\n");
        EndObj();

        // Obj 2: Pages
        BeginObj();
        string kidsList = string.Join(" ", pageObjectIds.Select(id => $"{id} 0 R"));
        WriteAscii($"<< /Type /Pages /Kids [ {kidsList} ] /Count {pageObjectIds.Count} >>\n");
        EndObj();

        // Per-page objects
        for (int i = 0; i < pageJpegs.Count; i++)
        {
            int pageObjId = firstPageRelatedObjId + (i * 3);
            int contentObjId = pageObjId + 1;
            int imageObjId = pageObjId + 2;
            byte[] jpegBytes = pageJpegs[i];

            string contentStream = $"q\n{pageWidthPt} 0 0 {pageHeightPt} 0 0 cm\n/Im1 Do\nQ\n";
            byte[] contentBytes = Encoding.ASCII.GetBytes(contentStream);

            // Page Object
            BeginObj();
            WriteAscii($"<< /Type /Page /Parent {pagesId} 0 R /MediaBox [0 0 {pageWidthPt} {pageHeightPt}] ");
            WriteAscii($"/Resources << /XObject << /Im1 {imageObjId} 0 R >> >> /Contents {contentObjId} 0 R >>\n");
            EndObj();

            // Content Stream Object
            BeginObj();
            WriteAscii($"<< /Length {contentBytes.Length} >>\nstream\n");
            fs.Write(contentBytes, 0, contentBytes.Length);
            WriteAscii("\nendstream\n");
            EndObj();

            // Image XObject
            BeginObj();
            WriteAscii($"<< /Type /XObject /Subtype /Image /Width {pixelWidth} /Height {pixelHeight} ");
            WriteAscii($"/ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {jpegBytes.Length} >>\nstream\n");
            fs.Write(jpegBytes, 0, jpegBytes.Length);
            WriteAscii("\nendstream\n");
            EndObj();
        }

        // Cross-reference table
        long xrefStart = fs.Position;
        WriteAscii($"xref\n0 {offsets.Count}\n");
        WriteAscii("0000000000 65535 f \n");
        for (int i = 1; i < offsets.Count; i++)
        {
            WriteAscii($"{offsets[i]:D10} 00000 n \n");
        }

        WriteAscii($"trailer\n<< /Size {offsets.Count} /Root {catalogId} 0 R >>\n");
        WriteAscii($"startxref\n{xrefStart}\n%%EOF\n");
    }
}
