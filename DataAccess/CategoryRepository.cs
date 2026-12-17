using System.Globalization;
using CafeStockManager.Models;
using CafeStockManager.Utils;
using MySqlConnector;

namespace CafeStockManager.DataAccess;

/// <summary>
/// Repository for CRUD operations on <see cref="Category"/> records.
/// </summary>
public class CategoryRepository : IRepository<Category>
{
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
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, "Kategoriler listelenirken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Kategoriler veritabanından alınırken hata oluştu.", ex);
        }
    }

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
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, $"Kategori (Id: {id}) alınırken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Kategori (Id: {id}) alınırken hata oluştu.", ex);
        }
    }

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
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, $"'{entity.Name}' kategorisi eklenirken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"'{entity.Name}' kategorisi eklenirken hata oluştu.", ex);
        }
    }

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
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, $"Kategori (Id: {entity.Id}) güncellenirken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Kategori (Id: {entity.Id}) güncellenirken hata oluştu.", ex);
        }
    }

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
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, $"Kategori (Id: {id}) silinirken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Kategori (Id: {id}) silinirken hata oluştu.", ex);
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
