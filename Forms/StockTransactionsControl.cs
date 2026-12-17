using System.Globalization;
using CafeStockManager.DataAccess;
using CafeStockManager.Models;
using CafeStockManager.Services;
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

/// <summary>
/// Module 4 (Stok Hareketleri) control allowing Admin and Staff users to record
/// IN, OUT, and WASTE movements atomically and filter historical transactions.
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

    private void ApplyTheme()
    {
        ThemeHelper.StyleCardPanel(grpEntry);
        ThemeHelper.StyleCardPanel(grpHistory);
        ThemeHelper.StylePrimaryButton(btnSaveMovement);
        ThemeHelper.StyleRefreshButton(btnRefresh);
        ThemeHelper.StyleDataGridView(dgvTransactions);
        ThemeHelper.ApplyInputFocusFeedback(this);
    }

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

        dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colId",
            HeaderText = "ID",
            DataPropertyName = nameof(StockTransaction.Id),
            MinimumWidth = 38,
            FillWeight = 32
        });

        var colDate = new DataGridViewTextBoxColumn
        {
            Name = "colDate",
            HeaderText = "Tarih",
            DataPropertyName = nameof(StockTransaction.TransactionDate),
            MinimumWidth = 105,
            FillWeight = 95
        };
        colDate.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        dgvTransactions.Columns.Add(colDate);

        dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colProduct",
            HeaderText = "Ürün",
            DataPropertyName = nameof(StockTransaction.ProductName),
            MinimumWidth = 120,
            FillWeight = 135
        });

        dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colType",
            HeaderText = "Tip",
            DataPropertyName = nameof(StockTransaction.TransactionType),
            MinimumWidth = 54,
            FillWeight = 50
        });

        var colQty = new DataGridViewTextBoxColumn
        {
            Name = "colQty",
            HeaderText = "Miktar",
            DataPropertyName = nameof(StockTransaction.Quantity),
            MinimumWidth = 58,
            FillWeight = 55
        };
        colQty.DefaultCellStyle.Format = "N2";
        colQty.DefaultCellStyle.FormatProvider = TrCulture;
        colQty.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dgvTransactions.Columns.Add(colQty);

        var colPrice = new DataGridViewTextBoxColumn
        {
            Name = "colPrice",
            HeaderText = "Birim Fiyat",
            DataPropertyName = nameof(StockTransaction.UnitPrice),
            MinimumWidth = 74,
            FillWeight = 70
        };
        colPrice.DefaultCellStyle.Format = "C2";
        colPrice.DefaultCellStyle.FormatProvider = TrCulture;
        colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dgvTransactions.Columns.Add(colPrice);

        dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colUser",
            HeaderText = "Personel",
            DataPropertyName = nameof(StockTransaction.UserFullName),
            MinimumWidth = 90,
            FillWeight = 88
        });

        dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colNotes",
            HeaderText = "Açıklama",
            DataPropertyName = nameof(StockTransaction.Notes),
            MinimumWidth = 110,
            FillWeight = 125
        });
    }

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
            MessageBox.Show(
                $"Ürün listesi yüklenirken hata oluştu:\n{ex.Message}",
                "CafeStockManager - Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    public void LoadTransactionHistory()
    {
        try
        {
            DateTime startDate = dtpStartDate.Value.Date;
            DateTime endDate = dtpEndDate.Value.Date;
            if (endDate < startDate)
            {
                endDate = startDate;
            }

            string? typeFilter = cmbFilterType.SelectedItem?.ToString();
            string search = txtSearch.Text.Trim();

            List<StockTransaction> transactions = _transactionService.GetFilteredTransactions(
                startDate,
                endDate,
                typeFilter,
                search);

            dgvTransactions.DataSource = null;
            dgvTransactions.DataSource = transactions;
            grpHistory.Text = $"Stok Hareket Geçmişi ({transactions.Count} kayıt)";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Stok hareketleri yüklenirken hata oluştu:\n{ex.Message}",
                "CafeStockManager - Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void cmbProduct_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateSelectedProductDetails();
    }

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

    private string GetSelectedTransactionType()
    {
        if (rbOut.Checked) return "OUT";
        if (rbWaste.Checked) return "WASTE";
        return "IN";
    }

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

        string txType = GetSelectedTransactionType();
        decimal unitPrice = nudUnitPrice.Value;
        DateTime txDate = dtpTransactionDate.Value;
        string notes = txtNotes.Text.Trim();
        int productId = selectedItem.Id;

        try
        {
            _transactionService.RecordMovement(
                productId: productId,
                userId: CurrentSession.CurrentUser.Id,
                transactionType: txType,
                quantity: quantity,
                unitPrice: unitPrice,
                transactionDate: txDate,
                notes: notes);

            // Refresh both the product dropdown (updated stock!) and the transaction history grid
            LoadProductsDropdown(preserveProductId: productId);

            // Ensure newly recorded date falls within the active filter window so the user sees it immediately
            if (txDate.Date < dtpStartDate.Value.Date)
            {
                dtpStartDate.Value = txDate.Date;
            }
            if (txDate.Date > dtpEndDate.Value.Date)
            {
                dtpEndDate.Value = txDate.Date;
            }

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

    private void FilterChanged(object? sender, EventArgs e)
    {
        if (!_isInitializing)
        {
            LoadTransactionHistory();
        }
    }

    private void btnRefresh_Click(object? sender, EventArgs e)
    {
        int? selectedId = (cmbProduct.SelectedItem as ProductComboItem)?.Id;
        LoadProductsDropdown(selectedId);
        LoadTransactionHistory();
    }

    private void dgvTransactions_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvTransactions.Rows.Count)
        {
            return;
        }

        if (dgvTransactions.Rows[e.RowIndex].DataBoundItem is not StockTransaction tx)
        {
            return;
        }

        if (dgvTransactions.Columns[e.ColumnIndex].Name == "colType")
        {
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
    }

    private sealed class ProductComboItem
    {
        public Product Product { get; }
        public int Id => Product.Id;
        public string DisplayText => $"{Product.Name} ({Product.SKU}) - {Product.CurrentStock:N2} {Product.Unit}";

        public ProductComboItem(Product product)
        {
            Product = product;
        }
    }
}
