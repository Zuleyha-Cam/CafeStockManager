using System.Globalization;
using CafeStockManager.Models;
using MySqlConnector;

namespace CafeStockManager.DataAccess;

/// <summary>
/// <see cref="Product"/> kayıtları için CRUD ve ilişkisel JOIN sorgularını yürüten repository sınıfıdır.
/// </summary>
public class ProductRepository : IRepository<Product>
{
    // Ürünleri kategori ve tedarikçi adlarıyla birlikte tek sorguda çekmek için ortak INNER JOIN şablonu kullanılır.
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

    #region Okuma ve Arama Sorguları

    /// <summary>
    /// Tüm ürünleri kategori ve tedarikçi adlarıyla birleştirerek alfabetik sırada getirir.
    /// </summary>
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
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, "Ürünler listelenirken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Belirtilen Id'ye sahip ürünü ilişkisel kategori ve tedarikçi bilgileriyle birlikte getirir.
    /// </summary>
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
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"Ürün (Id: {id}) alınırken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Mevcut stok miktarı minimum stok seviyesine eşit veya altında olan kritik ürünleri sıralı döndürür.
    /// </summary>
    public List<Product> GetLowStockProducts()
    {
        var products = new List<Product>();
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $@"
                {ProductJoinSelectSql}
                WHERE p.CurrentStock <= p.MinStockLevel
                ORDER BY (p.CurrentStock - p.MinStockLevel) ASC, p.Name ASC;";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                products.Add(MapProduct(reader));
            }
            return products;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, "Kritik stok ürünleri alınırken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Ürün adı/SKU ve isteğe bağlı kategori filtresine göre parametreli LIKE araması yapar.
    /// </summary>
    public List<Product> Search(string keyword, int? categoryId = null)
    {
        var products = new List<Product>();
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();

            string searchPattern = $"%{keyword.Trim()}%";
            command.CommandText = $@"
                {ProductJoinSelectSql}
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
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, "Ürün araması sırasında veritabanı hatası oluştu.");
        }
    }

    #endregion

    #region Ekleme, Güncelleme ve Silme İşlemleri

    /// <summary>
    /// Yeni ürünü parametreli INSERT sorgusuyla ekler ve oluşan birincil anahtarı döndürür.
    /// </summary>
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
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"'{entity.Name}' ürünü eklenirken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Mevcut ürünün ad, SKU, kategori, tedarikçi, fiyat ve stok bilgilerini günceller.
    /// </summary>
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
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"Ürün (Id: {entity.Id}) güncellenirken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Ürüne ait stok hareketi yoksa kaydı siler; hareket varsa yabancı anahtar kısıtlaması silmeyi engeller.
    /// </summary>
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
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"Ürün (Id: {id}) silinirken veritabanı hatası oluştu.");
        }
    }

    #endregion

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
