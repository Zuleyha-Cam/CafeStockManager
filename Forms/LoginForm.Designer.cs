#nullable enable
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer? components = null;
    private Panel pnlHeader = null!;
    private Panel pnlHeaderGoldLine = null!;
    private Label lblBrandTitle = null!;
    private Label lblBrandSubtitle = null!;
    private Panel pnlCard = null!;
    private RoundedPanel grpCredentials = null!;
    private Label lblUsername = null!;
    private TextBox txtUsername = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private CheckBox chkShowPassword = null!;
    private Label lblQuickFill = null!;
    private LinkLabel lnkFillAdmin = null!;
    private LinkLabel lnkFillBarista = null!;
    private Label lblError = null!;
    private RoundedButton btnLogin = null!;
    private RoundedButton btnCancel = null!;
    private Label lblDemoHint = null!;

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
        pnlHeader = new Panel();
        pnlHeaderGoldLine = new Panel();
        lblBrandTitle = new Label();
        lblBrandSubtitle = new Label();
        pnlCard = new Panel();
        grpCredentials = new RoundedPanel();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        chkShowPassword = new CheckBox();
        lblQuickFill = new Label();
        lnkFillAdmin = new LinkLabel();
        lnkFillBarista = new LinkLabel();
        lblError = new Label();
        btnLogin = new RoundedButton();
        btnCancel = new RoundedButton();
        lblDemoHint = new Label();
        pnlHeader.SuspendLayout();
        pnlCard.SuspendLayout();
        grpCredentials.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(239, 230, 218);
        pnlHeader.Controls.Add(lblBrandSubtitle);
        pnlHeader.Controls.Add(lblBrandTitle);
        pnlHeader.Controls.Add(pnlHeaderGoldLine);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(24, 16, 24, 12);
        pnlHeader.Size = new Size(460, 90);
        pnlHeader.TabIndex = 0;
        // 
        // pnlHeaderGoldLine
        // 
        pnlHeaderGoldLine.BackColor = Color.FromArgb(92, 145, 114);
        pnlHeaderGoldLine.Dock = DockStyle.Bottom;
        pnlHeaderGoldLine.Location = new Point(0, 88);
        pnlHeaderGoldLine.Name = "pnlHeaderGoldLine";
        pnlHeaderGoldLine.Size = new Size(460, 2);
        pnlHeaderGoldLine.TabIndex = 2;
        // 
        // lblBrandTitle
        // 
        lblBrandTitle.AutoSize = true;
        lblBrandTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblBrandTitle.ForeColor = Color.FromArgb(46, 37, 32);
        lblBrandTitle.Location = new Point(24, 16);
        lblBrandTitle.Name = "lblBrandTitle";
        lblBrandTitle.Size = new Size(204, 30);
        lblBrandTitle.TabIndex = 0;
        lblBrandTitle.Text = "CafeStockManager";
        // 
        // lblBrandSubtitle
        // 
        lblBrandSubtitle.AutoSize = true;
        lblBrandSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblBrandSubtitle.ForeColor = Color.FromArgb(104, 91, 83);
        lblBrandSubtitle.Location = new Point(25, 49);
        lblBrandSubtitle.Name = "lblBrandSubtitle";
        lblBrandSubtitle.Size = new Size(268, 17);
        lblBrandSubtitle.TabIndex = 1;
        lblBrandSubtitle.Text = "Kafe Envanter ve Stok Takip Sistemi";
        // 
        // pnlCard
        // 
        pnlCard.BackColor = Color.FromArgb(235, 242, 236);
        pnlCard.Controls.Add(lblDemoHint);
        pnlCard.Controls.Add(grpCredentials);
        pnlCard.Dock = DockStyle.Fill;
        pnlCard.Location = new Point(0, 90);
        pnlCard.Name = "pnlCard";
        pnlCard.Padding = new Padding(24);
        pnlCard.Size = new Size(460, 372);
        pnlCard.TabIndex = 1;
        // 
        // grpCredentials
        // 
        grpCredentials.Controls.Add(btnCancel);
        grpCredentials.Controls.Add(btnLogin);
        grpCredentials.Controls.Add(lblError);
        grpCredentials.Controls.Add(lnkFillBarista);
        grpCredentials.Controls.Add(lnkFillAdmin);
        grpCredentials.Controls.Add(lblQuickFill);
        grpCredentials.Controls.Add(chkShowPassword);
        grpCredentials.Controls.Add(txtPassword);
        grpCredentials.Controls.Add(lblPassword);
        grpCredentials.Controls.Add(txtUsername);
        grpCredentials.Controls.Add(lblUsername);
        grpCredentials.Location = new Point(24, 20);
        grpCredentials.Name = "grpCredentials";
        grpCredentials.Padding = new Padding(20, 46, 20, 20);
        grpCredentials.Size = new Size(412, 304);
        grpCredentials.TabIndex = 0;
        grpCredentials.Text = "Kullanıcı Girişi";
        // 
        // lblUsername
        // 
        lblUsername.AutoSize = true;
        lblUsername.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblUsername.ForeColor = Color.FromArgb(46, 37, 32);
        lblUsername.Location = new Point(20, 50);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(96, 17);
        lblUsername.TabIndex = 0;
        lblUsername.Text = "Kullanıcı Adı:";
        // 
        // txtUsername
        // 
        txtUsername.BorderStyle = BorderStyle.FixedSingle;
        txtUsername.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtUsername.Location = new Point(20, 72);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(370, 26);
        txtUsername.TabIndex = 1;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblPassword.ForeColor = Color.FromArgb(46, 37, 32);
        lblPassword.Location = new Point(20, 110);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(42, 17);
        lblPassword.TabIndex = 2;
        lblPassword.Text = "Şifre:";
        // 
        // txtPassword
        // 
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtPassword.Location = new Point(20, 132);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(370, 26);
        txtPassword.TabIndex = 3;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // chkShowPassword
        // 
        chkShowPassword.AutoSize = true;
        chkShowPassword.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        chkShowPassword.ForeColor = Color.FromArgb(104, 91, 83);
        chkShowPassword.Location = new Point(20, 166);
        chkShowPassword.Name = "chkShowPassword";
        chkShowPassword.Size = new Size(106, 19);
        chkShowPassword.TabIndex = 4;
        chkShowPassword.Text = "Şifreyi Göster";
        chkShowPassword.UseVisualStyleBackColor = true;
        chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
        // 
        // lblQuickFill
        // 
        lblQuickFill.AutoSize = true;
        lblQuickFill.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblQuickFill.ForeColor = Color.FromArgb(104, 91, 83);
        lblQuickFill.Location = new Point(20, 192);
        lblQuickFill.Name = "lblQuickFill";
        lblQuickFill.Size = new Size(76, 15);
        lblQuickFill.TabIndex = 5;
        lblQuickFill.Text = "Hızlı Doldur:";
        // 
        // lnkFillAdmin
        // 
        lnkFillAdmin.ActiveLinkColor = Color.FromArgb(196, 132, 88);
        lnkFillAdmin.AutoSize = true;
        lnkFillAdmin.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular);
        lnkFillAdmin.LinkBehavior = LinkBehavior.HoverUnderline;
        lnkFillAdmin.LinkColor = Color.FromArgb(92, 145, 114);
        lnkFillAdmin.Location = new Point(100, 192);
        lnkFillAdmin.Name = "lnkFillAdmin";
        lnkFillAdmin.Size = new Size(80, 15);
        lnkFillAdmin.TabIndex = 6;
        lnkFillAdmin.TabStop = true;
        lnkFillAdmin.Text = "Admin Doldur";
        lnkFillAdmin.VisitedLinkColor = Color.FromArgb(92, 145, 114);
        lnkFillAdmin.LinkClicked += lnkFillAdmin_LinkClicked;
        // 
        // lnkFillBarista
        // 
        lnkFillBarista.ActiveLinkColor = Color.FromArgb(196, 132, 88);
        lnkFillBarista.AutoSize = true;
        lnkFillBarista.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular);
        lnkFillBarista.LinkBehavior = LinkBehavior.HoverUnderline;
        lnkFillBarista.LinkColor = Color.FromArgb(92, 145, 114);
        lnkFillBarista.Location = new Point(196, 192);
        lnkFillBarista.Name = "lnkFillBarista";
        lnkFillBarista.Size = new Size(84, 15);
        lnkFillBarista.TabIndex = 7;
        lnkFillBarista.TabStop = true;
        lnkFillBarista.Text = "Barista Doldur";
        lnkFillBarista.VisitedLinkColor = Color.FromArgb(92, 145, 114);
        lnkFillBarista.LinkClicked += lnkFillBarista_LinkClicked;
        // 
        // lblError
        // 
        lblError.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblError.ForeColor = Color.FromArgb(168, 74, 67);
        lblError.Location = new Point(20, 214);
        lblError.Name = "lblError";
        lblError.Size = new Size(370, 28);
        lblError.TabIndex = 8;
        lblError.Text = "";
        lblError.Visible = false;
        // 
        // btnLogin
        // 
        btnLogin.Location = new Point(230, 248);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(160, 36);
        btnLogin.TabIndex = 9;
        btnLogin.Text = "✓ Giriş Yap";
        btnLogin.Click += btnLogin_Click;
        // 
        // btnCancel
        // 
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(120, 248);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(100, 36);
        btnCancel.TabIndex = 10;
        btnCancel.Text = "İptal";
        btnCancel.Click += btnCancel_Click;
        // 
        // lblDemoHint
        // 
        lblDemoHint.AutoSize = true;
        lblDemoHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblDemoHint.ForeColor = Color.FromArgb(104, 91, 83);
        lblDemoHint.Location = new Point(24, 336);
        lblDemoHint.Name = "lblDemoHint";
        lblDemoHint.Size = new Size(274, 15);
        lblDemoHint.TabIndex = 1;
        lblDemoHint.Text = "Demo hesaplar: admin / admin123  |  barista / barista123";
        // 
        // LoginForm
        // 
        AcceptButton = btnLogin;
        CancelButton = btnCancel;
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(235, 242, 236);
        ClientSize = new Size(460, 462);
        Controls.Add(pnlCard);
        Controls.Add(pnlHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "CafeStockManager - Giriş";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlCard.ResumeLayout(false);
        pnlCard.PerformLayout();
        grpCredentials.ResumeLayout(false);
        grpCredentials.PerformLayout();
        ResumeLayout(false);
    }

    #endregion
}
