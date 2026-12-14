using System.Globalization;
using CafeStockManager.DataAccess;
using CafeStockManager.Models;
using Microsoft.Data.Sqlite;

namespace CafeStockManager.Services;

/// <summary>
/// Service handling atomic stock movements (IN, OUT, WASTE), stock sufficiency validation,
/// and filtered stock transaction history queries.
/// </summary>
public sealed class StockTransactionService
{
    private static readonly string[] AllowedTypes = ["IN", "OUT", "WASTE"];

    /// <summary>
    /// Records a stock movement inside a SQLite transaction and updates Products.CurrentStock atomically.
    /// </summary>
    public int RecordMovement(
        int productId,
        int userId,
        string transactionType,
        decimal quantity,
        decimal unitPrice,
        DateTime transactionDate,
        string notes)
    {
        if (productId <= 0)
        {
            throw new ArgumentException("Lütfen geçerli bir ürün seçiniz.", nameof(productId));
        }

        if (userId <= 0)
        {
            throw new ArgumentException("Geçerli bir kullanıcı oturumu bulunamadı.", nameof(userId));
        }

        string normalizedType = transactionType?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!AllowedTypes.Contains(normalizedType))
        {
            throw new ArgumentException("Hareket tipi IN, OUT veya WASTE olmalıdır.", nameof(transactionType));
        }

        if (quantity <= 0)
        {
            throw new ArgumentException("Miktar sıfırdan büyük olmalıdır.", nameof(quantity));
        }

        if (unitPrice < 0)
        {
            throw new ArgumentException("Birim fiyat negatif olamaz.", nameof(unitPrice));
        }

        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var dbTransaction = connection.BeginTransaction();

            try
            {
                string productName;
                string productUnit;
                decimal currentStock;

                using (var checkCmd = connection.CreateCommand())
                {
                    checkCmd.Transaction = dbTransaction;
                    checkCmd.CommandText = @"
                        SELECT Name, Unit, CurrentStock
                        FROM Products
                        WHERE Id = @ProductId;";
                    checkCmd.Parameters.AddWithValue("@ProductId", productId);

                    using var reader = checkCmd.ExecuteReader();
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException("Seçilen ürün veritabanında bulunamadı.");
                    }

                    productName = reader.GetString(0);
                    productUnit = reader.GetString(1);
                    currentStock = reader.GetDecimal(2);
                }

                if ((normalizedType == "OUT" || normalizedType == "WASTE") && currentStock < quantity)
                {
                    throw new InvalidOperationException(
                        $"Yetersiz stok! '{productName}' için mevcut stok {currentStock:N2} {productUnit}, talep edilen miktar {quantity:N2} {productUnit}.");
                }

                decimal stockDelta = normalizedType == "IN" ? quantity : -quantity;

                using (var updateCmd = connection.CreateCommand())
                {
                    updateCmd.Transaction = dbTransaction;
                    updateCmd.CommandText = @"
                        UPDATE Products
                        SET CurrentStock = CurrentStock + @StockDelta
                        WHERE Id = @ProductId;";
                    updateCmd.Parameters.AddWithValue("@StockDelta", stockDelta);
                    updateCmd.Parameters.AddWithValue("@ProductId", productId);
                    updateCmd.ExecuteNonQuery();
                }

                int newTransactionId;
                using (var insertCmd = connection.CreateCommand())
                {
                    insertCmd.Transaction = dbTransaction;
                    insertCmd.CommandText = @"
                        INSERT INTO StockTransactions (ProductId, UserId, TransactionType, Quantity, UnitPrice, TransactionDate, Notes, CreatedAt)
                        VALUES (@ProductId, @UserId, @TransactionType, @Quantity, @UnitPrice, @TransactionDate, @Notes, @CreatedAt);
                        SELECT last_insert_rowid();";

                    insertCmd.Parameters.AddWithValue("@ProductId", productId);
                    insertCmd.Parameters.AddWithValue("@UserId", userId);
                    insertCmd.Parameters.AddWithValue("@TransactionType", normalizedType);
                    insertCmd.Parameters.AddWithValue("@Quantity", quantity);
                    insertCmd.Parameters.AddWithValue("@UnitPrice", unitPrice);
                    insertCmd.Parameters.AddWithValue("@TransactionDate", transactionDate.ToString("O", CultureInfo.InvariantCulture));
                    insertCmd.Parameters.AddWithValue("@Notes", notes?.Trim() ?? string.Empty);
                    insertCmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now.ToString("O", CultureInfo.InvariantCulture));

