using System.Globalization;
using CafeStockManager.Models;
using CafeStockManager.Utils;
using Microsoft.Data.Sqlite;

namespace CafeStockManager.DataAccess;

/// <summary>
/// Repository for managing <see cref="User"/> persistence and authentication queries.
/// </summary>
public class UserRepository : IRepository<User>
{
    public List<User> GetAll()
    {
        var users = new List<User>();
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, Username, PasswordHash, FullName, Role, IsActive, CreatedAt
                FROM Users
                ORDER BY FullName ASC;";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                users.Add(MapUser(reader));
            }
            return users;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Error retrieving users from database.", ex);
        }
    }

    public User? GetById(int id)
    {
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, Username, PasswordHash, FullName, Role, IsActive, CreatedAt
                FROM Users
                WHERE Id = @Id;";
            command.Parameters.AddWithValue("@Id", id);

            using var reader = command.ExecuteReader();
            return reader.Read() ? MapUser(reader) : null;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error retrieving user with Id {id}.", ex);
        }
    }

    public User? GetByUsername(string username)
    {
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, Username, PasswordHash, FullName, Role, IsActive, CreatedAt
                FROM Users
                WHERE Username = @Username;";
            command.Parameters.AddWithValue("@Username", username.Trim());

            using var reader = command.ExecuteReader();
            return reader.Read() ? MapUser(reader) : null;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error retrieving user '{username}'.", ex);
        }
    }

    /// <summary>
    /// Validates user credentials against stored SHA-256 hashes for active accounts.
    /// </summary>
    public User? Authenticate(string username, string plainPassword)
    {
        try
        {
            var user = GetByUsername(username);
            if (user is null || !user.IsActive)
            {
                return null;
            }

            return PasswordHasher.VerifyPassword(plainPassword, user.PasswordHash) ? user : null;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Error authenticating user.", ex);
        }
    }

    public int Add(User entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Users (Username, PasswordHash, FullName, Role, IsActive, CreatedAt)
                VALUES (@Username, @PasswordHash, @FullName, @Role, @IsActive, @CreatedAt);
                SELECT last_insert_rowid();";

            command.Parameters.AddWithValue("@Username", entity.Username);
            command.Parameters.AddWithValue("@PasswordHash", entity.PasswordHash);
            command.Parameters.AddWithValue("@FullName", entity.FullName);
            command.Parameters.AddWithValue("@Role", entity.Role);
            command.Parameters.AddWithValue("@IsActive", entity.IsActive ? 1 : 0);
            command.Parameters.AddWithValue("@CreatedAt", entity.CreatedAt.ToString("O", CultureInfo.InvariantCulture));

            int newId = Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
            entity.Id = newId;
            return newId;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error adding user '{entity.Username}'.", ex);
        }
    }

    public bool Update(User entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Users
                SET Username = @Username,
                    PasswordHash = @PasswordHash,
                    FullName = @FullName,
                    Role = @Role,
                    IsActive = @IsActive
                WHERE Id = @Id;";

            command.Parameters.AddWithValue("@Id", entity.Id);
            command.Parameters.AddWithValue("@Username", entity.Username);
            command.Parameters.AddWithValue("@PasswordHash", entity.PasswordHash);
            command.Parameters.AddWithValue("@FullName", entity.FullName);
            command.Parameters.AddWithValue("@Role", entity.Role);
            command.Parameters.AddWithValue("@IsActive", entity.IsActive ? 1 : 0);

            return command.ExecuteNonQuery() > 0;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error updating user with Id {entity.Id}.", ex);
        }
    }

    public bool Delete(int id)
    {
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Users WHERE Id = @Id;";
            command.Parameters.AddWithValue("@Id", id);

            return command.ExecuteNonQuery() > 0;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error deleting user with Id {id}.", ex);
        }
    }

    private static User MapUser(SqliteDataReader reader)
    {
        return new User(
            id: reader.GetInt32(0),
            username: reader.GetString(1),
            passwordHash: reader.GetString(2),
            fullName: reader.GetString(3),
            role: reader.GetString(4),
            isActive: reader.GetInt32(5) == 1,
            createdAt: DateTime.Parse(reader.GetString(6), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
        );
    }
}
