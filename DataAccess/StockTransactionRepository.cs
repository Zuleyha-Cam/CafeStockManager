using System.Globalization;
using CafeStockManager.Models;
using CafeStockManager.Utils;
using MySqlConnector;

namespace CafeStockManager.DataAccess;

/// <summary>
/// Repository for CRUD and relational JOIN queries on <see cref="StockTransaction"/> records.
/// </summary>
public class StockTransactionRepository : IRepository<StockTransaction>
{
    private const string TransactionJoinSelectSql = @"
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
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, "Stok hareketleri listelenirken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Stok hareketleri veritabanından alınırken hata oluştu.", ex);
        }
    }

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
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, $"Stok hareketi (Id: {id}) alınırken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Stok hareketi (Id: {id}) alınırken hata oluştu.", ex);
        }
    }

    public List<StockTransaction> GetByProductId(int productId)
    {
        var transactions = new List<StockTransaction>();
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                " + TransactionJoinSelectSql + @"
                WHERE st.ProductId = @ProductId
                ORDER BY st.TransactionDate DESC, st.Id DESC;";
            command.Parameters.AddWithValue("@ProductId", productId);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                transactions.Add(MapTransaction(reader));
            }
            return transactions;
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, $"Ürün (Id: {productId}) stok hareketleri alınırken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Ürün (Id: {productId}) stok hareketleri alınırken hata oluştu.", ex);
        }
    }

    /// <summary>
    /// Inserts a stock transaction and atomically adjusts the target product's CurrentStock.
    /// </summary>
    public int Add(StockTransaction entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var dbTransaction = connection.BeginTransaction();
            try
            {
                decimal stockDelta = entity.TransactionType == "IN"
                    ? entity.Quantity
                    : -entity.Quantity;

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

                dbTransaction.Commit();
                entity.Id = newId;
                return newId;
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
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, "Stok hareketi eklenirken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Stok hareketi eklenirken hata oluştu.", ex);
        }
    }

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
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, $"Stok hareketi (Id: {entity.Id}) güncellenirken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Stok hareketi (Id: {entity.Id}) güncellenirken hata oluştu.", ex);
        }
    }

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
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, $"Stok hareketi (Id: {id}) silinirken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Stok hareketi (Id: {id}) silinirken hata oluştu.", ex);
        }
    }

    private static StockTransaction MapTransaction(MySqlDataReader reader)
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
