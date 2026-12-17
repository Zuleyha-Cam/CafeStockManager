using System.Globalization;
using CafeStockManager.DataAccess;
using CafeStockManager.Models;
using CafeStockManager.Services;
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

/// <summary>
/// Modül 4 (Stok Hareketleri) kontrolüdür; hem Admin hem Staff kullanıcılarının atomik olarak
/// Giriş (IN), Çıkış (OUT) ve Fire (WASTE) hareketi kaydetmesini ve geçmişi filtrelemesini sağlar.
/// </summary>
public partial class StockTransactionsControl : UserControl
{
    private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

    private readonly ProductRepository _productRepository;
    private readonly StockTransactionService _transactionService;
    private bool _isInitializing;

    public StockTransactionsControl() : this(new ProductRepository(), new StockTransactionService())
    {
    }

    public StockTransactionsControl(
        ProductRepository productRepository,
        StockTransactionService transactionService)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        _transactionService = transactionService ?? throw new ArgumentNullException(nameof(transactionService));

        InitializeComponent();
        ApplyTheme();
        ConfigureControls();
        ConfigureGridColumns();
        LoadProductsDropdown();
        LoadTransactionHistory();
    }

    #region Tema ve Kontrol Yapılandırması

    private void ApplyTheme()
    {
        ThemeHelper.StyleCardPanel(grpEntry);
        ThemeHelper.StyleCardPanel(grpHistory);
        ThemeHelper.StylePrimaryButton(btnSaveMovement);
        ThemeHelper.StyleRefreshButton(btnRefresh);
        ThemeHelper.StyleDataGridView(dgvTransactions);
        ThemeHelper.ApplyInputFocusFeedback(this);
    }

    // Başlangıç tarihi, bitiş tarihi ve hareket tipi filtrelerini ilk açılış değerlerine ayarlar.
    private void ConfigureControls()
    {
        _isInitializing = true;
        try
        {
            dtpTransactionDate.Value = DateTime.Now;
            dtpStartDate.Value = DateTime.Today.AddDays(-30);
            dtpEndDate.Value = DateTime.Today;

            cmbFilterType.Items.Clear();
            cmbFilterType.Items.AddRange(["Tümü", "IN", "OUT", "WASTE"]);
            cmbFilterType.SelectedIndex = 0;
        }
        finally
        {
            _isInitializing = false;
        }
    }

    private void ConfigureGridColumns()
    {
        dgvTransactions.AutoGenerateColumns = false;
        dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvTransactions.Columns.Clear();

        dgvTransactions.Columns.AddRange(
            ThemeHelper.CreateGridColumn("colId", "ID", nameof(StockTransaction.Id), 38, 32),
            ThemeHelper.CreateGridColumn("colDate", "Tarih", nameof(StockTransaction.TransactionDate), 105, 95, "dd.MM.yyyy HH:mm"),
            ThemeHelper.CreateGridColumn("colProduct", "Ürün", nameof(StockTransaction.ProductName), 120, 135),
            ThemeHelper.CreateGridColumn("colType", "Tip", nameof(StockTransaction.TransactionType), 54, 50),
            ThemeHelper.CreateGridColumn("colQty", "Miktar", nameof(StockTransaction.Quantity), 58, 55, "N2", TrCulture, DataGridViewContentAlignment.MiddleRight),
            ThemeHelper.CreateGridColumn("colPrice", "Birim Fiyat", nameof(StockTransaction.UnitPrice), 74, 70, "C2", TrCulture, DataGridViewContentAlignment.MiddleRight),
            ThemeHelper.CreateGridColumn("colUser", "Personel", nameof(StockTransaction.UserFullName), 90, 88),
            ThemeHelper.CreateGridColumn("colNotes", "Açıklama", nameof(StockTransaction.Notes), 110, 125)
        );
    }

    #endregion

    #region Veri Yükleme ve Filtreleme

    /// <summary>
    /// Ürün seçim kutusunu güncel stok miktarlarıyla birlikte yükler ve isteğe bağlı olarak seçili ürünü korur.
    /// </summary>
    public void LoadProductsDropdown(int? preserveProductId = null)
    {
        try
        {
            List<Product> products = _productRepository.GetAll();
            var items = products.Select(p => new ProductComboItem(p)).ToList();

            cmbProduct.DataSource = null;
            cmbProduct.DataSource = items;
            cmbProduct.DisplayMember = nameof(ProductComboItem.DisplayText);
            cmbProduct.ValueMember = nameof(ProductComboItem.Id);

            if (preserveProductId.HasValue)
            {
                int idx = items.FindIndex(i => i.Id == preserveProductId.Value);
                if (idx >= 0)
                {
                    cmbProduct.SelectedIndex = idx;
                }
            }

            UpdateSelectedProductDetails();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ürün listesi yüklenirken hata oluştu:\n{ex.Message}", "CafeStockManager - Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Seçilen tarih aralığı, hareket tipi ve arama metnine göre stok hareket geçmişi tablosunu yeniler.
    /// </summary>
    public void LoadTransactionHistory()
    {
        try
        {
            DateTime startDate = dtpStartDate.Value.Date;
            DateTime endDate = dtpEndDate.Value.Date < startDate ? startDate : dtpEndDate.Value.Date;

            List<StockTransaction> transactions = _transactionService.GetFilteredTransactions(
                startDate,
                endDate,
                cmbFilterType.SelectedItem?.ToString(),
                txtSearch.Text.Trim());

            dgvTransactions.DataSource = null;
            dgvTransactions.DataSource = transactions;
            grpHistory.Text = $"Stok Hareket Geçmişi ({transactions.Count} kayıt)";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Stok hareketleri yüklenirken hata oluştu:\n{ex.Message}", "CafeStockManager - Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void cmbProduct_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateSelectedProductDetails();
    }

    // Seçilen ürünün güncel stok bilgisini, kritik durum rengini ve birim fiyatını arayüze yansıtır.
    private void UpdateSelectedProductDetails()
    {
        if (cmbProduct.SelectedItem is ProductComboItem item)
        {
            Product p = item.Product;
            lblCurrentStockInfo.Text = $"Mevcut Stok: {p.CurrentStock:N2} {p.Unit}  (Min: {p.MinStockLevel:N2} {p.Unit})";
            lblCurrentStockInfo.ForeColor = p.IsLowStock ? ThemeHelper.DangerRed : ThemeHelper.InfoBlue;
            nudUnitPrice.Value = Math.Clamp(p.UnitPrice, nudUnitPrice.Minimum, nudUnitPrice.Maximum);
        }
        else
        {
            lblCurrentStockInfo.Text = "Mevcut Stok: -";
            lblCurrentStockInfo.ForeColor = ThemeHelper.TextSecondary;
        }
    }

    // Tarih, hareket tipi veya arama filtresi değiştiğinde geçmiş tablosunu otomatik yeniler.
    private void FilterChanged(object? sender, EventArgs e)
    {
        if (!_isInitializing)
        {
            LoadTransactionHistory();
        }
    }

    // Ürün stok listesini ve hareket tablosunu manuel olarak yeniler.
    private void btnRefresh_Click(object? sender, EventArgs e)
    {
        int? selectedId = (cmbProduct.SelectedItem as ProductComboItem)?.Id;
        LoadProductsDropdown(selectedId);
        LoadTransactionHistory();
    }

    // Hareket tipi (IN/OUT/WASTE) hücresini anlamına uygun renkle vurgular.
    private void dgvTransactions_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvTransactions.Rows.Count)
        {
            return;
        }

        if (dgvTransactions.Rows[e.RowIndex].DataBoundItem is not StockTransaction tx ||
            dgvTransactions.Columns[e.ColumnIndex].Name != "colType")
        {
            return;
        }

        e.CellStyle ??= new DataGridViewCellStyle();
        e.CellStyle.Font = ThemeHelper.BodyBoldFont;
        e.CellStyle.ForeColor = tx.TransactionType switch
        {
            "IN" => ThemeHelper.SuccessText,
            "OUT" => ThemeHelper.WarningAmber,
            "WASTE" => ThemeHelper.LowStockAlertText,
            _ => ThemeHelper.TextPrimary
        };
    }

    #endregion

    #region Stok Hareketi Kaydetme

    private string GetSelectedTransactionType()
    {
        if (rbOut.Checked) return "OUT";
        if (rbWaste.Checked) return "WASTE";
        return "IN";
    }

    // Kullanıcı girdilerini ve oturumu doğrulayarak atomik stok hareketini veritabanına kaydeder.
    private void btnSaveMovement_Click(object? sender, EventArgs e)
    {
        if (cmbProduct.SelectedItem is not ProductComboItem selectedItem)
        {
            MessageBox.Show("Lütfen bir ürün seçiniz.", "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (CurrentSession.CurrentUser is null)
        {
            MessageBox.Show("Aktif kullanıcı oturumu bulunamadı.", "Oturum Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        decimal quantity = nudQuantity.Value;
        if (quantity <= 0)
        {
            MessageBox.Show("Miktar sıfırdan büyük olmalıdır.", "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            nudQuantity.Focus();
            return;
        }

        DateTime txDate = dtpTransactionDate.Value;
        int productId = selectedItem.Id;

        try
        {
            _transactionService.RecordMovement(
                productId: productId,
                userId: CurrentSession.CurrentUser.Id,
                transactionType: GetSelectedTransactionType(),
                quantity: quantity,
                unitPrice: nudUnitPrice.Value,
                transactionDate: txDate,
                notes: txtNotes.Text.Trim());

            // Güncel stok bilgisini yansıtmak için ürün listesi ve hareket geçmişi tablosu eşzamanlı yenilenir.
            LoadProductsDropdown(preserveProductId: productId);

            // Yeni eklenen hareketin tarihinin mevcut filtre penceresi içinde görünmesi sağlanır.
            if (txDate.Date < dtpStartDate.Value.Date) dtpStartDate.Value = txDate.Date;
            if (txDate.Date > dtpEndDate.Value.Date) dtpEndDate.Value = txDate.Date;

            LoadTransactionHistory();
            nudQuantity.Value = 1;
            txtNotes.Clear();

            MessageBox.Show("Stok hareketi kaydedildi ve ürün stoğu güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "İşlem Reddedildi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Stok hareketi kaydedilirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    #endregion

    private sealed class ProductComboItem
    {
        public Product Product { get; }
        public int Id => Product.Id;
        public string DisplayText => $"{Product.Name} ({Product.SKU}) - {Product.CurrentStock:N2} {Product.Unit}";

        public ProductComboItem(Product product) => Product = product;
    }
}
