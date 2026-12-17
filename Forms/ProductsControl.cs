using System.Globalization;
using CafeStockManager.DataAccess;
using CafeStockManager.Models;
using CafeStockManager.Services;
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

/// <summary>
/// Full CRUD and live filtering UserControl for Module 2 (Ürün & Stok Yönetimi).
/// </summary>
public partial class ProductsControl : UserControl
{
    private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");
    private static readonly string[] AllowedUnits = ["kg", "litre", "adet", "paket"];

    private readonly ProductRepository _productRepository;
    private readonly CategoryRepository _categoryRepository;
    private readonly SupplierRepository _supplierRepository;

    private int? _selectedProductId;
    private bool _isLoadingLookups;

    public ProductsControl() : this(
        new ProductRepository(),
        new CategoryRepository(),
        new SupplierRepository())
    {
    }

    public ProductsControl(
        ProductRepository productRepository,
        CategoryRepository categoryRepository,
        SupplierRepository supplierRepository)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
        _supplierRepository = supplierRepository ?? throw new ArgumentNullException(nameof(supplierRepository));

        InitializeComponent();
        ApplyTheme();
        ConfigureGridColumns();
        ConfigureUnits();
        ApplyRolePermissions();
        LoadLookupsAndProducts();
    }

    private void ApplyTheme()
    {
        ThemeHelper.StyleRefreshButton(btnRefresh);
        ThemeHelper.StyleSecondaryButton(btnClear);
        ThemeHelper.StylePrimaryButton(btnAdd);
        ThemeHelper.StyleAccentButton(btnUpdate);
        ThemeHelper.StyleDangerButton(btnDelete);
        ThemeHelper.StyleCardPanel(pnlFilterBar);
        ThemeHelper.StyleCardPanel(grpGrid);
        ThemeHelper.StyleCardPanel(grpEditor);
        ThemeHelper.StyleDataGridView(dgvProducts);
        ThemeHelper.ApplyInputFocusFeedback(this);
    }

    private void ConfigureUnits()
    {
        cmbUnit.Items.Clear();
        cmbUnit.Items.AddRange(AllowedUnits);
        cmbUnit.SelectedIndex = 0;
    }

    private void ConfigureGridColumns()
    {
        dgvProducts.AutoGenerateColumns = false;
        dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvProducts.Columns.Clear();

        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colId",
            HeaderText = "ID",
            DataPropertyName = nameof(Product.Id),
            MinimumWidth = 42,
            FillWeight = 36
        });

        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colSku",
            HeaderText = "SKU",
            DataPropertyName = nameof(Product.SKU),
            MinimumWidth = 68,
            FillWeight = 66
        });

        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colName",
            HeaderText = "Ürün Adı",
            DataPropertyName = nameof(Product.Name),
            MinimumWidth = 125,
            FillWeight = 140
        });

        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colCategory",
            HeaderText = "Kategori",
            DataPropertyName = nameof(Product.CategoryName),
            MinimumWidth = 100,
            FillWeight = 105
        });

        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colSupplier",
            HeaderText = "Tedarikçi",
            DataPropertyName = nameof(Product.SupplierName),
            MinimumWidth = 100,
            FillWeight = 105
        });

        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colUnit",
            HeaderText = "Birim",
            DataPropertyName = nameof(Product.Unit),
            MinimumWidth = 52,
            FillWeight = 48
        });

        var colPrice = new DataGridViewTextBoxColumn
        {
            Name = "colUnitPrice",
            HeaderText = "Fiyat",
            DataPropertyName = nameof(Product.UnitPrice),
            MinimumWidth = 68,
            FillWeight = 64
        };
        colPrice.DefaultCellStyle.Format = "C2";
        colPrice.DefaultCellStyle.FormatProvider = TrCulture;
        colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dgvProducts.Columns.Add(colPrice);

        var colStock = new DataGridViewTextBoxColumn
        {
            Name = "colCurrentStock",
            HeaderText = "Stok",
            DataPropertyName = nameof(Product.CurrentStock),
            MinimumWidth = 58,
            FillWeight = 55
        };
        colStock.DefaultCellStyle.Format = "N2";
        colStock.DefaultCellStyle.FormatProvider = TrCulture;
        colStock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dgvProducts.Columns.Add(colStock);

        var colMin = new DataGridViewTextBoxColumn
        {
            Name = "colMinStock",
            HeaderText = "Min.",
            DataPropertyName = nameof(Product.MinStockLevel),
            MinimumWidth = 54,
            FillWeight = 50
        };
        colMin.DefaultCellStyle.Format = "N2";
        colMin.DefaultCellStyle.FormatProvider = TrCulture;
        colMin.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dgvProducts.Columns.Add(colMin);
    }

    private void ApplyRolePermissions()
    {
        bool isAdmin = CurrentSession.IsAdmin;
        btnAdd.Enabled = isAdmin;
        btnUpdate.Enabled = isAdmin;
        btnDelete.Enabled = isAdmin;
        btnClear.Enabled = isAdmin;

        txtName.ReadOnly = !isAdmin;
        txtSku.ReadOnly = !isAdmin;
        cmbCategory.Enabled = isAdmin;
        cmbSupplier.Enabled = isAdmin;
        cmbUnit.Enabled = isAdmin;
        nudUnitPrice.Enabled = isAdmin;
        nudCurrentStock.Enabled = isAdmin;
        nudMinStock.Enabled = isAdmin;

        lblRoleNotice.Visible = !isAdmin;
    }

    public void LoadLookupsAndProducts()
    {
        try
        {
            _isLoadingLookups = true;
            List<Category> categories = _categoryRepository.GetAll();
            List<Supplier> suppliers = _supplierRepository.GetAll();

            var filterCategories = new List<Category>
            {
                new(0, "Tümü", string.Empty, DateTime.Now)
            };
            filterCategories.AddRange(categories);

            cmbFilterCategory.DataSource = filterCategories;
            cmbFilterCategory.DisplayMember = nameof(Category.Name);
            cmbFilterCategory.ValueMember = nameof(Category.Id);
            cmbFilterCategory.SelectedIndex = 0;

            cmbCategory.DataSource = new List<Category>(categories);
            cmbCategory.DisplayMember = nameof(Category.Name);
            cmbCategory.ValueMember = nameof(Category.Id);

            cmbSupplier.DataSource = suppliers;
            cmbSupplier.DisplayMember = nameof(Supplier.CompanyName);
            cmbSupplier.ValueMember = nameof(Supplier.Id);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Kategori ve tedarikçi listeleri yüklenemedi:\n{ex.Message}",
                "CafeStockManager - Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            _isLoadingLookups = false;
        }

        LoadProducts();
    }

    private void LoadProducts()
    {
        try
        {
            string keyword = txtSearch.Text.Trim();
            int? categoryFilterId = null;

            if (cmbFilterCategory.SelectedItem is Category selectedCat && selectedCat.Id > 0)
            {
                categoryFilterId = selectedCat.Id;
            }

            List<Product> products = string.IsNullOrEmpty(keyword) && !categoryFilterId.HasValue
                ? _productRepository.GetAll()
                : _productRepository.Search(keyword, categoryFilterId);

            if (chkLowStockOnly.Checked)
            {
                products = products.Where(p => p.IsLowStock).ToList();
            }

            dgvProducts.DataSource = null;
            dgvProducts.DataSource = products;
            grpGrid.Text = $"Ürün Listesi ({products.Count} kayıt)";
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

    private void FilterChanged(object? sender, EventArgs e)
    {
        if (!_isLoadingLookups)
        {
            LoadProducts();
        }
    }

    private void btnRefresh_Click(object? sender, EventArgs e)
    {
        LoadLookupsAndProducts();
    }

    private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvProducts.Rows.Count)
        {
            return;
        }

        if (dgvProducts.Rows[e.RowIndex].DataBoundItem is not Product product)
        {
            return;
        }

        PopulateEditor(product);
    }

    private void PopulateEditor(Product product)
    {
        _selectedProductId = product.Id;
        txtName.Text = product.Name;
        txtSku.Text = product.SKU;
        cmbCategory.SelectedValue = product.CategoryId;
        cmbSupplier.SelectedValue = product.SupplierId;
        cmbUnit.SelectedItem = product.Unit;
        nudUnitPrice.Value = Math.Clamp(product.UnitPrice, nudUnitPrice.Minimum, nudUnitPrice.Maximum);
        nudCurrentStock.Value = Math.Clamp(product.CurrentStock, nudCurrentStock.Minimum, nudCurrentStock.Maximum);
        nudMinStock.Value = Math.Clamp(product.MinStockLevel, nudMinStock.Minimum, nudMinStock.Maximum);
    }

    private void ClearEditor()
    {
        _selectedProductId = null;
        txtName.Clear();
        txtSku.Clear();
        if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
        if (cmbSupplier.Items.Count > 0) cmbSupplier.SelectedIndex = 0;
        if (cmbUnit.Items.Count > 0) cmbUnit.SelectedIndex = 0;
        nudUnitPrice.Value = 0;
        nudCurrentStock.Value = 0;
        nudMinStock.Value = 0;
        dgvProducts.ClearSelection();
        txtName.Focus();
    }

    private bool TryBuildValidatedProduct(out Product? product, out string errorMessage)
    {
        product = null;
        errorMessage = string.Empty;

        string name = txtName.Text.Trim();
        string sku = txtSku.Text.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(name))
        {
            errorMessage = "Ürün adı boş bırakılamaz.";
            txtName.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(sku))
        {
            errorMessage = "Stok kodu (SKU) boş bırakılamaz.";
            txtSku.Focus();
            return false;
        }

        if (cmbCategory.SelectedItem is not Category selectedCategory)
        {
            errorMessage = "Lütfen geçerli bir kategori seçiniz.";
            return false;
        }

        if (cmbSupplier.SelectedItem is not Supplier selectedSupplier)
        {
            errorMessage = "Lütfen geçerli bir tedarikçi seçiniz.";
            return false;
        }

        string unit = cmbUnit.SelectedItem?.ToString() ?? "adet";

        if (nudUnitPrice.Value < 0 || nudCurrentStock.Value < 0 || nudMinStock.Value < 0)
        {
            errorMessage = "Fiyat ve stok değerleri negatif olamaz.";
            return false;
        }

        // Check duplicate SKU proactively before hitting database
        bool skuExists = _productRepository.GetAll().Any(p =>
            string.Equals(p.SKU, sku, StringComparison.OrdinalIgnoreCase) &&
            p.Id != (_selectedProductId ?? 0));

        if (skuExists)
        {
            errorMessage = $"'{sku}' SKU kodu başka bir üründe zaten kullanılmaktadır.";
            txtSku.Focus();
            return false;
        }

        product = new Product(
            name: name,
            sku: sku,
            categoryId: selectedCategory.Id,
            supplierId: selectedSupplier.Id,
            unit: unit,
            unitPrice: nudUnitPrice.Value,
            currentStock: nudCurrentStock.Value,
            minStockLevel: nudMinStock.Value);

        return true;
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        ClearEditor();
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        if (!CurrentSession.IsAdmin)
        {
            return;
        }

        if (!TryBuildValidatedProduct(out Product? product, out string errorMessage) || product is null)
        {
            MessageBox.Show(errorMessage, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _productRepository.Add(product);
            LoadProducts();
            ClearEditor();
            MessageBox.Show("Ürün başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            string msg = MySqlErrorHelper.IsUniqueViolation(ex)
                ? "Bu SKU koduna sahip bir ürün zaten mevcuttur."
                : $"Ürün eklenirken hata oluştu:\n{ex.Message}";
            MessageBox.Show(msg, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (!CurrentSession.IsAdmin)
        {
            return;
        }

        if (!_selectedProductId.HasValue)
        {
            MessageBox.Show("Lütfen güncellemek istediğiniz ürünü listeden seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!TryBuildValidatedProduct(out Product? product, out string errorMessage) || product is null)
        {
            MessageBox.Show(errorMessage, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        product.Id = _selectedProductId.Value;

        try
        {
            bool updated = _productRepository.Update(product);
            if (!updated)
            {
                MessageBox.Show("Seçilen ürün veritabanında bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadProducts();
            ClearEditor();
            MessageBox.Show("Ürün bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            string msg = MySqlErrorHelper.IsUniqueViolation(ex)
                ? "Bu SKU koduna sahip başka bir ürün zaten mevcuttur."
                : $"Ürün güncellenirken hata oluştu:\n{ex.Message}";
            MessageBox.Show(msg, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (!CurrentSession.IsAdmin)
        {
            return;
        }

        if (!_selectedProductId.HasValue)
        {
            MessageBox.Show("Lütfen silmek istediğiniz ürünü listeden seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult confirm = MessageBox.Show(
            $"'{txtName.Text}' ürününü silmek istediğinize emin misiniz?",
            "Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        try
        {
            bool deleted = _productRepository.Delete(_selectedProductId.Value);
            if (deleted)
            {
                LoadProducts();
                ClearEditor();
                MessageBox.Show("Ürün başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            string msg = MySqlErrorHelper.IsForeignKeyViolation(ex)
                ? "Bu ürüne ait stok hareketleri bulunduğu için silinemez."
                : $"Ürün silinirken hata oluştu:\n{ex.Message}";
            MessageBox.Show(msg, "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void dgvProducts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvProducts.Rows.Count)
        {
            return;
        }

        if (dgvProducts.Rows[e.RowIndex].DataBoundItem is not Product product)
        {
            return;
        }

        if (product.IsLowStock)
        {
            e.CellStyle ??= new DataGridViewCellStyle();
            e.CellStyle.BackColor = ThemeHelper.LowStockRowBack;
            e.CellStyle.SelectionBackColor = ThemeHelper.LowStockSelectionBack;

            if (dgvProducts.Columns[e.ColumnIndex].Name == "colCurrentStock")
            {
                e.CellStyle.ForeColor = ThemeHelper.LowStockAlertText;
                e.CellStyle.Font = ThemeHelper.BodyBoldFont;
            }
        }
    }
}
