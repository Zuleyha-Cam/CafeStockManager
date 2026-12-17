using System.Globalization;
using CafeStockManager.Models;
using MySqlConnector;

namespace CafeStockManager.DataAccess;

/// <summary>
/// <see cref="StockTransaction"/> kayıtları için CRUD ve ilişkisel JOIN sorgularını yöneten repository sınıfıdır.
/// </summary>
public class StockTransactionRepository : IRepository<StockTransaction>
{
    // Stok hareketlerini ürün adı ve işlemi yapan personel bilgisiyle birlikte getiren ortak JOIN sorgusu.
    internal const string TransactionJoinSelectSql = @"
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
        INNER JOIN Users u ON st.UserId = u.Id";

    /// <summary>
    /// Tüm stok hareketlerini en yeniden en eskiye sıralı şekilde getirir.
    /// </summary>
    public List<StockTransaction> GetAll()
    {
        var transactions = new List<StockTransaction>();
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $"{TransactionJoinSelectSql} ORDER BY st.TransactionDate DESC, st.Id DESC;";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                transactions.Add(MapTransaction(reader));
            }
            return transactions;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, "Stok hareketleri listelenirken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Belirtilen kimlik numarasına sahip stok hareketini getirir.
    /// </summary>
    public StockTransaction? GetById(int id)
    {
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $"{TransactionJoinSelectSql} WHERE st.Id = @Id;";
            command.Parameters.AddWithValue("@Id", id);

            using var reader = command.ExecuteReader();
            return reader.Read() ? MapTransaction(reader) : null;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"Stok hareketi (Id: {id}) alınırken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Stok hareketini kaydeder ve hedef ürünün CurrentStock değerini atomik bir MySQL Transaction içinde günceller.
    /// </summary>
    public int Add(StockTransaction entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            // Stok kontrolü, stok güncelleme ve hareket kaydı adımlarının bölünmez bütünlüğü için transaction başlatılır.
            using var dbTransaction = connection.BeginTransaction();
            try
            {
                decimal stockDelta = entity.TransactionType == "IN"
                    ? entity.Quantity
                    : -entity.Quantity;

                // Eşzamanlı işlemlerde tutarsızlığı önlemek için ürün satırı FOR UPDATE ile kilitlenip mevcut stok kontrol edilir.
                using (var stockCheckCmd = connection.CreateCommand())
                {
                    stockCheckCmd.Transaction = dbTransaction;
                    stockCheckCmd.CommandText = "SELECT CurrentStock FROM Products WHERE Id = @ProductId FOR UPDATE;";
                    stockCheckCmd.Parameters.AddWithValue("@ProductId", entity.ProductId);

                    object? result = stockCheckCmd.ExecuteScalar();
                    if (result is null || result == DBNull.Value)
                    {
                        throw new InvalidOperationException($"Id değeri {entity.ProductId} olan ürün veritabanında bulunamadı.");
                    }

                    decimal currentStock = Convert.ToDecimal(result, CultureInfo.InvariantCulture);
                    if (currentStock + stockDelta < 0)
                    {
                        throw new InvalidOperationException("Çıkış veya fire işlemi için mevcut stok yetersiz.");
                    }
                }

                // Önce ürünün güncel stok miktarı güncellenir, ardından hareket kaydı eklenir.
                using (var updateStockCmd = connection.CreateCommand())
                {
                    updateStockCmd.Transaction = dbTransaction;
                    updateStockCmd.CommandText = @"
                        UPDATE Products
                        SET CurrentStock = CurrentStock + @StockDelta
                        WHERE Id = @ProductId;";
                    updateStockCmd.Parameters.AddWithValue("@StockDelta", stockDelta);
                    updateStockCmd.Parameters.AddWithValue("@ProductId", entity.ProductId);
                    updateStockCmd.ExecuteNonQuery();
                }

                int newId;
                using (var insertCmd = connection.CreateCommand())
                {
                    insertCmd.Transaction = dbTransaction;
                    insertCmd.CommandText = @"
                        INSERT INTO StockTransactions (ProductId, UserId, TransactionType, Quantity, UnitPrice, TransactionDate, Notes, CreatedAt)
                        VALUES (@ProductId, @UserId, @TransactionType, @Quantity, @UnitPrice, @TransactionDate, @Notes, @CreatedAt);
                        SELECT LAST_INSERT_ID();";

                    insertCmd.Parameters.AddWithValue("@ProductId", entity.ProductId);
                    insertCmd.Parameters.AddWithValue("@UserId", entity.UserId);
                    insertCmd.Parameters.AddWithValue("@TransactionType", entity.TransactionType);
                    insertCmd.Parameters.AddWithValue("@Quantity", entity.Quantity);
                    insertCmd.Parameters.AddWithValue("@UnitPrice", entity.UnitPrice);
                    insertCmd.Parameters.AddWithValue("@TransactionDate", entity.TransactionDate);
                    insertCmd.Parameters.AddWithValue("@Notes", entity.Notes);
                    insertCmd.Parameters.AddWithValue("@CreatedAt", entity.CreatedAt);

                    newId = Convert.ToInt32(insertCmd.ExecuteScalar(), CultureInfo.InvariantCulture);
                }

                // Tüm adımlar hatasız tamamlandığında değişiklikler veritabanına kalıcı olarak işlenir.
                dbTransaction.Commit();
                entity.Id = newId;
                return newId;
            }
            catch
            {
                // Herhangi bir hata veya yetersiz stok durumunda tüm işlemler geri alınır (Rollback).
                dbTransaction.Rollback();
                throw;
            }
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, "Stok hareketi eklenirken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Mevcut stok hareketi kaydının detay alanlarını günceller.
    /// </summary>
    public bool Update(StockTransaction entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE StockTransactions
                SET ProductId = @ProductId,
                    UserId = @UserId,
                    TransactionType = @TransactionType,
                    Quantity = @Quantity,
                    UnitPrice = @UnitPrice,
                    TransactionDate = @TransactionDate,
                    Notes = @Notes
                WHERE Id = @Id;";

            command.Parameters.AddWithValue("@Id", entity.Id);
            command.Parameters.AddWithValue("@ProductId", entity.ProductId);
            command.Parameters.AddWithValue("@UserId", entity.UserId);
            command.Parameters.AddWithValue("@TransactionType", entity.TransactionType);
            command.Parameters.AddWithValue("@Quantity", entity.Quantity);
            command.Parameters.AddWithValue("@UnitPrice", entity.UnitPrice);
            command.Parameters.AddWithValue("@TransactionDate", entity.TransactionDate);
            command.Parameters.AddWithValue("@Notes", entity.Notes);

            return command.ExecuteNonQuery() > 0;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"Stok hareketi (Id: {entity.Id}) güncellenirken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Belirtilen Id'ye sahip stok hareketini siler.
    /// </summary>
    public bool Delete(int id)
    {
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM StockTransactions WHERE Id = @Id;";
            command.Parameters.AddWithValue("@Id", id);

            return command.ExecuteNonQuery() > 0;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"Stok hareketi (Id: {id}) silinirken veritabanı hatası oluştu.");
        }
    }

    internal static StockTransaction MapTransaction(MySqlDataReader reader)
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
            transactionDate: reader.GetDateTime(8),
            notes: reader.GetString(9),
            createdAt: reader.GetDateTime(10)
        );
    }
}
