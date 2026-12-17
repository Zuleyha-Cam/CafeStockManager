using System.Globalization;
using CafeStockManager.DataAccess;
using CafeStockManager.Models;
using MySqlConnector;

namespace CafeStockManager.Services;

/// <summary>
/// Tek bir ürün kategorisi için özet envanter metriklerini (ürün sayısı, miktar, toplam değer) taşır.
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
/// Dashboard ekranı için canlı KPI göstergelerini, kritik stok uyarılarını ve kategori dağılımlarını bir arada sunan özet modelidir.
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
/// MySQL toplama (aggregation) sorguları ve repository katmanı üzerinden Dashboard istatistiklerini hesaplayan servis sınıfıdır.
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
    /// Veritabanından canlı KPI sayılarını, toplam envanter değerini, kritik stoklu ürünleri
    /// ve kategori bazlı stok özetlerini tek seferde derler.
    /// </summary>
    public DashboardSummary GetDashboardSummary()
    {
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();

            (int totalProductsCount, decimal totalInventoryValue) = LoadProductStats(connection);
            (int totalTransactionsCount, int todayTransactionsCount) = LoadTransactionStats(connection);
            List<Product> lowStockProducts = _productRepository.GetLowStockProducts();
            List<CategoryStockSummary> categorySummaries = LoadCategorySummaries(connection);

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
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, "Dashboard verileri yüklenirken veritabanı hatası oluştu.");
        }
    }

    // Toplam ürün sayısı ve envanterin toplam parasal değerini hesaplar.
    private static (int TotalCount, decimal TotalValue) LoadProductStats(MySqlConnection connection)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT COUNT(1),
                   COALESCE(SUM(CurrentStock * UnitPrice), 0)
            FROM Products;";

        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
        {
            return (0, 0m);
        }

        return (
            Convert.ToInt32(reader.GetValue(0), CultureInfo.InvariantCulture),
            reader.GetDecimal(1)
        );
    }

    // Toplam işlem sayısını ve bugünkü işlem adedini parametreli tarih aralığıyla sorgular.
    private static (int TotalCount, int TodayCount) LoadTransactionStats(MySqlConnection connection)
    {
        DateTime todayStart = DateTime.Today;
        DateTime tomorrowStart = todayStart.AddDays(1);

        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT COUNT(1),
                   COALESCE(SUM(CASE WHEN TransactionDate >= @TodayStart AND TransactionDate < @TomorrowStart THEN 1 ELSE 0 END), 0)
            FROM StockTransactions;";
        cmd.Parameters.AddWithValue("@TodayStart", todayStart);
        cmd.Parameters.AddWithValue("@TomorrowStart", tomorrowStart);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
        {
            return (0, 0);
        }

        return (
            Convert.ToInt32(reader.GetValue(0), CultureInfo.InvariantCulture),
            Convert.ToInt32(reader.GetValue(1), CultureInfo.InvariantCulture)
        );
    }

    // Kategori bazlı ürün adedi, toplam miktar ve değer dağılımını GROUP BY ile hesaplar (boş kategoriler için LEFT JOIN).
    private static List<CategoryStockSummary> LoadCategorySummaries(MySqlConnection connection)
    {
        var summaries = new List<CategoryStockSummary>();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT c.Id,
                   c.Name,
                   COUNT(p.Id) AS ProductCount,
                   COALESCE(SUM(p.CurrentStock), 0) AS TotalQty,
                   COALESCE(SUM(p.CurrentStock * p.UnitPrice), 0) AS TotalValue
            FROM Categories c
            LEFT JOIN Products p ON p.CategoryId = c.Id
            GROUP BY c.Id, c.Name
            ORDER BY TotalValue DESC, ProductCount DESC, c.Name ASC;";

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            summaries.Add(new CategoryStockSummary
            {
                CategoryId = reader.GetInt32(0),
                CategoryName = reader.GetString(1),
                ProductCount = Convert.ToInt32(reader.GetValue(2), CultureInfo.InvariantCulture),
                TotalStockQuantity = reader.GetDecimal(3),
                TotalInventoryValue = reader.GetDecimal(4)
            });
        }

        return summaries;
    }
}
