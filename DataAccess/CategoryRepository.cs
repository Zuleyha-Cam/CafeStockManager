using System.Globalization;
using CafeStockManager.Models;
using Microsoft.Data.Sqlite;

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
        catch (Exception ex)
        {
            throw new InvalidOperationException("Error retrieving categories from database.", ex);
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
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error retrieving category with Id {id}.", ex);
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
                SELECT last_insert_rowid();";

            command.Parameters.AddWithValue("@Name", entity.Name);
            command.Parameters.AddWithValue("@Description", entity.Description);
            command.Parameters.AddWithValue("@CreatedAt", entity.CreatedAt.ToString("O", CultureInfo.InvariantCulture));

            int newId = Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
            entity.Id = newId;
            return newId;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error adding category '{entity.Name}'.", ex);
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
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error updating category with Id {entity.Id}.", ex);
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
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error deleting category with Id {id}.", ex);
        }
    }

    private static Category MapCategory(SqliteDataReader reader)
    {
        return new Category(
            id: reader.GetInt32(0),
            name: reader.GetString(1),
            description: reader.GetString(2),
            createdAt: DateTime.Parse(reader.GetString(3), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
        );
    }
}
