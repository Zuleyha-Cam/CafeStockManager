using System.Globalization;
using CafeStockManager.DataAccess;
using CafeStockManager.Models;
using CafeStockManager.Utils;
using MySqlConnector;

namespace CafeStockManager.Services;

/// <summary>
/// Represents aggregated inventory metrics for a single product category.
/// </summary>
public sealed class CategoryStockSummary
{
    public int CategoryId { get; init; }
    public string CategoryName { get; init; } = string.Empty;
    public int ProductCount { get; init; }
    public decimal TotalStockQuantity { get; init; }
    public decimal TotalInventoryValue { get; init; }
}

/// <summary>
/// Aggregated snapshot of live KPIs, low-stock alerts, and category distributions for the Dashboard.
/// </summary>
public sealed class DashboardSummary
{
    public int TotalProductsCount { get; init; }
    public int LowStockProductsCount { get; init; }
    public int TotalTransactionsCount { get; init; }
    public int TodayTransactionsCount { get; init; }
    public decimal TotalInventoryValue { get; init; }
    public List<Product> LowStockProducts { get; init; } = new();
    public List<CategoryStockSummary> CategorySummaries { get; init; } = new();
}

/// <summary>
/// Service that queries cafestock_db via repositories and MySQL aggregations
/// to produce live Dashboard metrics.
/// </summary>
public sealed class DashboardService
{
    private readonly ProductRepository _productRepository;

    public DashboardService() : this(new ProductRepository())
    {
    }

    public DashboardService(ProductRepository productRepository)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
    }

    /// <summary>
    /// Fetches live KPI counts, estimated total inventory value, critical low-stock items,
    /// and category-wise stock summaries from cafestock_db.
    /// </summary>
    public DashboardSummary GetDashboardSummary()
    {
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();

            int totalProductsCount;
            decimal totalInventoryValue;
            using (var productStatsCmd = connection.CreateCommand())
            {
                productStatsCmd.CommandText = @"
                    SELECT COUNT(1),
                           COALESCE(SUM(CurrentStock * UnitPrice), 0)
                    FROM Products;";
                using var reader = productStatsCmd.ExecuteReader();
                if (reader.Read())
                {
                    totalProductsCount = Convert.ToInt32(reader.GetValue(0), CultureInfo.InvariantCulture);
                    totalInventoryValue = reader.GetDecimal(1);
                }
                else
                {
                    totalProductsCount = 0;
                    totalInventoryValue = 0m;
                }
            }

            int totalTransactionsCount;
            int todayTransactionsCount;
            DateTime todayStart = DateTime.Today;
            DateTime tomorrowStart = todayStart.AddDays(1);
            using (var txStatsCmd = connection.CreateCommand())
            {
                txStatsCmd.CommandText = @"
                    SELECT COUNT(1),
                           COALESCE(SUM(CASE WHEN TransactionDate >= @TodayStart AND TransactionDate < @TomorrowStart THEN 1 ELSE 0 END), 0)
                    FROM StockTransactions;";
                txStatsCmd.Parameters.AddWithValue("@TodayStart", todayStart);
                txStatsCmd.Parameters.AddWithValue("@TomorrowStart", tomorrowStart);
                using var reader = txStatsCmd.ExecuteReader();
                if (reader.Read())
                {
                    totalTransactionsCount = Convert.ToInt32(reader.GetValue(0), CultureInfo.InvariantCulture);
                    todayTransactionsCount = Convert.ToInt32(reader.GetValue(1), CultureInfo.InvariantCulture);
                }
                else
                {
                    totalTransactionsCount = 0;
                    todayTransactionsCount = 0;
                }
            }

            List<Product> lowStockProducts = _productRepository.GetLowStockProducts();

            var categorySummaries = new List<CategoryStockSummary>();
            using (var categoryCmd = connection.CreateCommand())
            {
                categoryCmd.CommandText = @"
                    SELECT c.Id,
                           c.Name,
                           COUNT(p.Id) AS ProductCount,
                           COALESCE(SUM(p.CurrentStock), 0) AS TotalQty,
                           COALESCE(SUM(p.CurrentStock * p.UnitPrice), 0) AS TotalValue
                    FROM Categories c
                    LEFT JOIN Products p ON p.CategoryId = c.Id
                    GROUP BY c.Id, c.Name
                    ORDER BY TotalValue DESC, ProductCount DESC, c.Name ASC;";

                using var reader = categoryCmd.ExecuteReader();
                while (reader.Read())
                {
                    categorySummaries.Add(new CategoryStockSummary
                    {
                        CategoryId = reader.GetInt32(0),
                        CategoryName = reader.GetString(1),
                        ProductCount = Convert.ToInt32(reader.GetValue(2), CultureInfo.InvariantCulture),
                        TotalStockQuantity = reader.GetDecimal(3),
                        TotalInventoryValue = reader.GetDecimal(4)
                    });
                }
            }

            return new DashboardSummary
            {
                TotalProductsCount = totalProductsCount,
                LowStockProductsCount = lowStockProducts.Count,
                TotalTransactionsCount = totalTransactionsCount,
                TodayTransactionsCount = todayTransactionsCount,
                TotalInventoryValue = totalInventoryValue,
                LowStockProducts = lowStockProducts,
                CategorySummaries = categorySummaries
            };
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, "Dashboard verileri yüklenirken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Dashboard verileri yüklenirken veritabanı hatası oluştu.", ex);
        }
    }
}
