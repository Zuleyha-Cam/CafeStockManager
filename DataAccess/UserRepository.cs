using System.Globalization;
using CafeStockManager.Models;
using MySqlConnector;

namespace CafeStockManager.DataAccess;

/// <summary>
/// <see cref="User"/> kayıtlarının kalıcılığını ve kimlik doğrulama sorgularını yöneten repository sınıfıdır.
/// </summary>
public class UserRepository : IRepository<User>
{
    /// <summary>
    /// Tüm kullanıcı hesaplarını ad-soyad sırasıyla getirir.
    /// </summary>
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
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, "Kullanıcılar listelenirken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Kimlik numarasına göre tek bir kullanıcı kaydını getirir.
    /// </summary>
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
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"Kullanıcı (Id: {id}) alınırken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Kullanıcı adına göre kullanıcı kaydını parametreli sorguyla getirir (giriş doğrulaması için kullanılır).
    /// </summary>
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
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"Kullanıcı '{username}' sorgulanırken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Yeni kullanıcı hesabını veritabanına ekler ve üretilen kimlik değerini döndürür.
    /// </summary>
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
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"'{entity.Username}' kullanıcısı eklenirken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Mevcut kullanıcı bilgilerini, rolünü ve aktiflik durumunu günceller.
    /// </summary>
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
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"Kullanıcı (Id: {entity.Id}) güncellenirken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Stok hareketi geçmişi bulunmayan kullanıcı kaydını veritabanından siler.
    /// </summary>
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
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"Kullanıcı (Id: {id}) silinirken veritabanı hatası oluştu.");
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
