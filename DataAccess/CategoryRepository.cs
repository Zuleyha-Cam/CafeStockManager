using System.Globalization;
using CafeStockManager.Models;
using MySqlConnector;

namespace CafeStockManager.DataAccess;

/// <summary>
/// <see cref="Category"/> varlıkları için MySQL veritabanı üzerinde CRUD işlemlerini yürüten repository sınıfıdır.
/// Tüm sorgular SQL enjeksiyonuna karşı parametreli (@param) olarak çalıştırılır.
/// </summary>
public class CategoryRepository : IRepository<Category>
{
    /// <summary>
    /// Tüm kategorileri ada göre alfabetik sırada veritabanından getirir.
    /// </summary>
    public List<Category> GetAll()
    {
        var categories = new List<Category>();
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, Name, Description, CreatedAt
                FROM Categories
                ORDER BY Name ASC;";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                categories.Add(MapCategory(reader));
            }
            return categories;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, "Kategoriler listelenirken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Belirtilen Id değerine sahip kategoriyi parametreli sorgu ile arar.
    /// </summary>
    public Category? GetById(int id)
    {
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, Name, Description, CreatedAt
                FROM Categories
                WHERE Id = @Id;";
            command.Parameters.AddWithValue("@Id", id);

            using var reader = command.ExecuteReader();
            return reader.Read() ? MapCategory(reader) : null;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"Kategori (Id: {id}) alınırken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Yeni kategori kaydını ekler ve MySQL tarafından üretilen otomatik kimliği (LAST_INSERT_ID) döndürür.
    /// </summary>
    public int Add(Category entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Categories (Name, Description, CreatedAt)
                VALUES (@Name, @Description, @CreatedAt);
                SELECT LAST_INSERT_ID();";

            command.Parameters.AddWithValue("@Name", entity.Name);
            command.Parameters.AddWithValue("@Description", entity.Description);
            command.Parameters.AddWithValue("@CreatedAt", entity.CreatedAt);

            int newId = Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
            entity.Id = newId;
            return newId;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"'{entity.Name}' kategorisi eklenirken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Mevcut kategori bilgilerini Id parametresine göre günceller.
    /// </summary>
    public bool Update(Category entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Categories
                SET Name = @Name,
                    Description = @Description
                WHERE Id = @Id;";

            command.Parameters.AddWithValue("@Id", entity.Id);
            command.Parameters.AddWithValue("@Name", entity.Name);
            command.Parameters.AddWithValue("@Description", entity.Description);

            return command.ExecuteNonQuery() > 0;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"Kategori (Id: {entity.Id}) güncellenirken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// İlişkili ürün bulunmadığı sürece kategoriyi veritabanından siler; yabancı anahtar kısıtlaması varsa hata fırlatır.
    /// </summary>
    public bool Delete(int id)
    {
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Categories WHERE Id = @Id;";
            command.Parameters.AddWithValue("@Id", id);

            return command.ExecuteNonQuery() > 0;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"Kategori (Id: {id}) silinirken veritabanı hatası oluştu.");
        }
    }

    private static Category MapCategory(MySqlDataReader reader)
    {
        return new Category(
            id: reader.GetInt32(0),
            name: reader.GetString(1),
            description: reader.GetString(2),
            createdAt: reader.GetDateTime(3)
        );
    }
}
