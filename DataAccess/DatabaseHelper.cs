using System.Globalization;
using CafeStockManager.Utils;
using Microsoft.Data.Sqlite;

namespace CafeStockManager.DataAccess;

/// <summary>
/// Central SQLite database helper responsible for connection management,
/// schema initialization, foreign-key enforcement, and initial cafe seed data.
/// </summary>
public static class DatabaseHelper
{
    private const string DatabaseFileName = "cafestock.db";

    /// <summary>
    /// Gets the full file path to cafestock.db inside the application startup directory.
    /// </summary>
    public static string DatabasePath =>
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DatabaseFileName);

    /// <summary>
    /// Gets the SQLite connection string targeting cafestock.db.
    /// </summary>
    public static string ConnectionString =>
        new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            Mode = SqliteOpenMode.ReadWriteCreate
        }.ToString();

    /// <summary>
    /// Creates, opens, and configures a SQLite connection with foreign key constraints enabled.
    /// </summary>
    public static SqliteConnection CreateOpenConnection()
    {
        var connection = new SqliteConnection(ConnectionString);
        try
        {
            connection.Open();

            // SQLite disables foreign key enforcement per connection unless explicitly enabled.
            using var pragmaCommand = connection.CreateCommand();
            pragmaCommand.CommandText = "PRAGMA foreign_keys = ON;";
            pragmaCommand.ExecuteNonQuery();

            return connection;
        }
        catch (Exception ex)
        {
            connection.Dispose();
            throw new InvalidOperationException("Failed to open SQLite database connection.", ex);
        }
    }

    /// <summary>
    /// Ensures the SQLite database file, relational tables, and initial seed records exist.
    /// Safe to invoke on every application startup.
    /// </summary>
    public static void InitializeDatabase()
    {
        try
        {
            using var connection = CreateOpenConnection();
            CreateTables(connection);
            SeedInitialData(connection);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Database initialization failed.", ex);
        }
    }

    /// <summary>
    /// Creates all 5 relational tables with primary keys, unique constraints, and RESTRICT foreign keys.
    /// </summary>
    private static void CreateTables(SqliteConnection connection)
    {
        const string createTablesSql = @"
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL,
                FullName TEXT NOT NULL,
                Role TEXT NOT NULL CHECK (Role IN ('Admin', 'Staff')),
                IsActive INTEGER NOT NULL DEFAULT 1,
                CreatedAt TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Categories (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL UNIQUE,
                Description TEXT NOT NULL DEFAULT '',
                CreatedAt TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Suppliers (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CompanyName TEXT NOT NULL UNIQUE,
                ContactPerson TEXT NOT NULL,
                Phone TEXT NOT NULL,
                Email TEXT NOT NULL,
                CreatedAt TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Products (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                SKU TEXT NOT NULL UNIQUE,
                CategoryId INTEGER NOT NULL,
                SupplierId INTEGER NOT NULL,
                Unit TEXT NOT NULL CHECK (Unit IN ('kg', 'litre', 'adet', 'paket')),
                UnitPrice REAL NOT NULL CHECK (UnitPrice >= 0),
                CurrentStock REAL NOT NULL CHECK (CurrentStock >= 0),
                MinStockLevel REAL NOT NULL CHECK (MinStockLevel >= 0),
                CreatedAt TEXT NOT NULL,
                FOREIGN KEY (CategoryId) REFERENCES Categories(Id) ON DELETE RESTRICT,
                FOREIGN KEY (SupplierId) REFERENCES Suppliers(Id) ON DELETE RESTRICT
            );

            CREATE TABLE IF NOT EXISTS StockTransactions (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                ProductId INTEGER NOT NULL,
                UserId INTEGER NOT NULL,
                TransactionType TEXT NOT NULL CHECK (TransactionType IN ('IN', 'OUT', 'WASTE')),
                Quantity REAL NOT NULL CHECK (Quantity > 0),
                UnitPrice REAL NOT NULL CHECK (UnitPrice >= 0),
                TransactionDate TEXT NOT NULL,
                Notes TEXT NOT NULL DEFAULT '',
                CreatedAt TEXT NOT NULL,
                FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE RESTRICT,
                FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE RESTRICT
            );";

        try
        {
            using var command = connection.CreateCommand();
            command.CommandText = createTablesSql;
            command.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to create relational database tables.", ex);
        }
    }

    /// <summary>
    /// Seeds realistic initial cafe data on first run if the core tables are empty.
    /// </summary>
    private static void SeedInitialData(SqliteConnection connection)
    {
        try
        {
            if (!IsTableEmpty(connection, "Users") ||
                !IsTableEmpty(connection, "Categories") ||
                !IsTableEmpty(connection, "Suppliers") ||
                !IsTableEmpty(connection, "Products"))
            {
                return;
            }

            using var transaction = connection.BeginTransaction();
            try
            {
                string nowIso = DateTime.Now.ToString("O", CultureInfo.InvariantCulture);

                // 1. Seed 2 users (Admin & Staff)
                int adminId = InsertUser(connection, transaction, "admin", "admin123", "Kafe Müdürü", "Admin", true, nowIso);
                int baristaId = InsertUser(connection, transaction, "barista", "barista123", "Baş Barista", "Staff", true, nowIso);

                // 2. Seed 5 categories
                int catCoffeeId = InsertCategory(connection, transaction, "Kahve Çekirdekleri", "Espresso, filtre ve yöresel kahve çekirdekleri", nowIso);
                int catDairyId = InsertCategory(connection, transaction, "Süt ve Süt Ürünleri", "Günlük sütler ve bitkisel süt alternatifleri", nowIso);
                int catSyrupId = InsertCategory(connection, transaction, "Şuruplar ve Soslar", "Aromalı kahve şurupları ve tatlı sosları", nowIso);
                int catPastryId = InsertCategory(connection, transaction, "Pastane ve Tatlı", "Günlük pasta, cheesecake ve fırın ürünleri", nowIso);
                int catSuppliesId = InsertCategory(connection, transaction, "Sarf Malzeme", "Bardak, kapak, peçete ve paket servis malzemeleri", nowIso);

                // 3. Seed 3 suppliers
                int supRoasterId = InsertSupplier(connection, transaction, "Anadolu Kavurma A.Ş.", "Mehmet Kaya", "+90 212 555 0101", "siparis@anadolukavurma.com", nowIso);
                int supDairyId = InsertSupplier(connection, transaction, "Taze Çiftlik Süt Ürünleri", "Ayşe Demir", "+90 216 555 0202", "satis@tazeciftlik.com", nowIso);
                int supBaristaId = InsertSupplier(connection, transaction, "Gurme Barista Tedarik", "Can Yılmaz", "+90 212 555 0303", "destek@gurmebarista.com", nowIso);

                // 4. Seed 8 realistic cafe products (including 3 low-stock items where CurrentStock <= MinStockLevel)
                int prodEspressoId = InsertProduct(connection, transaction, "Espresso Çekirdek 1kg", "KAH-001", catCoffeeId, supRoasterId, "paket", 650.00m, 18m, 8m, nowIso);
                int prodFilterId = InsertProduct(connection, transaction, "Filtre Kahve Çekirdek 1kg", "KAH-002", catCoffeeId, supRoasterId, "paket", 580.00m, 4m, 5m, nowIso);
                int prodMilkId = InsertProduct(connection, transaction, "Tam Yağlı Süt 1L", "SUT-001", catDairyId, supDairyId, "litre", 42.50m, 36m, 15m, nowIso);
                int prodOatMilkId = InsertProduct(connection, transaction, "Yulaf Sütü 1L", "SUT-002", catDairyId, supDairyId, "litre", 95.00m, 6m, 10m, nowIso);
                int prodCaramelId = InsertProduct(connection, transaction, "Karamel Şurubu 700ml", "SUR-001", catSyrupId, supBaristaId, "adet", 285.00m, 12m, 4m, nowIso);
                InsertProduct(connection, transaction, "Beyaz Çikolata Sosu 1kg", "SUR-002", catSyrupId, supBaristaId, "kg", 340.00m, 5m, 3m, nowIso);
                int prodCheesecakeId = InsertProduct(connection, transaction, "San Sebastian Cheesecake", "PAS-001", catPastryId, supBaristaId, "adet", 120.00m, 4m, 6m, nowIso);
                InsertProduct(connection, transaction, "Karton Bardak 8oz (50'li)", "SRF-001", catSuppliesId, supBaristaId, "paket", 145.00m, 25m, 10m, nowIso);

                // 5. Seed 5 sample stock transactions (IN, OUT, WASTE)
                InsertTransaction(connection, transaction, prodEspressoId, adminId, "IN", 20m, 650.00m, DateTime.Now.AddDays(-5), "Haftalık kavrum sevkiyatı teslim alındı.", nowIso);
                InsertTransaction(connection, transaction, prodEspressoId, baristaId, "OUT", 2m, 650.00m, DateTime.Now.AddDays(-2), "Sabah vardiya espresso barı kullanımı.", nowIso);
                InsertTransaction(connection, transaction, prodMilkId, adminId, "IN", 40m, 42.50m, DateTime.Now.AddDays(-3), "Soğuk zincir süt teslimatı.", nowIso);
                InsertTransaction(connection, transaction, prodOatMilkId, baristaId, "OUT", 4m, 95.00m, DateTime.Now.AddDays(-1), "Günlük yulaf sütlü içecek tüketimi.", nowIso);
                InsertTransaction(connection, transaction, prodCheesecakeId, baristaId, "WASTE", 2m, 120.00m, DateTime.Now.AddHours(-6), "Son kullanma tarihi yaklaşan dilimler zayi edildi.", nowIso);

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to seed initial database records.", ex);
        }
    }

    private static bool IsTableEmpty(SqliteConnection connection, string tableName)
    {
        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT COUNT(1) FROM {tableName};";
        long count = Convert.ToInt64(command.ExecuteScalar(), CultureInfo.InvariantCulture);
        return count == 0;
    }

    private static int InsertUser(
        SqliteConnection connection,
        SqliteTransaction transaction,
        string username,
        string plainPassword,
        string fullName,
        string role,
        bool isActive,
        string createdAt)
    {
        using var cmd = connection.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"
            INSERT INTO Users (Username, PasswordHash, FullName, Role, IsActive, CreatedAt)
            VALUES (@Username, @PasswordHash, @FullName, @Role, @IsActive, @CreatedAt);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("@Username", username);
        cmd.Parameters.AddWithValue("@PasswordHash", PasswordHasher.HashPassword(plainPassword));
        cmd.Parameters.AddWithValue("@FullName", fullName);
        cmd.Parameters.AddWithValue("@Role", role);
        cmd.Parameters.AddWithValue("@IsActive", isActive ? 1 : 0);
        cmd.Parameters.AddWithValue("@CreatedAt", createdAt);
        return Convert.ToInt32(cmd.ExecuteScalar(), CultureInfo.InvariantCulture);
    }

    private static int InsertCategory(
        SqliteConnection connection,
        SqliteTransaction transaction,
        string name,
        string description,
        string createdAt)
    {
        using var cmd = connection.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"
            INSERT INTO Categories (Name, Description, CreatedAt)
            VALUES (@Name, @Description, @CreatedAt);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("@Name", name);
        cmd.Parameters.AddWithValue("@Description", description);
        cmd.Parameters.AddWithValue("@CreatedAt", createdAt);
        return Convert.ToInt32(cmd.ExecuteScalar(), CultureInfo.InvariantCulture);
    }

    private static int InsertSupplier(
        SqliteConnection connection,
        SqliteTransaction transaction,
        string companyName,
        string contactPerson,
        string phone,
        string email,
        string createdAt)
    {
        using var cmd = connection.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"
            INSERT INTO Suppliers (CompanyName, ContactPerson, Phone, Email, CreatedAt)
            VALUES (@CompanyName, @ContactPerson, @Phone, @Email, @CreatedAt);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("@CompanyName", companyName);
        cmd.Parameters.AddWithValue("@ContactPerson", contactPerson);
        cmd.Parameters.AddWithValue("@Phone", phone);
        cmd.Parameters.AddWithValue("@Email", email);
        cmd.Parameters.AddWithValue("@CreatedAt", createdAt);
        return Convert.ToInt32(cmd.ExecuteScalar(), CultureInfo.InvariantCulture);
    }

    private static int InsertProduct(
        SqliteConnection connection,
        SqliteTransaction transaction,
        string name,
        string sku,
        int categoryId,
        int supplierId,
        string unit,
        decimal unitPrice,
        decimal currentStock,
        decimal minStockLevel,
        string createdAt)
    {
        using var cmd = connection.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"
            INSERT INTO Products (Name, SKU, CategoryId, SupplierId, Unit, UnitPrice, CurrentStock, MinStockLevel, CreatedAt)
            VALUES (@Name, @SKU, @CategoryId, @SupplierId, @Unit, @UnitPrice, @CurrentStock, @MinStockLevel, @CreatedAt);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("@Name", name);
        cmd.Parameters.AddWithValue("@SKU", sku);
        cmd.Parameters.AddWithValue("@CategoryId", categoryId);
        cmd.Parameters.AddWithValue("@SupplierId", supplierId);
        cmd.Parameters.AddWithValue("@Unit", unit);
        cmd.Parameters.AddWithValue("@UnitPrice", unitPrice);
        cmd.Parameters.AddWithValue("@CurrentStock", currentStock);
        cmd.Parameters.AddWithValue("@MinStockLevel", minStockLevel);
        cmd.Parameters.AddWithValue("@CreatedAt", createdAt);
        return Convert.ToInt32(cmd.ExecuteScalar(), CultureInfo.InvariantCulture);
    }

    private static void InsertTransaction(
        SqliteConnection connection,
        SqliteTransaction transaction,
        int productId,
        int userId,
        string transactionType,
        decimal quantity,
        decimal unitPrice,
        DateTime transactionDate,
        string notes,
        string createdAt)
    {
        using var cmd = connection.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"
            INSERT INTO StockTransactions (ProductId, UserId, TransactionType, Quantity, UnitPrice, TransactionDate, Notes, CreatedAt)
            VALUES (@ProductId, @UserId, @TransactionType, @Quantity, @UnitPrice, @TransactionDate, @Notes, @CreatedAt);";
        cmd.Parameters.AddWithValue("@ProductId", productId);
        cmd.Parameters.AddWithValue("@UserId", userId);
        cmd.Parameters.AddWithValue("@TransactionType", transactionType);
        cmd.Parameters.AddWithValue("@Quantity", quantity);
        cmd.Parameters.AddWithValue("@UnitPrice", unitPrice);
        cmd.Parameters.AddWithValue("@TransactionDate", transactionDate.ToString("O", CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("@Notes", notes);
        cmd.Parameters.AddWithValue("@CreatedAt", createdAt);
        cmd.ExecuteNonQuery();
    }
}
