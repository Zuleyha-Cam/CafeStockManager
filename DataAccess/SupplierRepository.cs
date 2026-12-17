using System.Globalization;
using CafeStockManager.Models;
using MySqlConnector;

namespace CafeStockManager.DataAccess;

/// <summary>
/// <see cref="Supplier"/> varlıkları için parametreli MySQL sorgularıyla CRUD işlemlerini gerçekleştiren repository sınıfıdır.
/// </summary>
public class SupplierRepository : IRepository<Supplier>
{
    /// <summary>
    /// Tüm tedarikçi firmaları firma adına göre sıralı olarak listeler.
    /// </summary>
    public List<Supplier> GetAll()
    {
        var suppliers = new List<Supplier>();
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, CompanyName, ContactPerson, Phone, Email, CreatedAt
                FROM Suppliers
                ORDER BY CompanyName ASC;";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                suppliers.Add(MapSupplier(reader));
            }
            return suppliers;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, "Tedarikçiler listelenirken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Belirtilen kimliğe sahip tedarikçiyi veritabanından getirir.
    /// </summary>
    public Supplier? GetById(int id)
    {
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, CompanyName, ContactPerson, Phone, Email, CreatedAt
                FROM Suppliers
                WHERE Id = @Id;";
            command.Parameters.AddWithValue("@Id", id);

            using var reader = command.ExecuteReader();
            return reader.Read() ? MapSupplier(reader) : null;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"Tedarikçi (Id: {id}) alınırken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Yeni tedarikçi kaydını ekler ve oluşturulan birincil anahtar değerini varlığa atar.
    /// </summary>
    public int Add(Supplier entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Suppliers (CompanyName, ContactPerson, Phone, Email, CreatedAt)
                VALUES (@CompanyName, @ContactPerson, @Phone, @Email, @CreatedAt);
                SELECT LAST_INSERT_ID();";

            command.Parameters.AddWithValue("@CompanyName", entity.CompanyName);
            command.Parameters.AddWithValue("@ContactPerson", entity.ContactPerson);
            command.Parameters.AddWithValue("@Phone", entity.Phone);
            command.Parameters.AddWithValue("@Email", entity.Email);
            command.Parameters.AddWithValue("@CreatedAt", entity.CreatedAt);

            int newId = Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
            entity.Id = newId;
            return newId;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"'{entity.CompanyName}' tedarikçisi eklenirken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Mevcut tedarikçinin iletişim ve firma bilgilerini günceller.
    /// </summary>
    public bool Update(Supplier entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Suppliers
                SET CompanyName = @CompanyName,
                    ContactPerson = @ContactPerson,
                    Phone = @Phone,
                    Email = @Email
                WHERE Id = @Id;";

            command.Parameters.AddWithValue("@Id", entity.Id);
            command.Parameters.AddWithValue("@CompanyName", entity.CompanyName);
            command.Parameters.AddWithValue("@ContactPerson", entity.ContactPerson);
            command.Parameters.AddWithValue("@Phone", entity.Phone);
            command.Parameters.AddWithValue("@Email", entity.Email);

            return command.ExecuteNonQuery() > 0;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"Tedarikçi (Id: {entity.Id}) güncellenirken veritabanı hatası oluştu.");
        }
    }

    /// <summary>
    /// Bağlı ürünü olmayan tedarikçi kaydını siler; ilişkili ürün varsa MySQL RESTRICT kısıtlaması devreye girer.
    /// </summary>
    public bool Delete(int id)
    {
        try
        {
            using var connection = DatabaseHelper.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Suppliers WHERE Id = @Id;";
            command.Parameters.AddWithValue("@Id", id);

            return command.ExecuteNonQuery() > 0;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw DatabaseHelper.WrapException(ex, $"Tedarikçi (Id: {id}) silinirken veritabanı hatası oluştu.");
        }
    }

    private static Supplier MapSupplier(MySqlDataReader reader)
    {
        return new Supplier(
            id: reader.GetInt32(0),
            companyName: reader.GetString(1),
            contactPerson: reader.GetString(2),
            phone: reader.GetString(3),
            email: reader.GetString(4),
            createdAt: reader.GetDateTime(5)
        );
    }
}