                    newTransactionId = Convert.ToInt32(insertCmd.ExecuteScalar(), CultureInfo.InvariantCulture);
                }

                dbTransaction.Commit();
                return newTransactionId;
            }
            catch
            {
                dbTransaction.Rollback();
                throw;
            }
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (ArgumentException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Stok hareketi kaydedilirken veritabanı hatası oluştu.", ex);
        }
    }

    /// <summary>
    /// Retrieves stock transactions filtered by optional date range, transaction type, and search text.
    /// </summary>
    public List<StockTransaction> GetFilteredTransactions(
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? transactionType = null,
        string? searchKeyword = null)
    {
        var results = new List<StockTransaction>();
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();

            string? normalizedType = string.IsNullOrWhiteSpace(transactionType) ||
                                     string.Equals(transactionType, "Tümü", StringComparison.OrdinalIgnoreCase)
                ? null
                : transactionType.Trim().ToUpperInvariant();

            string? pattern = string.IsNullOrWhiteSpace(searchKeyword)
                ? null
                : $"%{searchKeyword.Trim()}%";

            string? startStr = startDate?.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string? endStr = endDate?.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            command.CommandText = @"
                SELECT st.Id,
                       st.ProductId,
                       p.Name AS ProductName,
                       st.UserId,
                       u.FullName AS UserFullName,
                       st.TransactionType,
                       st.Quantity,
                       st.UnitPrice,
                       st.TransactionDate,
                       st.Notes,
                       st.CreatedAt
                FROM StockTransactions st
                INNER JOIN Products p ON st.ProductId = p.Id
                INNER JOIN Users u ON st.UserId = u.Id
                WHERE (@StartDate IS NULL OR substr(st.TransactionDate, 1, 10) >= @StartDate)
                  AND (@EndDate IS NULL OR substr(st.TransactionDate, 1, 10) <= @EndDate)
                  AND (@TransactionType IS NULL OR st.TransactionType = @TransactionType)
                  AND (@Search IS NULL OR p.Name LIKE @Search OR p.SKU LIKE @Search OR st.Notes LIKE @Search OR u.FullName LIKE @Search)
                ORDER BY st.TransactionDate DESC, st.Id DESC;";

            command.Parameters.AddWithValue("@StartDate", (object?)startStr ?? DBNull.Value);
            command.Parameters.AddWithValue("@EndDate", (object?)endStr ?? DBNull.Value);
            command.Parameters.AddWithValue("@TransactionType", (object?)normalizedType ?? DBNull.Value);
            command.Parameters.AddWithValue("@Search", (object?)pattern ?? DBNull.Value);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                results.Add(MapTransaction(reader));
            }
            return results;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Stok hareket geçmişi yüklenirken hata oluştu.", ex);
        }
    }

    private static StockTransaction MapTransaction(SqliteDataReader reader)
    {
        return new StockTransaction(
            id: reader.GetInt32(0),
            productId: reader.GetInt32(1),
            productName: reader.GetString(2),
            userId: reader.GetInt32(3),
            userFullName: reader.GetString(4),
            transactionType: reader.GetString(5),
            quantity: reader.GetDecimal(6),
            unitPrice: reader.GetDecimal(7),
            transactionDate: DateTime.Parse(reader.GetString(8), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            notes: reader.GetString(9),
            createdAt: DateTime.Parse(reader.GetString(10), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
        );
    }
}
