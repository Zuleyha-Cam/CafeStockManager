using CafeStockManager.DataAccess;
using CafeStockManager.Models;
using CafeStockManager.Services;
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

/// <summary>
/// Full CRUD UserControl for Module 3 (Kategori & Tedarikçi Yönetimi) with Admin-only write enforcement.
/// </summary>
public partial class CategoriesSuppliersControl : UserControl
{
    private readonly CategoryRepository _categoryRepository;
    private readonly SupplierRepository _supplierRepository;

    private int? _selectedCategoryId;
    private int? _selectedSupplierId;

    public CategoriesSuppliersControl() : this(new CategoryRepository(), new SupplierRepository())
    {
    }

    public CategoriesSuppliersControl(
        CategoryRepository categoryRepository,
        SupplierRepository supplierRepository)
    {
        _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
        _supplierRepository = supplierRepository ?? throw new ArgumentNullException(nameof(supplierRepository));

        InitializeComponent();
        ApplyTheme();
        ConfigureGrids();
        ApplyRolePermissions();
        LoadCategories();
        LoadSuppliers();
    }

    private void ApplyTheme()
    {
        ThemeHelper.StyleCardPanel(grpCatGrid);
        ThemeHelper.StyleCardPanel(grpCatEditor);
        ThemeHelper.StyleCardPanel(grpSupGrid);
        ThemeHelper.StyleCardPanel(grpSupEditor);

        ThemeHelper.StyleDataGridView(dgvCategories);
        ThemeHelper.StyleDataGridView(dgvSuppliers);

        ThemeHelper.StyleSecondaryButton(btnCatNew);
        ThemeHelper.StylePrimaryButton(btnCatAdd);
        ThemeHelper.StyleAccentButton(btnCatUpdate);
        ThemeHelper.StyleDangerButton(btnCatDelete);

        ThemeHelper.StyleSecondaryButton(btnSupNew);
        ThemeHelper.StylePrimaryButton(btnSupAdd);
        ThemeHelper.StyleAccentButton(btnSupUpdate);
        ThemeHelper.StyleDangerButton(btnSupDelete);

        ThemeHelper.ApplyInputFocusFeedback(this);
    }

