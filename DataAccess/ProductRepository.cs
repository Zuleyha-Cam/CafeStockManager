using System.Globalization;
using CafeStockManager.Models;
using CafeStockManager.Utils;
using MySqlConnector;

namespace CafeStockManager.DataAccess;

/// <summary>
/// Repository for CRUD and relational JOIN queries on <see cref="Product"/> records.
/// </summary>
public class ProductRepository : IRepository<Product>
{
    private const string ProductJoinSelectSql = @"
        SELECT p.Id,
               p.Name,
               p.SKU,
               p.CategoryId,
               c.Name AS CategoryName,
               p.SupplierId,
               s.CompanyName AS SupplierName,
               p.Unit,
               p.UnitPrice,
               p.CurrentStock,
               p.MinStockLevel,
               p.CreatedAt
        FROM Products p
        INNER JOIN Categories c ON p.CategoryId = c.Id
        INNER JOIN Suppliers s ON p.SupplierId = s.Id";

    public List<Product> GetAll()
    {
        var products = new List<Product>();
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $"{ProductJoinSelectSql} ORDER BY p.Name ASC;";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                products.Add(MapProduct(reader));
            }
            return products;
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, "Ürünler listelenirken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Ürünler veritabanından alınırken hata oluştu.", ex);
        }
    }

    public Product? GetById(int id)
    {
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $"{ProductJoinSelectSql} WHERE p.Id = @Id;";
            command.Parameters.AddWithValue("@Id", id);

            using var reader = command.ExecuteReader();
            return reader.Read() ? MapProduct(reader) : null;
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, $"Ürün (Id: {id}) alınırken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Ürün (Id: {id}) alınırken hata oluştu.", ex);
        }
    }

    /// <summary>
    /// Returns all products whose CurrentStock is less than or equal to MinStockLevel.
    /// </summary>
    public List<Product> GetLowStockProducts()
    {
        var products = new List<Product>();
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                " + ProductJoinSelectSql + @"
                WHERE p.CurrentStock <= p.MinStockLevel
                ORDER BY (p.CurrentStock - p.MinStockLevel) ASC, p.Name ASC;";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                products.Add(MapProduct(reader));
            }
            return products;
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, "Kritik stok ürünleri alınırken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Kritik stok ürünleri alınırken hata oluştu.", ex);
        }
    }

    /// <summary>
    /// Searches products by name/SKU and optional category filter using JOINed relational metadata.
    /// </summary>
    public List<Product> Search(string keyword, int? categoryId = null)
    {
        var products = new List<Product>();
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();

            string searchPattern = $"%{keyword.Trim()}%";
            command.CommandText = @"
                " + ProductJoinSelectSql + @"
                WHERE (p.Name LIKE @Keyword OR p.SKU LIKE @Keyword)
                  AND (@CategoryId IS NULL OR p.CategoryId = @CategoryId)
                ORDER BY p.Name ASC;";

            command.Parameters.AddWithValue("@Keyword", searchPattern);
            command.Parameters.AddWithValue("@CategoryId", categoryId.HasValue ? categoryId.Value : DBNull.Value);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                products.Add(MapProduct(reader));
            }
            return products;
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, "Ürün araması sırasında veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Ürün araması sırasında hata oluştu.", ex);
        }
    }

    public int Add(Product entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Products (Name, SKU, CategoryId, SupplierId, Unit, UnitPrice, CurrentStock, MinStockLevel, CreatedAt)
                VALUES (@Name, @SKU, @CategoryId, @SupplierId, @Unit, @UnitPrice, @CurrentStock, @MinStockLevel, @CreatedAt);
                SELECT LAST_INSERT_ID();";

            command.Parameters.AddWithValue("@Name", entity.Name);
            command.Parameters.AddWithValue("@SKU", entity.SKU);
            command.Parameters.AddWithValue("@CategoryId", entity.CategoryId);
            command.Parameters.AddWithValue("@SupplierId", entity.SupplierId);
            command.Parameters.AddWithValue("@Unit", entity.Unit);
            command.Parameters.AddWithValue("@UnitPrice", entity.UnitPrice);
            command.Parameters.AddWithValue("@CurrentStock", entity.CurrentStock);
            command.Parameters.AddWithValue("@MinStockLevel", entity.MinStockLevel);
            command.Parameters.AddWithValue("@CreatedAt", entity.CreatedAt);

            int newId = Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
            entity.Id = newId;
            return newId;
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, $"'{entity.Name}' ürünü eklenirken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"'{entity.Name}' ürünü eklenirken hata oluştu.", ex);
        }
    }

    public bool Update(Product entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Products
                SET Name = @Name,
                    SKU = @SKU,
                    CategoryId = @CategoryId,
                    SupplierId = @SupplierId,
                    Unit = @Unit,
                    UnitPrice = @UnitPrice,
                    CurrentStock = @CurrentStock,
                    MinStockLevel = @MinStockLevel
                WHERE Id = @Id;";

            command.Parameters.AddWithValue("@Id", entity.Id);
            command.Parameters.AddWithValue("@Name", entity.Name);
            command.Parameters.AddWithValue("@SKU", entity.SKU);
            command.Parameters.AddWithValue("@CategoryId", entity.CategoryId);
            command.Parameters.AddWithValue("@SupplierId", entity.SupplierId);
            command.Parameters.AddWithValue("@Unit", entity.Unit);
            command.Parameters.AddWithValue("@UnitPrice", entity.UnitPrice);
            command.Parameters.AddWithValue("@CurrentStock", entity.CurrentStock);
            command.Parameters.AddWithValue("@MinStockLevel", entity.MinStockLevel);

            return command.ExecuteNonQuery() > 0;
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, $"Ürün (Id: {entity.Id}) güncellenirken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Ürün (Id: {entity.Id}) güncellenirken hata oluştu.", ex);
        }
    }

    public bool Delete(int id)
    {
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Products WHERE Id = @Id;";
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
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, $"Ürün (Id: {id}) silinirken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Ürün (Id: {id}) silinirken hata oluştu.", ex);
        }
    }

    private static Product MapProduct(MySqlDataReader reader)
    {
        return new Product(
            id: reader.GetInt32(0),
            name: reader.GetString(1),
            sku: reader.GetString(2),
            categoryId: reader.GetInt32(3),
            categoryName: reader.GetString(4),
            supplierId: reader.GetInt32(5),
            supplierName: reader.GetString(6),
            unit: reader.GetString(7),
            unitPrice: reader.GetDecimal(8),
            currentStock: reader.GetDecimal(9),
            minStockLevel: reader.GetDecimal(10),
            createdAt: reader.GetDateTime(11)
        );
    }
}
