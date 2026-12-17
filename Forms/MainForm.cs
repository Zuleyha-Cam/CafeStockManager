using CafeStockManager.DataAccess;
using CafeStockManager.Services;
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

/// <summary>
/// Enumeration of the 5 primary modules hosted inside <see cref="MainForm"/>.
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
/// Main application shell featuring top MenuStrip, cafe-themed sidebar navigation,
/// role-aware session indicators, and modular content hosting.
/// </summary>
public partial class MainForm : Form
{
    private readonly AuthService _authService;

    private AppModule _activeModule = AppModule.Dashboard;

    /// <summary>
    /// Gets whether the user closed MainForm via Logout so Program.cs can return to LoginForm.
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

    private void ApplyThemeAndSessionState()
    {
        ThemeHelper.StyleSecondaryButton(btnHeaderLogout);
        ThemeHelper.StyleSecondaryButton(btnSidebarLogout);

        string fullName = CurrentSession.DisplayName;
        string roleText = CurrentSession.RoleDisplayName;
        bool isAdmin = CurrentSession.IsAdmin;

        lblUserGreeting.Text = fullName;
        lblRoleBadge.Text = isAdmin ? "ADMIN • Tam Yetki" : "STAFF • Operasyonel Yetki";
        lblRoleBadge.BackColor = isAdmin ? ThemeHelper.RoastAccent : ThemeHelper.ChampagneGold;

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

        menuStripMain.ForeColor = ThemeHelper.TextPrimary;
        statusStripMain.ForeColor = ThemeHelper.TextSecondary;

        tsslUser.Text = $"Kullanıcı: {fullName} ({CurrentSession.CurrentUser?.Username ?? "-"})";
        tsslRole.Text = $"Rol: {roleText}";
        tsslDatabase.Text = $"MySQL: {DatabaseHelper.DatabaseName} (Bağlı)";

        // Reflect role privileges visually in sidebar & menu labels
        if (!isAdmin)
        {
            btnNavCategoriesSuppliers.Text = "Kategori && Tedarikçi (Salt Okunur)";
            mnuNavCategoriesSuppliers.Text = "3. Kategori && Tedarikçi (Salt Okunur)";
        }

        PositionHeaderControls();
        pnlHeader.Resize += (_, _) => PositionHeaderControls();
    }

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

    private void UpdateSidebarSelection()
    {
        ThemeHelper.StyleSidebarButton(btnNavDashboard, _activeModule == AppModule.Dashboard);
        ThemeHelper.StyleSidebarButton(btnNavProducts, _activeModule == AppModule.Products);
        ThemeHelper.StyleSidebarButton(btnNavCategoriesSuppliers, _activeModule == AppModule.CategoriesAndSuppliers);
        ThemeHelper.StyleSidebarButton(btnNavTransactions, _activeModule == AppModule.StockTransactions);
        ThemeHelper.StyleSidebarButton(btnNavReports, _activeModule == AppModule.Reports);
    }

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

    private void mnuExit_Click(object? sender, EventArgs e)
    {
        _authService.Logout();
        LogoutRequested = false;
        Close();
    }
}
