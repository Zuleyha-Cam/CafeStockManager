using System.Globalization;
using CafeStockManager.Models;
using CafeStockManager.Utils;
using MySqlConnector;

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
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, "Kullanıcılar listelenirken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Kullanıcılar veritabanından alınırken hata oluştu.", ex);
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
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, $"Kullanıcı (Id: {id}) alınırken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Kullanıcı (Id: {id}) alınırken hata oluştu.", ex);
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
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, $"Kullanıcı '{username}' sorgulanırken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Kullanıcı '{username}' sorgulanırken hata oluştu.", ex);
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
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Kullanıcı doğrulama sırasında hata oluştu.", ex);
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
                SELECT LAST_INSERT_ID();";

            command.Parameters.AddWithValue("@Username", entity.Username);
            command.Parameters.AddWithValue("@PasswordHash", entity.PasswordHash);
            command.Parameters.AddWithValue("@FullName", entity.FullName);
            command.Parameters.AddWithValue("@Role", entity.Role);
            command.Parameters.AddWithValue("@IsActive", entity.IsActive ? 1 : 0);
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
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, $"'{entity.Username}' kullanıcısı eklenirken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"'{entity.Username}' kullanıcısı eklenirken hata oluştu.", ex);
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
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, $"Kullanıcı (Id: {entity.Id}) güncellenirken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Kullanıcı (Id: {entity.Id}) güncellenirken hata oluştu.", ex);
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
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (MySqlException ex)
        {
            throw new InvalidOperationException(
                MySqlErrorHelper.GetFriendlyErrorMessage(ex, $"Kullanıcı (Id: {id}) silinirken veritabanı hatası oluştu."),
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Kullanıcı (Id: {id}) silinirken hata oluştu.", ex);
        }
    }

    private static User MapUser(MySqlDataReader reader)
    {
        return new User(
            id: reader.GetInt32(0),
            username: reader.GetString(1),
            passwordHash: reader.GetString(2),
            fullName: reader.GetString(3),
            role: reader.GetString(4),
            isActive: reader.GetBoolean(5),
            createdAt: reader.GetDateTime(6)
        );
    }
}
