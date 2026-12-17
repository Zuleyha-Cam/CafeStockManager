using System.Globalization;
using CafeStockManager.DataAccess;
using CafeStockManager.Models;
using MySqlConnector;

namespace CafeStockManager.Services;

/// <summary>
/// Atomik stok hareketlerini (Giriş: IN, Çıkış: OUT, Fire: WASTE), stok yeterlilik denetimini
/// ve filtrelenmiş hareket geçmişi sorgularını yöneten iş mantığı servisidir.
/// </summary>
public sealed class StockTransactionService
{
    private static readonly string[] AllowedTypes = ["IN", "OUT", "WASTE"];

    #region Stok Hareketi Kaydetme (Atomik Transaction)

    /// <summary>
    /// Stok hareketini bir MySQL Transaction içinde kaydeder ve Products.CurrentStock değerini atomik olarak günceller.
    /// Çıkış veya fire işlemlerinde stok yetersizse işlemi geri alır (Rollback).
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
        string normalizedType = ValidateMovementInputs(productId, userId, transactionType, quantity, unitPrice);

        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            // Stok güncelleme ve hareket kaydının ya hep birlikte uygulanması ya da hata halinde geri alınması için transaction açılır.
            using var dbTransaction = connection.BeginTransaction();

            try
            {
                EnsureSufficientStock(connection, dbTransaction, productId, normalizedType, quantity);

                decimal stockDelta = normalizedType == "IN" ? quantity : -quantity;
                ApplyStockDelta(connection, dbTransaction, productId, stockDelta);

                int newTransactionId = InsertTransactionRecord(
                    connection,
                    dbTransaction,
                    productId,
                    userId,
                    normalizedType,
                    quantity,
                    unitPrice,
                    transactionDate,
                    notes);

                // Her iki veritabanı adımı da başarılı olduğunda transaction kalıcı olarak onaylanır (Commit).
                dbTransaction.Commit();
                return newTransactionId;
            }
            catch
            {
                // Hata durumunda ürün stoğunun tutarsız kalmaması için tüm değişiklikler geri alınır (Rollback).
                dbTransaction.Rollback();
                throw;
            }
        }
        catch (Exception ex) when (ex is not InvalidOperationException and not ArgumentException)
        {
            throw DatabaseHelper.WrapException(ex, "Stok hareketi kaydedilirken veritabanı hatası oluştu.");
        }
    }

    // Veritabanı bağlantısı açılmadan önce iş kurallarını ve giriş parametrelerini doğrular.
    private static string ValidateMovementInputs(
        int productId,
        int userId,
        string transactionType,
        decimal quantity,
        decimal unitPrice)
    {
        if (productId <= 0)
            throw new ArgumentException("Lütfen geçerli bir ürün seçiniz.", nameof(productId));

        if (userId <= 0)
            throw new ArgumentException("Geçerli bir kullanıcı oturumu bulunamadı.", nameof(userId));

        string normalizedType = transactionType?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!AllowedTypes.Contains(normalizedType))
            throw new ArgumentException("Hareket tipi IN, OUT veya WASTE olmalıdır.", nameof(transactionType));

        if (quantity <= 0)
            throw new ArgumentException("Miktar sıfırdan büyük olmalıdır.", nameof(quantity));

        if (unitPrice < 0)
            throw new ArgumentException("Birim fiyat negatif olamaz.", nameof(unitPrice));

        return normalizedType;
    }

    // Eşzamanlı yarış koşullarını önlemek için ürün satırını FOR UPDATE ile kilitleyip stok yeterliliğini denetler.
    private static void EnsureSufficientStock(
        MySqlConnection connection,
        MySqlTransaction dbTransaction,
        int productId,
        string normalizedType,
        decimal quantity)
    {
        using var checkCmd = connection.CreateCommand();
        checkCmd.Transaction = dbTransaction;
        checkCmd.CommandText = @"
            SELECT Name, Unit, CurrentStock
            FROM Products
            WHERE Id = @ProductId
            FOR UPDATE;";
        checkCmd.Parameters.AddWithValue("@ProductId", productId);

        using var reader = checkCmd.ExecuteReader();
        if (!reader.Read())
        {
            throw new InvalidOperationException("Seçilen ürün veritabanında bulunamadı.");
        }

        string productName = reader.GetString(0);
        string productUnit = reader.GetString(1);
        decimal currentStock = reader.GetDecimal(2);

        if ((normalizedType == "OUT" || normalizedType == "WASTE") && currentStock < quantity)
        {
            throw new InvalidOperationException(
                $"Yetersiz stok! '{productName}' için mevcut stok {currentStock:N2} {productUnit}, talep edilen miktar {quantity:N2} {productUnit}.");
        }
    }

    // 1. Adım: Products tablosundaki güncel stok miktarını günceller.
    private static void ApplyStockDelta(
        MySqlConnection connection,
        MySqlTransaction dbTransaction,
        int productId,
        decimal stockDelta)
    {
        using var updateCmd = connection.CreateCommand();
        updateCmd.Transaction = dbTransaction;
        updateCmd.CommandText = @"
            UPDATE Products
            SET CurrentStock = CurrentStock + @StockDelta
            WHERE Id = @ProductId;";
        updateCmd.Parameters.AddWithValue("@StockDelta", stockDelta);
        updateCmd.Parameters.AddWithValue("@ProductId", productId);
        updateCmd.ExecuteNonQuery();
    }

    // 2. Adım: Stok hareketi geçmişini StockTransactions tablosuna kaydeder.
    private static int InsertTransactionRecord(
        MySqlConnection connection,
        MySqlTransaction dbTransaction,
        int productId,
        int userId,
        string normalizedType,
        decimal quantity,
        decimal unitPrice,
        DateTime transactionDate,
        string notes)
    {
        using var insertCmd = connection.CreateCommand();
        insertCmd.Transaction = dbTransaction;
        insertCmd.CommandText = @"
            INSERT INTO StockTransactions (ProductId, UserId, TransactionType, Quantity, UnitPrice, TransactionDate, Notes, CreatedAt)
            VALUES (@ProductId, @UserId, @TransactionType, @Quantity, @UnitPrice, @TransactionDate, @Notes, @CreatedAt);
            SELECT LAST_INSERT_ID();";

        insertCmd.Parameters.AddWithValue("@ProductId", productId);
        insertCmd.Parameters.AddWithValue("@UserId", userId);
        insertCmd.Parameters.AddWithValue("@TransactionType", normalizedType);
        insertCmd.Parameters.AddWithValue("@Quantity", quantity);
        insertCmd.Parameters.AddWithValue("@UnitPrice", unitPrice);
        insertCmd.Parameters.AddWithValue("@TransactionDate", transactionDate);
        insertCmd.Parameters.AddWithValue("@Notes", notes?.Trim() ?? string.Empty);
        insertCmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);

        return Convert.ToInt32(insertCmd.ExecuteScalar(), CultureInfo.InvariantCulture);
    }

    #endregion

    #region Hareket Geçmişi Sorgulama

    /// <summary>
    /// İsteğe bağlı tarih aralığı, hareket tipi ve arama metnine göre stok hareketlerini parametreli sorguyla filtreler.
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

            DateTime? startDateTime = startDate?.Date;
            DateTime? endDateExclusive = endDate?.Date.AddDays(1);

            command.CommandText = $@"
                {StockTransactionRepository.TransactionJoinSelectSql}
                WHERE (@StartDateTime IS NULL OR st.TransactionDate >= @StartDateTime)
                  AND (@EndDateExclusive IS NULL OR st.TransactionDate < @EndDateExclusive)
                  AND (@TransactionType IS NULL OR st.TransactionType = @TransactionType)
                  AND (@Search IS NULL OR p.Name LIKE @Search OR p.SKU LIKE @Search OR st.Notes LIKE @Search OR u.FullName LIKE @Search)
                ORDER BY st.TransactionDate DESC, st.Id DESC;";

            command.Parameters.AddWithValue("@StartDateTime", (object?)startDateTime ?? DBNull.Value);
            command.Parameters.AddWithValue("@EndDateExclusive", (object?)endDateExclusive ?? DBNull.Value);
            command.Parameters.AddWithValue("@TransactionType", (object?)normalizedType ?? DBNull.Value);
            command.Parameters.AddWithValue("@Search", (object?)pattern ?? DBNull.Value);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                results.Add(StockTransactionRepository.MapTransaction(reader));
            }
            return results;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, "Stok hareket geçmişi yüklenirken veritabanı hatası oluştu.");
        }
    }

    #endregion
}
