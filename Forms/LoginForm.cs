using CafeStockManager.Services;
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

/// <summary>
/// Kullanıcı bilgilerini MySQL veritabanına karşı doğrulayan ve başarılı girişte
/// <see cref="CurrentSession"/> oturumunu başlatan giriş ekranıdır.
/// </summary>
public partial class LoginForm : Form
{
    private readonly AuthService _authService;

    public LoginForm() : this(new AuthService())
    {
    }

    public LoginForm(AuthService authService)
    {
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        InitializeComponent();
        ApplyTheme();
    }

    #region Tema ve Demo Kısayolları

    // Buton stillerini, girdi odaklama efektini ve yazı değiştirildiğinde hata temizleme olaylarını uygular.
    private void ApplyTheme()
    {
        ThemeHelper.StyleCardPanel(grpCredentials);
        ThemeHelper.StylePrimaryButton(btnLogin);
        ThemeHelper.StyleSecondaryButton(btnCancel);
        ThemeHelper.ApplyInputFocusFeedback(this);

        txtUsername.TextChanged += (_, _) => ClearError();
        txtPassword.TextChanged += (_, _) => ClearError();
    }

    // Sunum ve hızlı test kolaylığı için Admin demo hesabını giriş alanlarına doldurur.
    private void lnkFillAdmin_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        FillDemoCredentials("admin", "admin123");
    }

    // Personel (Staff) yetkilerini göstermek üzere Barista demo hesabını giriş alanlarına doldurur.
    private void lnkFillBarista_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        FillDemoCredentials("barista", "barista123");
    }

    private void FillDemoCredentials(string username, string password)
    {
        txtUsername.Text = username;
        txtPassword.Text = password;
        ClearError();
        btnLogin.Focus();
    }

    // Şifreyi göster/gizle onay kutusuna göre parola maskeleme karakterini değiştirir.
    private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
    {
        txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
    }

    #endregion

    #region Kimlik Doğrulama İşlemleri

    // Giriş butonuna basıldığında kimlik doğrulama akışını başlatır.
    private void btnLogin_Click(object? sender, EventArgs e)
    {
        AttemptLogin();
    }

    // İptal butonuna basıldığında oturum açmadan formu kapatır.
    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    // Boş alan kontrolü yaptıktan sonra AuthService üzerinden giriş denemesini yürütür ve sonuçları kullanıcıya bildirir.
    private void AttemptLogin()
    {
        ClearError();

        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(username))
        {
            ShowError("Kullanıcı adı boş bırakılamaz.");
            txtUsername.Focus();
            return;
        }

        if (string.IsNullOrEmpty(password))
        {
            ShowError("Şifre alanı boş bırakılamaz.");
            txtPassword.Focus();
            return;
        }

        try
        {
            btnLogin.Enabled = false;
            AuthResult result = _authService.Login(username, password);

            if (!result.Success)
            {
                ShowError(result.ErrorMessage);
                txtPassword.SelectAll();
                txtPassword.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            ShowError($"Beklenmeyen bir hata oluştu: {ex.Message}");
        }
        finally
        {
            btnLogin.Enabled = true;
        }
    }

    private void ShowError(string message)
    {
        lblError.Text = message;
        lblError.Visible = true;
    }

    private void ClearError()
    {
        if (lblError.Visible)
        {
            lblError.Text = string.Empty;
            lblError.Visible = false;
        }
    }

    #endregion
}