    private void ConfigureGrids()
    {
        dgvCategories.AutoGenerateColumns = false;
        dgvCategories.Columns.Clear();
        dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colCatId",
            HeaderText = "ID",
            DataPropertyName = nameof(Category.Id),
            MinimumWidth = 42,
            FillWeight = 35
        });
        dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colCatName",
            HeaderText = "Kategori Adı",
            DataPropertyName = nameof(Category.Name),
            MinimumWidth = 130,
            FillWeight = 120
        });
        dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colCatDesc",
            HeaderText = "Açıklama",
            DataPropertyName = nameof(Category.Description),
            MinimumWidth = 160,
            FillWeight = 190
        });

        dgvSuppliers.AutoGenerateColumns = false;
        dgvSuppliers.Columns.Clear();
        dgvSuppliers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colSupId",
            HeaderText = "ID",
            DataPropertyName = nameof(Supplier.Id),
            MinimumWidth = 42,
            FillWeight = 32
        });
        dgvSuppliers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colCompanyName",
            HeaderText = "Firma Adı",
            DataPropertyName = nameof(Supplier.CompanyName),
            MinimumWidth = 130,
            FillWeight = 120
        });
        dgvSuppliers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colContactPerson",
            HeaderText = "Yetkili",
            DataPropertyName = nameof(Supplier.ContactPerson),
            MinimumWidth = 95,
            FillWeight = 85
        });
        dgvSuppliers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colPhone",
            HeaderText = "Telefon",
            DataPropertyName = nameof(Supplier.Phone),
            MinimumWidth = 95,
            FillWeight = 85
        });
        dgvSuppliers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colEmail",
            HeaderText = "E-Posta",
            DataPropertyName = nameof(Supplier.Email),
            MinimumWidth = 120,
            FillWeight = 110
        });
    }

    private void ApplyRolePermissions()
    {
        bool isAdmin = CurrentSession.IsAdmin;

        btnCatNew.Enabled = isAdmin;
        btnCatAdd.Enabled = isAdmin;
        btnCatUpdate.Enabled = isAdmin;
        btnCatDelete.Enabled = isAdmin;
        txtCatName.ReadOnly = !isAdmin;
        txtCatDesc.ReadOnly = !isAdmin;
        lblCatRoleNotice.Visible = !isAdmin;

        btnSupNew.Enabled = isAdmin;
        btnSupAdd.Enabled = isAdmin;
        btnSupUpdate.Enabled = isAdmin;
        btnSupDelete.Enabled = isAdmin;
        txtCompanyName.ReadOnly = !isAdmin;
        txtContactPerson.ReadOnly = !isAdmin;
        txtPhone.ReadOnly = !isAdmin;
        txtEmail.ReadOnly = !isAdmin;
        lblSupRoleNotice.Visible = !isAdmin;
    }

    #region Categories CRUD

    public void LoadCategories()
    {
        try
        {
            List<Category> categories = _categoryRepository.GetAll();
            dgvCategories.DataSource = null;
            dgvCategories.DataSource = categories;
            grpCatGrid.Text = $"Kategori Listesi ({categories.Count} kayıt)";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Kategoriler yüklenirken hata oluştu:\n{ex.Message}",
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void ClearCategoryEditor()
    {
        _selectedCategoryId = null;
        txtCatName.Clear();
        txtCatDesc.Clear();
        dgvCategories.ClearSelection();
        txtCatName.Focus();
    }

    private void dgvCategories_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvCategories.Rows.Count)
        {
            return;
        }

        if (dgvCategories.Rows[e.RowIndex].DataBoundItem is not Category category)
        {
            return;
        }

        _selectedCategoryId = category.Id;
        txtCatName.Text = category.Name;
        txtCatDesc.Text = category.Description;
    }

    private void btnCatNew_Click(object? sender, EventArgs e)
    {
        ClearCategoryEditor();
    }

    private void btnCatAdd_Click(object? sender, EventArgs e)
    {
        if (!CurrentSession.IsAdmin) return;

        string name = txtCatName.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Kategori adı boş bırakılamaz.", "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtCatName.Focus();
            return;
        }

        try
        {
            var category = new Category(name, txtCatDesc.Text.Trim());
            _categoryRepository.Add(category);
            LoadCategories();
            ClearCategoryEditor();
            MessageBox.Show("Kategori başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            string msg = MySqlErrorHelper.IsUniqueViolation(ex)
                ? "Bu isimde bir kategori zaten mevcuttur."
                : $"Kategori eklenirken hata oluştu:\n{ex.Message}";
            MessageBox.Show(msg, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnCatUpdate_Click(object? sender, EventArgs e)
    {
        if (!CurrentSession.IsAdmin) return;

        if (!_selectedCategoryId.HasValue)
        {
            MessageBox.Show("Lütfen güncellenecek kategoriyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string name = txtCatName.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Kategori adı boş bırakılamaz.", "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtCatName.Focus();
            return;
        }

        try
        {
            var category = new Category(_selectedCategoryId.Value, name, txtCatDesc.Text.Trim(), DateTime.Now);
            if (_categoryRepository.Update(category))
            {
                LoadCategories();
                ClearCategoryEditor();
                MessageBox.Show("Kategori güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            string msg = MySqlErrorHelper.IsUniqueViolation(ex)
                ? "Bu isimde başka bir kategori zaten mevcuttur."
                : $"Kategori güncellenirken hata oluştu:\n{ex.Message}";
            MessageBox.Show(msg, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnCatDelete_Click(object? sender, EventArgs e)
    {
        if (!CurrentSession.IsAdmin) return;

        if (!_selectedCategoryId.HasValue)
        {
            MessageBox.Show("Lütfen silinecek kategoriyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult confirm = MessageBox.Show(
            $"'{txtCatName.Text}' kategorisini silmek istediğinize emin misiniz?",
            "Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        try
        {
            if (_categoryRepository.Delete(_selectedCategoryId.Value))
            {
                LoadCategories();
                ClearCategoryEditor();
                MessageBox.Show("Kategori başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            string msg = MySqlErrorHelper.IsForeignKeyViolation(ex)
                ? "Bu kayda bağlı ürünler bulunduğu için silinemez."
                : $"Kategori silinirken hata oluştu:\n{ex.Message}";
            MessageBox.Show(msg, "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    #endregion

    #region Suppliers CRUD

    public void LoadSuppliers()
    {
        try
        {
            List<Supplier> suppliers = _supplierRepository.GetAll();
            dgvSuppliers.DataSource = null;
            dgvSuppliers.DataSource = suppliers;
            grpSupGrid.Text = $"Tedarikçi Listesi ({suppliers.Count} kayıt)";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Tedarikçiler yüklenirken hata oluştu:\n{ex.Message}",
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void ClearSupplierEditor()
    {
        _selectedSupplierId = null;
        txtCompanyName.Clear();
        txtContactPerson.Clear();
        txtPhone.Clear();
        txtEmail.Clear();
        dgvSuppliers.ClearSelection();
        txtCompanyName.Focus();
    }

    private bool TryBuildSupplier(out Supplier? supplier, out string errorMessage)
    {
        supplier = null;
        errorMessage = string.Empty;

        string companyName = txtCompanyName.Text.Trim();
        string contactPerson = txtContactPerson.Text.Trim();
        string phone = txtPhone.Text.Trim();
        string email = txtEmail.Text.Trim();

        if (string.IsNullOrWhiteSpace(companyName))
        {
            errorMessage = "Firma adı boş bırakılamaz.";
            txtCompanyName.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(contactPerson))
        {
            errorMessage = "Yetkili kişi adı boş bırakılamaz.";
            txtContactPerson.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(phone))
        {
            errorMessage = "Telefon numarası boş bırakılamaz.";
            txtPhone.Focus();
            return false;
        }

        supplier = new Supplier(companyName, contactPerson, phone, email);
        return true;
    }

    private void dgvSuppliers_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvSuppliers.Rows.Count)
        {
            return;
        }

        if (dgvSuppliers.Rows[e.RowIndex].DataBoundItem is not Supplier supplier)
        {
            return;
        }

        _selectedSupplierId = supplier.Id;
        txtCompanyName.Text = supplier.CompanyName;
        txtContactPerson.Text = supplier.ContactPerson;
        txtPhone.Text = supplier.Phone;
        txtEmail.Text = supplier.Email;
    }

    private void btnSupNew_Click(object? sender, EventArgs e)
    {
        ClearSupplierEditor();
    }

    private void btnSupAdd_Click(object? sender, EventArgs e)
    {
        if (!CurrentSession.IsAdmin) return;

        if (!TryBuildSupplier(out Supplier? supplier, out string errorMessage) || supplier is null)
        {
            MessageBox.Show(errorMessage, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _supplierRepository.Add(supplier);
            LoadSuppliers();
            ClearSupplierEditor();
            MessageBox.Show("Tedarikçi başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            string msg = MySqlErrorHelper.IsUniqueViolation(ex)
                ? "Bu firma adına sahip bir tedarikçi zaten mevcuttur."
                : $"Tedarikçi eklenirken hata oluştu:\n{ex.Message}";
            MessageBox.Show(msg, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSupUpdate_Click(object? sender, EventArgs e)
    {
        if (!CurrentSession.IsAdmin) return;

        if (!_selectedSupplierId.HasValue)
        {
            MessageBox.Show("Lütfen güncellenecek tedarikçiyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!TryBuildSupplier(out Supplier? supplier, out string errorMessage) || supplier is null)
        {
            MessageBox.Show(errorMessage, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        supplier.Id = _selectedSupplierId.Value;

        try
        {
            if (_supplierRepository.Update(supplier))
            {
                LoadSuppliers();
                ClearSupplierEditor();
                MessageBox.Show("Tedarikçi bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            string msg = MySqlErrorHelper.IsUniqueViolation(ex)
                ? "Bu firma adına sahip başka bir tedarikçi zaten mevcuttur."
                : $"Tedarikçi güncellenirken hata oluştu:\n{ex.Message}";
            MessageBox.Show(msg, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSupDelete_Click(object? sender, EventArgs e)
    {
        if (!CurrentSession.IsAdmin) return;

        if (!_selectedSupplierId.HasValue)
        {
            MessageBox.Show("Lütfen silinecek tedarikçiyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult confirm = MessageBox.Show(
            $"'{txtCompanyName.Text}' tedarikçisini silmek istediğinize emin misiniz?",
            "Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        try
        {
            if (_supplierRepository.Delete(_selectedSupplierId.Value))
            {
                LoadSuppliers();
                ClearSupplierEditor();
                MessageBox.Show("Tedarikçi başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            string msg = MySqlErrorHelper.IsForeignKeyViolation(ex)
                ? "Bu kayda bağlı ürünler bulunduğu için silinemez."
                : $"Tedarikçi silinirken hata oluştu:\n{ex.Message}";
            MessageBox.Show(msg, "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    #endregion
}
