using CafeStockManager.DataAccess;
using CafeStockManager.Services;
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

/// <summary>
/// <see cref="MainForm"/> içinde barındırılan 5 ana uygulama modülünü tanımlar.
/// </summary>
public enum AppModule
{
    Dashboard,
    Products,
    CategoriesAndSuppliers,
    StockTransactions,
    Reports
}

/// <summary>
/// Üst menü çubuğu, sol gezinme paneli, rol bazlı oturum göstergeleri ve dinamik modül alanından oluşan ana uygulama kabuğudur.
/// </summary>
public partial class MainForm : Form
{
    private readonly AuthService _authService;

    private AppModule _activeModule = AppModule.Dashboard;

    /// <summary>
    /// Formun "Oturumu Kapat" ile kapatılıp kapatılmadığını belirtir; Program.cs buna göre giriş ekranına döner.
    /// </summary>
    public bool LogoutRequested { get; private set; }

    public MainForm() : this(new AuthService())
    {
    }

    public MainForm(AuthService authService)
    {
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));

        InitializeComponent();
        ApplyThemeAndSessionState();
        NavigateToModule(AppModule.Dashboard);
    }

    #region Tema ve Oturum Durumu

    // Aktif kullanıcının rolünü (Admin / Staff), durum çubuğu bilgilerini ve özel panel ayırıcı çizgilerini uygular.
    private void ApplyThemeAndSessionState()
    {
        BackColor = ThemeHelper.CreamBackground;
        pnlContent.BackColor = ThemeHelper.CreamBackground;
        menuStripMain.BackColor = ThemeHelper.CardSurface;
        menuStripMain.ForeColor = ThemeHelper.TextPrimary;
        statusStripMain.BackColor = ThemeHelper.CardSurface;
        statusStripMain.ForeColor = ThemeHelper.TextSecondary;
        pnlHeader.BackColor = ThemeHelper.CardSurface;
        pnlSidebar.BackColor = ThemeHelper.EspressoDark;
        pnlSidebarNav.BackColor = ThemeHelper.EspressoDark;
        pnlSidebarBrand.BackColor = ThemeHelper.EspressoDark;
        pnlSidebarFooter.BackColor = ThemeHelper.EspressoDark;

        lblAppName.ForeColor = ThemeHelper.TextPrimary;
        lblAppTagline.Font = ThemeHelper.CaptionFont;
        lblAppTagline.ForeColor = ThemeHelper.TextSecondary;
        lblActiveModule.ForeColor = ThemeHelper.TextPrimary;
        lblRoleBadge.Font = ThemeHelper.CaptionFont;
        lblUserGreeting.Font = ThemeHelper.BodyBoldFont;
        lblUserGreeting.ForeColor = ThemeHelper.TextPrimary;

        ThemeHelper.StyleSecondaryButton(btnHeaderLogout);
        ThemeHelper.StyleSecondaryButton(btnSidebarLogout);

        string fullName = CurrentSession.DisplayName;
        string roleText = CurrentSession.RoleDisplayName;
        bool isAdmin = CurrentSession.IsAdmin;

        lblUserGreeting.Text = fullName;
        lblRoleBadge.Text = isAdmin ? "ADMIN • Tam Yetki" : "STAFF • Operasyonel Yetki";
        lblRoleBadge.BackColor = isAdmin ? ThemeHelper.RoastAccent : ThemeHelper.ChampagneGold;

        // Üst çubuk ve yan menü panellerine ince ayırıcı kenar çizgileri çizilerek görsel sınırlar netleştirilir.
        pnlHeader.BorderStyle = BorderStyle.None;
        pnlHeader.Paint += (_, e) =>
        {
            using var pen = new Pen(ThemeHelper.SubtleBorder, 1);
            e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
        };

        pnlSidebar.Paint += (_, e) =>
        {
            using var pen = new Pen(ThemeHelper.SubtleBorder, 1);
            e.Graphics.DrawLine(pen, pnlSidebar.Width - 1, 0, pnlSidebar.Width - 1, pnlSidebar.Height);
        };

        pnlSidebarBrand.Paint += (_, e) =>
        {
            using var pen = new Pen(ThemeHelper.SubtleBorder, 1);
            e.Graphics.DrawLine(pen, 16, pnlSidebarBrand.Height - 1, pnlSidebarBrand.Width - 16, pnlSidebarBrand.Height - 1);
        };

        pnlSidebarFooter.Paint += (_, e) =>
        {
            using var pen = new Pen(ThemeHelper.SubtleBorder, 1);
            e.Graphics.DrawLine(pen, 16, 0, pnlSidebarFooter.Width - 16, 0);
        };

        tsslUser.Text = $"Kullanıcı: {fullName} ({CurrentSession.CurrentUser?.Username ?? "-"})";
        tsslRole.Text = $"Rol: {roleText}";
        tsslDatabase.Text = $"MySQL: {DatabaseHelper.DatabaseName} (Bağlı)";

        // Kullanıcının rolüne göre yan menü ve üst menü etiketlerinde yetki durumu görsel olarak belirtilir.
        if (!isAdmin)
        {
            btnNavCategoriesSuppliers.Text = "Kategori && Tedarikçi (Salt Okunur)";
            mnuNavCategoriesSuppliers.Text = "3. Kategori && Tedarikçi (Salt Okunur)";
        }

        PositionHeaderControls();
        pnlHeader.Resize += (_, _) => PositionHeaderControls();
    }

    // Pencere boyutu değiştiğinde üst başlıktaki rol rozeti, kullanıcı adı ve çıkış butonunu sağa hizalı tutar.
    private void PositionHeaderControls()
    {
        int rightPadding = 20;
        btnHeaderLogout.Location = new Point(
            pnlHeader.ClientSize.Width - btnHeaderLogout.Width - rightPadding,
            17);

        lblUserGreeting.Location = new Point(
            btnHeaderLogout.Left - lblUserGreeting.Width - 14,
            24);

        lblRoleBadge.Location = new Point(
            lblUserGreeting.Left - lblRoleBadge.Width - 12,
            22);
    }

    #endregion

    #region Modül Gezinme ve Oturum Kapatma

    // Seçilen modüle karşılık gelen UserControl örneğini oluşturur ve ana içerik paneline yerleştirir.
    private void NavigateToModule(AppModule module)
    {
        _activeModule = module;
        UpdateSidebarSelection();

        switch (module)
        {
            case AppModule.Dashboard:
                var dashboardControl = new DashboardUserControl();
                dashboardControl.QuickNavigateRequested += NavigateToModule;
                ShowModuleControl("Dashboard (Özet Paneli)", dashboardControl);
                break;

            case AppModule.Products:
                ShowModuleControl("Ürün & Stok Yönetimi", new ProductsControl());
                break;

            case AppModule.CategoriesAndSuppliers:
                ShowModuleControl("Kategori & Tedarikçi Yönetimi", new CategoriesSuppliersControl());
                break;

            case AppModule.StockTransactions:
                ShowModuleControl("Stok Hareketleri (Giriş / Satış / Fire)", new StockTransactionsControl());
                break;

            case AppModule.Reports:
                ShowModuleControl("Raporlar & Dışa Aktarma", new ReportsExportControl());
                break;
        }
    }

    // Bellek sızıntısını önlemek için önceki modül kontrolünü Dispose ederek yeni modülü tam ekran (Fill) yerleştirir.
    private void ShowModuleControl(string headerTitle, Control control)
    {
        try
        {
            lblActiveModule.Text = headerTitle;

            pnlContent.SuspendLayout();
            foreach (Control existing in pnlContent.Controls)
            {
                existing.Dispose();
            }
            pnlContent.Controls.Clear();

            control.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(control);
            pnlContent.ResumeLayout();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Modül yüklenirken hata oluştu:\n{ex.Message}",
                "CafeStockManager - Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // Aktif modüle göre sol menüdeki ilgili butonun vurgu stilini günceller.
    private void UpdateSidebarSelection()
    {
        ThemeHelper.StyleSidebarButton(btnNavDashboard, _activeModule == AppModule.Dashboard);
        ThemeHelper.StyleSidebarButton(btnNavProducts, _activeModule == AppModule.Products);
        ThemeHelper.StyleSidebarButton(btnNavCategoriesSuppliers, _activeModule == AppModule.CategoriesAndSuppliers);
        ThemeHelper.StyleSidebarButton(btnNavTransactions, _activeModule == AppModule.StockTransactions);
        ThemeHelper.StyleSidebarButton(btnNavReports, _activeModule == AppModule.Reports);
    }

    // Üst menü ve yan gezinme butonlarının tıklama olaylarını ilgili modüllere yönlendirir.
    private void mnuNavDashboard_Click(object? sender, EventArgs e) => NavigateToModule(AppModule.Dashboard);
    private void mnuNavProducts_Click(object? sender, EventArgs e) => NavigateToModule(AppModule.Products);
    private void mnuNavCategoriesSuppliers_Click(object? sender, EventArgs e) => NavigateToModule(AppModule.CategoriesAndSuppliers);
    private void mnuNavTransactions_Click(object? sender, EventArgs e) => NavigateToModule(AppModule.StockTransactions);
    private void mnuNavReports_Click(object? sender, EventArgs e) => NavigateToModule(AppModule.Reports);

    private void btnNavDashboard_Click(object? sender, EventArgs e) => NavigateToModule(AppModule.Dashboard);
    private void btnNavProducts_Click(object? sender, EventArgs e) => NavigateToModule(AppModule.Products);
    private void btnNavCategoriesSuppliers_Click(object? sender, EventArgs e) => NavigateToModule(AppModule.CategoriesAndSuppliers);
    private void btnNavTransactions_Click(object? sender, EventArgs e) => NavigateToModule(AppModule.StockTransactions);
    private void btnNavReports_Click(object? sender, EventArgs e) => NavigateToModule(AppModule.Reports);

    // Kullanıcı onayıyla oturumu sonlandırır ve LoginForm'a dönüş bayrağını işaretler.
    private void Logout_Click(object? sender, EventArgs e)
    {
        DialogResult confirm = MessageBox.Show(
            "Oturumu kapatıp giriş ekranına dönmek istiyor musunuz?",
            "Oturumu Kapat",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        _authService.Logout();
        LogoutRequested = true;
        Close();
    }

    // Çıkış menüsü seçildiğinde oturumu kapatarak uygulamayı tamamen sonlandırır.
    private void mnuExit_Click(object? sender, EventArgs e)
    {
        _authService.Logout();
        LogoutRequested = false;
        Close();
    }

    #endregion
}
