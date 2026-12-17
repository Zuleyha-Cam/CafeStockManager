#nullable enable
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private MenuStrip menuStripMain = null!;
    private ToolStripMenuItem mnuSession = null!;
    private ToolStripMenuItem mnuLogout = null!;
    private ToolStripMenuItem mnuExit = null!;
    private ToolStripMenuItem mnuModules = null!;
    private ToolStripMenuItem mnuNavDashboard = null!;
    private ToolStripMenuItem mnuNavProducts = null!;
    private ToolStripMenuItem mnuNavCategoriesSuppliers = null!;
    private ToolStripMenuItem mnuNavTransactions = null!;
    private ToolStripMenuItem mnuNavReports = null!;

    private Panel pnlSidebar = null!;
    private Panel pnlSidebarBrand = null!;
    private Panel pnlSidebarNav = null!;
    private Label lblAppName = null!;
    private Label lblAppTagline = null!;
    private RoundedButton btnNavDashboard = null!;
    private RoundedButton btnNavProducts = null!;
    private RoundedButton btnNavCategoriesSuppliers = null!;
    private RoundedButton btnNavTransactions = null!;
    private RoundedButton btnNavReports = null!;
    private Panel pnlSidebarFooter = null!;
    private RoundedButton btnSidebarLogout = null!;

    private Panel pnlHeader = null!;
    private Label lblActiveModule = null!;
    private Label lblRoleBadge = null!;
    private Label lblUserGreeting = null!;
    private RoundedButton btnHeaderLogout = null!;

    private Panel pnlContent = null!;

    private StatusStrip statusStripMain = null!;
    private ToolStripStatusLabel tsslUser = null!;
    private ToolStripStatusLabel tsslRole = null!;
    private ToolStripStatusLabel tsslDatabase = null!;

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
        menuStripMain = new MenuStrip();
        mnuSession = new ToolStripMenuItem();
        mnuLogout = new ToolStripMenuItem();
        mnuExit = new ToolStripMenuItem();
        mnuModules = new ToolStripMenuItem();
        mnuNavDashboard = new ToolStripMenuItem();
        mnuNavProducts = new ToolStripMenuItem();
        mnuNavCategoriesSuppliers = new ToolStripMenuItem();
        mnuNavTransactions = new ToolStripMenuItem();
        mnuNavReports = new ToolStripMenuItem();
        pnlSidebar = new Panel();
        pnlSidebarFooter = new Panel();
        btnSidebarLogout = new RoundedButton();
        pnlSidebarNav = new Panel();
        btnNavReports = new RoundedButton();
        btnNavTransactions = new RoundedButton();
        btnNavCategoriesSuppliers = new RoundedButton();
        btnNavProducts = new RoundedButton();
        btnNavDashboard = new RoundedButton();
        pnlSidebarBrand = new Panel();
        lblAppTagline = new Label();
        lblAppName = new Label();
        pnlHeader = new Panel();
        btnHeaderLogout = new RoundedButton();
        lblUserGreeting = new Label();
        lblRoleBadge = new Label();
        lblActiveModule = new Label();
        pnlContent = new Panel();
        statusStripMain = new StatusStrip();
        tsslUser = new ToolStripStatusLabel();
        tsslRole = new ToolStripStatusLabel();
        tsslDatabase = new ToolStripStatusLabel();
        menuStripMain.SuspendLayout();
        pnlSidebar.SuspendLayout();
        pnlSidebarNav.SuspendLayout();
        pnlSidebarFooter.SuspendLayout();
        pnlSidebarBrand.SuspendLayout();
        pnlHeader.SuspendLayout();
        statusStripMain.SuspendLayout();
        SuspendLayout();
        // 
        // menuStripMain
        // 
        menuStripMain.BackColor = ThemeHelper.CardSurface;
        menuStripMain.Items.AddRange(new ToolStripItem[] { mnuSession, mnuModules });
        menuStripMain.Location = new Point(0, 0);
        menuStripMain.Name = "menuStripMain";
        menuStripMain.Size = new Size(1160, 24);
        menuStripMain.TabIndex = 0;
        menuStripMain.Text = "Ana Menü";
        // 
        // mnuSession
        // 
        mnuSession.DropDownItems.AddRange(new ToolStripItem[] { mnuLogout, mnuExit });
        mnuSession.Name = "mnuSession";
        mnuSession.Size = new Size(59, 20);
        mnuSession.Text = "Oturum";
        // 
        // mnuLogout
        // 
        mnuLogout.Name = "mnuLogout";
        mnuLogout.Size = new Size(165, 22);
        mnuLogout.Text = "Oturumu Kapat";
        mnuLogout.Click += Logout_Click;
        // 
        // mnuExit
        // 
        mnuExit.Name = "mnuExit";
        mnuExit.Size = new Size(165, 22);
        mnuExit.Text = "Uygulamadan Çık";
        mnuExit.Click += mnuExit_Click;
        // 
        // mnuModules
        // 
        mnuModules.DropDownItems.AddRange(new ToolStripItem[] { mnuNavDashboard, mnuNavProducts, mnuNavCategoriesSuppliers, mnuNavTransactions, mnuNavReports });
        mnuModules.Name = "mnuModules";
        mnuModules.Size = new Size(65, 20);
        mnuModules.Text = "Modüller";
        // 
        // mnuNavDashboard
        // 
        mnuNavDashboard.Name = "mnuNavDashboard";
        mnuNavDashboard.Size = new Size(242, 22);
        mnuNavDashboard.Text = "1. Dashboard (Özet Paneli)";
        mnuNavDashboard.Click += (_, _) => NavigateToModule(AppModule.Dashboard);
        // 
        // mnuNavProducts
        // 
        mnuNavProducts.Name = "mnuNavProducts";
        mnuNavProducts.Size = new Size(242, 22);
        mnuNavProducts.Text = "2. Ürün && Stok Yönetimi";
        mnuNavProducts.Click += (_, _) => NavigateToModule(AppModule.Products);
        // 
        // mnuNavCategoriesSuppliers
        // 
        mnuNavCategoriesSuppliers.Name = "mnuNavCategoriesSuppliers";
        mnuNavCategoriesSuppliers.Size = new Size(242, 22);
        mnuNavCategoriesSuppliers.Text = "3. Kategori && Tedarikçi Yönetimi";
        mnuNavCategoriesSuppliers.Click += (_, _) => NavigateToModule(AppModule.CategoriesAndSuppliers);
        // 
        // mnuNavTransactions
        // 
        mnuNavTransactions.Name = "mnuNavTransactions";
        mnuNavTransactions.Size = new Size(242, 22);
        mnuNavTransactions.Text = "4. Stok Hareketleri";
        mnuNavTransactions.Click += (_, _) => NavigateToModule(AppModule.StockTransactions);
        // 
        // mnuNavReports
        // 
        mnuNavReports.Name = "mnuNavReports";
        mnuNavReports.Size = new Size(242, 22);
        mnuNavReports.Text = "5. Raporlar && Dışa Aktarma";
        mnuNavReports.Click += (_, _) => NavigateToModule(AppModule.Reports);
        // 
        // pnlSidebar
        // 
        pnlSidebar.BackColor = ThemeHelper.EspressoDark;
        pnlSidebar.Controls.Add(pnlSidebarNav);
        pnlSidebar.Controls.Add(pnlSidebarFooter);
        pnlSidebar.Controls.Add(pnlSidebarBrand);
        pnlSidebar.Dock = DockStyle.Left;
        pnlSidebar.Location = new Point(0, 24);
        pnlSidebar.Name = "pnlSidebar";
        pnlSidebar.Size = new Size(265, 654);
        pnlSidebar.TabIndex = 1;
        // 
        // pnlSidebarNav
        // 
        pnlSidebarNav.BackColor = ThemeHelper.EspressoDark;
        pnlSidebarNav.Controls.Add(btnNavReports);
        pnlSidebarNav.Controls.Add(btnNavTransactions);
        pnlSidebarNav.Controls.Add(btnNavCategoriesSuppliers);
        pnlSidebarNav.Controls.Add(btnNavProducts);
        pnlSidebarNav.Controls.Add(btnNavDashboard);
        pnlSidebarNav.Dock = DockStyle.Fill;
        pnlSidebarNav.Location = new Point(0, 86);
        pnlSidebarNav.Name = "pnlSidebarNav";
        pnlSidebarNav.Padding = new Padding(12, 14, 12, 10);
        pnlSidebarNav.Size = new Size(265, 508);
        pnlSidebarNav.TabIndex = 1;
        // 
        // pnlSidebarBrand
        // 
        pnlSidebarBrand.BackColor = ThemeHelper.EspressoDark;
        pnlSidebarBrand.Controls.Add(lblAppTagline);
        pnlSidebarBrand.Controls.Add(lblAppName);
        pnlSidebarBrand.Dock = DockStyle.Top;
        pnlSidebarBrand.Location = new Point(0, 0);
        pnlSidebarBrand.Name = "pnlSidebarBrand";
        pnlSidebarBrand.Size = new Size(265, 86);
        pnlSidebarBrand.TabIndex = 0;
        // 
        // lblAppName
        // 
        lblAppName.AutoSize = true;
        lblAppName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblAppName.ForeColor = ThemeHelper.TextPrimary;
        lblAppName.Location = new Point(18, 18);
        lblAppName.Name = "lblAppName";
        lblAppName.Size = new Size(180, 25);
        lblAppName.TabIndex = 0;
        lblAppName.Text = "CafeStockManager";
        // 
        // lblAppTagline
        // 
        lblAppTagline.AutoSize = true;
        lblAppTagline.Font = ThemeHelper.CaptionFont;
        lblAppTagline.ForeColor = ThemeHelper.TextSecondary;
        lblAppTagline.Location = new Point(20, 48);
        lblAppTagline.Name = "lblAppTagline";
        lblAppTagline.Size = new Size(165, 15);
        lblAppTagline.TabIndex = 1;
        lblAppTagline.Text = "Envanter & Stok Yönetimi";
        // 
        // btnNavDashboard
        // 
        btnNavDashboard.Dock = DockStyle.Top;
        btnNavDashboard.Location = new Point(0, 86);
        btnNavDashboard.Name = "btnNavDashboard";
        btnNavDashboard.Size = new Size(265, 48);
        btnNavDashboard.TabIndex = 1;
        btnNavDashboard.Text = "Dashboard (Özet Paneli)";
        btnNavDashboard.Click += (_, _) => NavigateToModule(AppModule.Dashboard);
        // 
        // btnNavProducts
        // 
        btnNavProducts.Dock = DockStyle.Top;
        btnNavProducts.Location = new Point(0, 134);
        btnNavProducts.Name = "btnNavProducts";
        btnNavProducts.Size = new Size(265, 48);
        btnNavProducts.TabIndex = 2;
        btnNavProducts.Text = "Ürün && Stok Yönetimi";
        btnNavProducts.Click += (_, _) => NavigateToModule(AppModule.Products);
        // 
        // btnNavCategoriesSuppliers
        // 
        btnNavCategoriesSuppliers.Dock = DockStyle.Top;
        btnNavCategoriesSuppliers.Location = new Point(0, 182);
        btnNavCategoriesSuppliers.Name = "btnNavCategoriesSuppliers";
        btnNavCategoriesSuppliers.Size = new Size(265, 48);
        btnNavCategoriesSuppliers.TabIndex = 3;
        btnNavCategoriesSuppliers.Text = "Kategori && Tedarikçi Yönetimi";
        btnNavCategoriesSuppliers.Click += (_, _) => NavigateToModule(AppModule.CategoriesAndSuppliers);
        // 
        // btnNavTransactions
        // 
        btnNavTransactions.Dock = DockStyle.Top;
        btnNavTransactions.Location = new Point(0, 230);
        btnNavTransactions.Name = "btnNavTransactions";
        btnNavTransactions.Size = new Size(265, 48);
        btnNavTransactions.TabIndex = 4;
        btnNavTransactions.Text = "Stok Hareketleri (Giriş/Satış/Fire)";
        btnNavTransactions.Click += (_, _) => NavigateToModule(AppModule.StockTransactions);
        // 
        // btnNavReports
        // 
        btnNavReports.Dock = DockStyle.Top;
        btnNavReports.Location = new Point(0, 278);
        btnNavReports.Name = "btnNavReports";
        btnNavReports.Size = new Size(265, 48);
        btnNavReports.TabIndex = 5;
        btnNavReports.Text = "Raporlar && Dışa Aktarma";
        btnNavReports.Click += (_, _) => NavigateToModule(AppModule.Reports);
        // 
        // pnlSidebarFooter
        // 
        pnlSidebarFooter.BackColor = ThemeHelper.EspressoDark;
        pnlSidebarFooter.Controls.Add(btnSidebarLogout);
        pnlSidebarFooter.Dock = DockStyle.Bottom;
        pnlSidebarFooter.Location = new Point(0, 594);
        pnlSidebarFooter.Name = "pnlSidebarFooter";
        pnlSidebarFooter.Padding = new Padding(16, 12, 16, 12);
        pnlSidebarFooter.Size = new Size(265, 60);
        pnlSidebarFooter.TabIndex = 6;
        // 
        // btnSidebarLogout
        // 
        btnSidebarLogout.Dock = DockStyle.Fill;
        btnSidebarLogout.Font = ThemeHelper.BodyBoldFont;
        btnSidebarLogout.ForeColor = ThemeHelper.SidebarText;
        btnSidebarLogout.Location = new Point(16, 12);
        btnSidebarLogout.Name = "btnSidebarLogout";
        btnSidebarLogout.Size = new Size(233, 38);
        btnSidebarLogout.TabIndex = 0;
        btnSidebarLogout.Text = "Oturumu Kapat";
        btnSidebarLogout.Cursor = Cursors.Hand;
        btnSidebarLogout.Click += Logout_Click;
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = ThemeHelper.CardSurface;
        pnlHeader.BorderStyle = BorderStyle.FixedSingle;
        pnlHeader.Controls.Add(btnHeaderLogout);
        pnlHeader.Controls.Add(lblUserGreeting);
        pnlHeader.Controls.Add(lblRoleBadge);
        pnlHeader.Controls.Add(lblActiveModule);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(265, 24);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(895, 68);
        pnlHeader.TabIndex = 2;
        // 
        // lblActiveModule
        // 
        lblActiveModule.AutoSize = true;
        lblActiveModule.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblActiveModule.ForeColor = ThemeHelper.TextPrimary;
        lblActiveModule.Location = new Point(22, 20);
        lblActiveModule.Name = "lblActiveModule";
        lblActiveModule.Size = new Size(216, 25);
        lblActiveModule.TabIndex = 0;
        lblActiveModule.Text = "Dashboard (Özet Paneli)";
        // 
        // lblRoleBadge
        // 
        lblRoleBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblRoleBadge.AutoSize = true;
        lblRoleBadge.Font = ThemeHelper.CaptionFont;
        lblRoleBadge.ForeColor = Color.White;
        lblRoleBadge.Location = new Point(540, 22);
        lblRoleBadge.Name = "lblRoleBadge";
        lblRoleBadge.Padding = new Padding(8, 4, 8, 4);
        lblRoleBadge.Size = new Size(80, 23);
        lblRoleBadge.TabIndex = 1;
        lblRoleBadge.Text = "Yetki";
        // 
        // lblUserGreeting
        // 
        lblUserGreeting.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblUserGreeting.AutoSize = true;
        lblUserGreeting.Font = ThemeHelper.BodyBoldFont;
        lblUserGreeting.ForeColor = ThemeHelper.TextPrimary;
        lblUserGreeting.Location = new Point(635, 24);
        lblUserGreeting.Name = "lblUserGreeting";
        lblUserGreeting.Size = new Size(130, 17);
        lblUserGreeting.TabIndex = 2;
        lblUserGreeting.Text = "Kullanıcı Adı";
        lblUserGreeting.TextAlign = ContentAlignment.MiddleRight;
        // 
        // btnHeaderLogout
        // 
        btnHeaderLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnHeaderLogout.Location = new Point(772, 16);
        btnHeaderLogout.Name = "btnHeaderLogout";
        btnHeaderLogout.Size = new Size(104, 34);
        btnHeaderLogout.TabIndex = 3;
        btnHeaderLogout.Text = "Çıkış Yap";
        btnHeaderLogout.Click += Logout_Click;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = ThemeHelper.CreamBackground;
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(265, 92);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(895, 586);
        pnlContent.TabIndex = 3;
        // 
        // statusStripMain
        // 
        statusStripMain.BackColor = ThemeHelper.CardSurface;
        statusStripMain.Items.AddRange(new ToolStripItem[] { tsslUser, tsslRole, tsslDatabase });
        statusStripMain.Location = new Point(0, 678);
        statusStripMain.Name = "statusStripMain";
        statusStripMain.Size = new Size(1160, 22);
        statusStripMain.TabIndex = 4;
        statusStripMain.Text = "Durum Çubuğu";
        // 
        // tsslUser
        // 
        tsslUser.Name = "tsslUser";
        tsslUser.Size = new Size(130, 17);
        tsslUser.Text = "Kullanıcı: -";
        // 
        // tsslRole
        // 
        tsslRole.BorderSides = ToolStripStatusLabelBorderSides.Left;
        tsslRole.Name = "tsslRole";
        tsslRole.Size = new Size(90, 17);
        tsslRole.Text = "Rol: -";
        // 
        // tsslDatabase
        // 
        tsslDatabase.BorderSides = ToolStripStatusLabelBorderSides.Left;
        tsslDatabase.Name = "tsslDatabase";
        tsslDatabase.Spring = true;
        tsslDatabase.Text = "MySQL: cafestock_db (Hazır)";
        tsslDatabase.TextAlign = ContentAlignment.MiddleRight;
        // 
        // MainForm
        // 
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = ThemeHelper.CreamBackground;
        ClientSize = new Size(1160, 700);
        Controls.Add(pnlContent);
        Controls.Add(pnlHeader);
        Controls.Add(pnlSidebar);
        Controls.Add(statusStripMain);
        Controls.Add(menuStripMain);
        MainMenuStrip = menuStripMain;
        MinimumSize = new Size(960, 620);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "CafeStockManager - Kafe Stok Yönetim Sistemi";
        menuStripMain.ResumeLayout(false);
        menuStripMain.PerformLayout();
        pnlSidebar.ResumeLayout(false);
        pnlSidebarNav.ResumeLayout(false);
        pnlSidebarFooter.ResumeLayout(false);
        pnlSidebarBrand.ResumeLayout(false);
        pnlSidebarBrand.PerformLayout();
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        statusStripMain.ResumeLayout(false);
        statusStripMain.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
