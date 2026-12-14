#nullable enable
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer? components = null;
    private Panel pnlHeader = null!;
    private Label lblBrandTitle = null!;
    private Label lblBrandSubtitle = null!;
    private Panel pnlCard = null!;
    private GroupBox grpCredentials = null!;
    private Label lblUsername = null!;
    private TextBox txtUsername = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private CheckBox chkShowPassword = null!;
    private Label lblError = null!;
    private Button btnLogin = null!;
    private Button btnCancel = null!;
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
        lblBrandTitle = new Label();
        lblBrandSubtitle = new Label();
        pnlCard = new Panel();
        grpCredentials = new GroupBox();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        chkShowPassword = new CheckBox();
        lblError = new Label();
        btnLogin = new Button();
        btnCancel = new Button();
        lblDemoHint = new Label();
        pnlHeader.SuspendLayout();
        pnlCard.SuspendLayout();
        grpCredentials.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = ThemeHelper.EspressoDark;
        pnlHeader.Controls.Add(lblBrandSubtitle);
        pnlHeader.Controls.Add(lblBrandTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(24, 16, 24, 12);
        pnlHeader.Size = new Size(460, 88);
        pnlHeader.TabIndex = 0;
        // 
        // lblBrandTitle
        // 
        lblBrandTitle.AutoSize = true;
        lblBrandTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblBrandTitle.ForeColor = ThemeHelper.TextOnDark;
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
        lblBrandSubtitle.ForeColor = ThemeHelper.CaramelHighlight;
        lblBrandSubtitle.Location = new Point(25, 49);
        lblBrandSubtitle.Name = "lblBrandSubtitle";
        lblBrandSubtitle.Size = new Size(268, 17);
        lblBrandSubtitle.TabIndex = 1;
        lblBrandSubtitle.Text = "Kafe Envanter ve Stok Takip Sistemi";
        // 
        // pnlCard
        // 
        pnlCard.BackColor = ThemeHelper.CreamBackground;
        pnlCard.Controls.Add(lblDemoHint);
        pnlCard.Controls.Add(grpCredentials);
        pnlCard.Dock = DockStyle.Fill;
        pnlCard.Location = new Point(0, 88);
        pnlCard.Name = "pnlCard";
        pnlCard.Padding = new Padding(24);
        pnlCard.Size = new Size(460, 322);
        pnlCard.TabIndex = 1;
        // 
        // grpCredentials
        // 
        grpCredentials.BackColor = ThemeHelper.CardSurface;
        grpCredentials.Controls.Add(btnCancel);
        grpCredentials.Controls.Add(btnLogin);
        grpCredentials.Controls.Add(lblError);
        grpCredentials.Controls.Add(chkShowPassword);
        grpCredentials.Controls.Add(txtPassword);
        grpCredentials.Controls.Add(lblPassword);
        grpCredentials.Controls.Add(txtUsername);
        grpCredentials.Controls.Add(lblUsername);
        grpCredentials.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular);
        grpCredentials.ForeColor = ThemeHelper.TextPrimary;
        grpCredentials.Location = new Point(24, 20);
        grpCredentials.Name = "grpCredentials";
        grpCredentials.Padding = new Padding(16);
        grpCredentials.Size = new Size(412, 256);
        grpCredentials.TabIndex = 0;
        grpCredentials.TabStop = false;
        grpCredentials.Text = "Kullanıcı Girişi";
        // 
        // lblUsername
        // 
        lblUsername.AutoSize = true;
        lblUsername.Font = ThemeHelper.BodyBoldFont;
        lblUsername.ForeColor = ThemeHelper.TextPrimary;
        lblUsername.Location = new Point(20, 34);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(96, 17);
        lblUsername.TabIndex = 0;
        lblUsername.Text = "Kullanıcı Adı:";
        // 
        // txtUsername
        // 
        txtUsername.BorderStyle = BorderStyle.FixedSingle;
        txtUsername.Font = new Font("Segoe UI", 10F);
        txtUsername.Location = new Point(20, 56);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(370, 25);
        txtUsername.TabIndex = 1;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Font = ThemeHelper.BodyBoldFont;
        lblPassword.ForeColor = ThemeHelper.TextPrimary;
        lblPassword.Location = new Point(20, 94);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(42, 17);
        lblPassword.TabIndex = 2;
        lblPassword.Text = "Şifre:";
        // 
        // txtPassword
        // 
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.Location = new Point(20, 116);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(370, 25);
        txtPassword.TabIndex = 3;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // chkShowPassword
        // 
        chkShowPassword.AutoSize = true;
        chkShowPassword.Font = ThemeHelper.CaptionFont;
        chkShowPassword.ForeColor = ThemeHelper.TextSecondary;
        chkShowPassword.Location = new Point(20, 148);
        chkShowPassword.Name = "chkShowPassword";
        chkShowPassword.Size = new Size(106, 19);
        chkShowPassword.TabIndex = 4;
        chkShowPassword.Text = "Şifreyi Göster";
        chkShowPassword.UseVisualStyleBackColor = true;
        chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
        // 
        // lblError
        // 
        lblError.Font = ThemeHelper.CaptionFont;
        lblError.ForeColor = ThemeHelper.DangerRed;
        lblError.Location = new Point(20, 173);
        lblError.Name = "lblError";
        lblError.Size = new Size(370, 28);
        lblError.TabIndex = 5;
        lblError.Text = "";
        lblError.Visible = false;
        // 
        // btnLogin
        // 
        btnLogin.Location = new Point(230, 206);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(160, 34);
        btnLogin.TabIndex = 6;
        btnLogin.Text = "Giriş Yap";
        btnLogin.Click += btnLogin_Click;
        // 
        // btnCancel
        // 
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(120, 206);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(100, 34);
        btnCancel.TabIndex = 7;
        btnCancel.Text = "İptal";
        btnCancel.Click += btnCancel_Click;
        // 
        // lblDemoHint
        // 
        lblDemoHint.AutoSize = true;
        lblDemoHint.Font = ThemeHelper.CaptionFont;
        lblDemoHint.ForeColor = ThemeHelper.TextSecondary;
        lblDemoHint.Location = new Point(24, 286);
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
        BackColor = ThemeHelper.CreamBackground;
        ClientSize = new Size(460, 410);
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
