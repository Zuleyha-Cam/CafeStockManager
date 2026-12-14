using CafeStockManager.Services;
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

/// <summary>
/// Authentication screen that validates user credentials against SQLite
/// and initializes the active <see cref="CurrentSession"/>.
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

    private void ApplyTheme()
    {
        ThemeHelper.StylePrimaryButton(btnLogin);
        ThemeHelper.StyleSecondaryButton(btnCancel);

        txtUsername.TextChanged += (_, _) => ClearError();
        txtPassword.TextChanged += (_, _) => ClearError();
    }

    private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
    {
        txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        AttemptLogin();
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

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
}
