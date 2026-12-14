using CafeStockManager.DataAccess;
using CafeStockManager.Forms;
using CafeStockManager.Services;

namespace CafeStockManager;

internal static class Program
{
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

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
