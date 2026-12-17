using CafeStockManager.DataAccess;
using CafeStockManager.Forms;
using CafeStockManager.Services;

namespace CafeStockManager;

internal static class Program
{
    /// <summary>
    /// Uygulamanın ana giriş noktasıdır; veritabanını hazırlar ve oturum döngüsünü yönetir.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Uygulama açılışında veritabanı ve tabloların hazır olduğundan emin olunur.
        try
        {
            DatabaseHelper.InitializeDatabase();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Uygulama başlatılırken veritabanı hatası oluştu:\n{ex.Message}",
                "CafeStockManager - Başlatma Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        // Kullanıcı çıkış (Logout) yaptığında uygulamanın kapanmadan yeniden giriş ekranına dönebilmesi için döngü kullanılır.
        while (true)
        {
            CurrentSession.EndSession();

            using var loginForm = new LoginForm();
            DialogResult loginResult = loginForm.ShowDialog();
            if (loginResult != DialogResult.OK || !CurrentSession.IsAuthenticated)
            {
                break;
            }

            using var mainForm = new MainForm();
            Application.Run(mainForm);

            if (!mainForm.LogoutRequested)
            {
                break;
            }
        }
    }
}
