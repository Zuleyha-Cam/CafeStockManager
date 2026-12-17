using CafeStockManager.DataAccess;
using CafeStockManager.Utils;

namespace CafeStockManager.Services;

/// <summary>
/// Application startup service responsible for initializing the MySQL database
/// and exposing repository summary diagnostics.
/// </summary>
public sealed class DatabaseInitializationService
{
    public void Initialize()
    {
        DatabaseHelper.InitializeDatabase();
    }

    public string GetStartupSummary()
    {
        var userRepo = new UserRepository();
        var categoryRepo = new CategoryRepository();
        var supplierRepo = new SupplierRepository();
        var productRepo = new ProductRepository();
        var transactionRepo = new StockTransactionRepository();

        int usersCount = userRepo.GetAll().Count;
        int categoriesCount = categoryRepo.GetAll().Count;
        int suppliersCount = supplierRepo.GetAll().Count;
        int productsCount = productRepo.GetAll().Count;
        int lowStockCount = productRepo.GetLowStockProducts().Count;
        int transactionsCount = transactionRepo.GetAll().Count;

        return $"CafeStockManager - Core Architecture Initialized\n\n" +
               $"Database: MySQL - {MySqlConfig.DisplayTarget}\n\n" +
               $"Users: {usersCount}\n" +
               $"Categories: {categoriesCount}\n" +
               $"Suppliers: {suppliersCount}\n" +
               $"Products: {productsCount} (Low Stock Alerts: {lowStockCount})\n" +
               $"Stock Transactions: {transactionsCount}";
    }
}
