using System.Globalization;
using CafeStockManager.Models;
using Microsoft.Data.Sqlite;

namespace CafeStockManager.DataAccess;

/// <summary>
/// Repository for CRUD operations on <see cref="Supplier"/> records.
/// </summary>
public class SupplierRepository : IRepository<Supplier>
{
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
        catch (Exception ex)
        {
            throw new InvalidOperationException("Error retrieving suppliers from database.", ex);
        }
    }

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
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error retrieving supplier with Id {id}.", ex);
        }
    }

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
                SELECT last_insert_rowid();";

            command.Parameters.AddWithValue("@CompanyName", entity.CompanyName);
            command.Parameters.AddWithValue("@ContactPerson", entity.ContactPerson);
            command.Parameters.AddWithValue("@Phone", entity.Phone);
            command.Parameters.AddWithValue("@Email", entity.Email);
            command.Parameters.AddWithValue("@CreatedAt", entity.CreatedAt.ToString("O", CultureInfo.InvariantCulture));

            int newId = Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
            entity.Id = newId;
            return newId;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error adding supplier '{entity.CompanyName}'.", ex);
        }
    }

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
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error updating supplier with Id {entity.Id}.", ex);
        }
    }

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
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error deleting supplier with Id {id}.", ex);
        }
    }

    private static Supplier MapSupplier(SqliteDataReader reader)
    {
        return new Supplier(
            id: reader.GetInt32(0),
            companyName: reader.GetString(1),
            contactPerson: reader.GetString(2),
            phone: reader.GetString(3),
            email: reader.GetString(4),
            createdAt: DateTime.Parse(reader.GetString(5), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
        );
    }
}
