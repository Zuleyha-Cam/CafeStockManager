using System.Globalization;
using CafeStockManager.Utils;
using MySqlConnector;

namespace CafeStockManager.DataAccess;

/// <summary>
/// MySQL bağlantı yönetiminden, veritabanı ve InnoDB tablolarının otomatik oluşturulmasından,
/// yabancı anahtar kısıtlamalarından ve başlangıç örnek (seed) verilerinin yüklenmesinden sorumlu merkezi yardımcı sınıftır.
/// </summary>
public static class DatabaseHelper
{
    #region Bağlantı Yönetimi

    /// <summary>
    /// Yapılandırılmış MySQL veritabanı adını döndürür.
    /// </summary>
    public static string DatabaseName => MySqlConfig.DatabaseName;

    /// <summary>
    /// Yapılandırılmış CafeStockManager veritabanına ait bağlantı dizesini döndürür.
    /// </summary>
    public static string ConnectionString => MySqlConfig.ConnectionString;

    /// <summary>
    /// Yapılandırılmış veritabanına yeni bir MySQL bağlantısı oluşturur, açar ve bağlantı hatalarını kullanıcı dostu mesaja çevirir.
    /// </summary>
    public static MySqlConnection CreateOpenConnection()
    {
        var connection = new MySqlConnection(ConnectionString);
        try
        {
            connection.Open();
            return connection;
        }
        catch (Exception ex)
        {
            connection.Dispose();
            throw WrapException(ex, "Veritabanı bağlantısı açılamadı.");
        }
    }

    /// <summary>
    /// Veri erişim ve servis katmanlarındaki istisnaları tek merkezden Türkçe kullanıcı mesajına dönüştürür.
    /// </summary>
    internal static InvalidOperationException WrapException(Exception ex, string defaultMessage)
    {
        return new InvalidOperationException(
            MySqlErrorHelper.GetFriendlyErrorMessage(ex, defaultMessage),
            ex);
    }

    #endregion

    #region Şema ve Tablo Kurulumu

    /// <summary>
    /// MySQL veritabanının, ilişkisel InnoDB tablolarının ve başlangıç verilerinin mevcut olmasını sağlar.
    /// Mevcut verilere zarar vermediği için her uygulama başlangıcında güvenle çağrılabilir.
    /// </summary>
    public static void InitializeDatabase()
    {
        try
        {
            EnsureDatabaseExists();

            using var connection = CreateOpenConnection();
            CreateTables(connection);
            SeedInitialData(connection);
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw WrapException(ex, "Veritabanı başlatma işlemi başarısız oldu.");
        }
    }

    // Veritabanı henüz yoksa utf8mb4 karakter setiyle sunucu düzeyinde otomatik oluşturulur.
    private static void EnsureDatabaseExists()
    {
        using var serverConnection = new MySqlConnection(MySqlConfig.ServerConnectionString);
        try
        {
            serverConnection.Open();

            string safeDbName = MySqlConfig.DatabaseName.Replace("`", "``", StringComparison.Ordinal);
            using var command = serverConnection.CreateCommand();
            command.CommandText = $@"
                CREATE DATABASE IF NOT EXISTS `{safeDbName}`
                CHARACTER SET utf8mb4
                COLLATE utf8mb4_unicode_ci;";
            command.ExecuteNonQuery();
        }
        catch (MySqlException ex)
        {
            throw WrapException(ex, $"'{MySqlConfig.DatabaseName}' veritabanı oluşturulamadı.");
        }
    }

    /// <summary>
    /// 5 ilişkisel InnoDB tablosunu birincil anahtarlar, benzersiz alanlar ve ON DELETE RESTRICT yabancı anahtarlarıyla oluşturur.
    /// </summary>
    private static void CreateTables(MySqlConnection connection)
    {
        string[] createTableStatements =
        [
            @"CREATE TABLE IF NOT EXISTS Users (
                Id INT AUTO_INCREMENT PRIMARY KEY,
                Username VARCHAR(100) NOT NULL UNIQUE,
                PasswordHash VARCHAR(255) NOT NULL,
                FullName VARCHAR(150) NOT NULL,
                Role VARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Staff')),
                IsActive TINYINT(1) NOT NULL DEFAULT 1,
                CreatedAt DATETIME NOT NULL
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;",

            @"CREATE TABLE IF NOT EXISTS Categories (
                Id INT AUTO_INCREMENT PRIMARY KEY,
                Name VARCHAR(150) NOT NULL UNIQUE,
                Description VARCHAR(500) NOT NULL DEFAULT '',
                CreatedAt DATETIME NOT NULL
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;",

            @"CREATE TABLE IF NOT EXISTS Suppliers (
                Id INT AUTO_INCREMENT PRIMARY KEY,
                CompanyName VARCHAR(200) NOT NULL UNIQUE,
                ContactPerson VARCHAR(150) NOT NULL,
                Phone VARCHAR(50) NOT NULL,
                Email VARCHAR(150) NOT NULL,
                CreatedAt DATETIME NOT NULL
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;",

            @"CREATE TABLE IF NOT EXISTS Products (
                Id INT AUTO_INCREMENT PRIMARY KEY,
                Name VARCHAR(200) NOT NULL,
                SKU VARCHAR(50) NOT NULL UNIQUE,
                CategoryId INT NOT NULL,
                SupplierId INT NOT NULL,
                Unit VARCHAR(20) NOT NULL CHECK (Unit IN ('kg', 'litre', 'adet', 'paket')),
                UnitPrice DECIMAL(12,2) NOT NULL CHECK (UnitPrice >= 0),
                CurrentStock DECIMAL(12,2) NOT NULL CHECK (CurrentStock >= 0),
                MinStockLevel DECIMAL(12,2) NOT NULL CHECK (MinStockLevel >= 0),
                CreatedAt DATETIME NOT NULL,
                CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES Categories(Id) ON DELETE RESTRICT,
                CONSTRAINT FK_Products_Suppliers FOREIGN KEY (SupplierId) REFERENCES Suppliers(Id) ON DELETE RESTRICT
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;",

            @"CREATE TABLE IF NOT EXISTS StockTransactions (
                Id INT AUTO_INCREMENT PRIMARY KEY,
                ProductId INT NOT NULL,
                UserId INT NOT NULL,
                TransactionType VARCHAR(20) NOT NULL CHECK (TransactionType IN ('IN', 'OUT', 'WASTE')),
                Quantity DECIMAL(12,2) NOT NULL CHECK (Quantity > 0),
                UnitPrice DECIMAL(12,2) NOT NULL CHECK (UnitPrice >= 0),
                TransactionDate DATETIME NOT NULL,
                Notes VARCHAR(500) NOT NULL DEFAULT '',
                CreatedAt DATETIME NOT NULL,
                CONSTRAINT FK_StockTransactions_Products FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE RESTRICT,
                CONSTRAINT FK_StockTransactions_Users FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE RESTRICT
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;"
        ];

        try
        {
            foreach (string sql in createTableStatements)
            {
                using var command = connection.CreateCommand();
                command.CommandText = sql;
                command.ExecuteNonQuery();
            }
        }
        catch (MySqlException ex)
        {
            throw WrapException(ex, "İlişkisel veritabanı tabloları oluşturulamadı.");
        }
    }

    #endregion

    #region Başlangıç Verisi (Seed)

    /// <summary>
    /// Çekirdek tablolar tamamen boşsa ilk çalıştırmada örnek kafe verilerini tek bir transaction içinde yükler.
    /// </summary>
    private static void SeedInitialData(MySqlConnection connection)
    {
        try
        {
            // Tablolarda zaten veri varsa örnek verilerin tekrar eklenmemesi için işlem atlanır.
            if (!IsTableEmpty(connection, "Users") ||
                !IsTableEmpty(connection, "Categories") ||
                !IsTableEmpty(connection, "Suppliers") ||
                !IsTableEmpty(connection, "Products"))
            {
                return;
            }

            // Tüm başlangıç kayıtlarının bütünlük içinde eklenmesi için MySQL Transaction başlatılır.
            using var transaction = connection.BeginTransaction();
            try
            {
                SeedDemoRecords(connection, transaction, DateTime.Now);
                transaction.Commit();
            }
            catch
            {
                // Başlangıç verisi eklenirken herhangi bir hata oluşursa tüm eklemeler geri alınır.
                transaction.Rollback();
                throw;
            }
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw WrapException(ex, "Başlangıç verileri yüklenemedi.");
        }
    }

    // Örnek kullanıcıları, kategorileri, tedarikçileri, ürünleri ve ilk stok hareketlerini sırasıyla ekler.
    private static void SeedDemoRecords(MySqlConnection connection, MySqlTransaction transaction, DateTime now)
    {
        // 1. Kullanıcılar (Admin ve Staff rolleri)
        int adminId = InsertUser(connection, transaction, "admin", "admin123", "Kafe Müdürü", "Admin", true, now);
        int baristaId = InsertUser(connection, transaction, "barista", "barista123", "Baş Barista", "Staff", true, now);

        // 2. Kafe kategorileri
        int catCoffeeId = InsertCategory(connection, transaction, "Kahve Çekirdekleri", "Espresso, filtre ve yöresel kahve çekirdekleri", now);
        int catDairyId = InsertCategory(connection, transaction, "Süt ve Süt Ürünleri", "Günlük sütler ve bitkisel süt alternatifleri", now);
        int catSyrupId = InsertCategory(connection, transaction, "Şuruplar ve Soslar", "Aromalı kahve şurupları ve tatlı sosları", now);
        int catPastryId = InsertCategory(connection, transaction, "Pastane ve Tatlı", "Günlük pasta, cheesecake ve fırın ürünleri", now);
        int catSuppliesId = InsertCategory(connection, transaction, "Sarf Malzeme", "Bardak, kapak, peçete ve paket servis malzemeleri", now);

        // 3. Tedarikçi firmalar
        int supRoasterId = InsertSupplier(connection, transaction, "Anadolu Kavurma A.Ş.", "Mehmet Kaya", "+90 212 555 0101", "siparis@anadolukavurma.com", now);
        int supDairyId = InsertSupplier(connection, transaction, "Taze Çiftlik Süt Ürünleri", "Ayşe Demir", "+90 216 555 0202", "satis@tazeciftlik.com", now);
        int supBaristaId = InsertSupplier(connection, transaction, "Gurme Barista Tedarik", "Can Yılmaz", "+90 212 555 0303", "destek@gurmebarista.com", now);

        // 4. Başlangıç ürünleri (3 tanesi kritik stok uyarısı örneği için minimum seviyenin altındadır)
        int prodEspressoId = InsertProduct(connection, transaction, "Espresso Çekirdek 1kg", "KAH-001", catCoffeeId, supRoasterId, "paket", 650.00m, 18m, 8m, now);
        InsertProduct(connection, transaction, "Filtre Kahve Çekirdek 1kg", "KAH-002", catCoffeeId, supRoasterId, "paket", 580.00m, 4m, 5m, now);
        int prodMilkId = InsertProduct(connection, transaction, "Tam Yağlı Süt 1L", "SUT-001", catDairyId, supDairyId, "litre", 42.50m, 36m, 15m, now);
        int prodOatMilkId = InsertProduct(connection, transaction, "Yulaf Sütü 1L", "SUT-002", catDairyId, supDairyId, "litre", 95.00m, 6m, 10m, now);
        InsertProduct(connection, transaction, "Karamel Şurubu 700ml", "SUR-001", catSyrupId, supBaristaId, "adet", 285.00m, 12m, 4m, now);
        InsertProduct(connection, transaction, "Beyaz Çikolata Sosu 1kg", "SUR-002", catSyrupId, supBaristaId, "kg", 340.00m, 5m, 3m, now);
        int prodCheesecakeId = InsertProduct(connection, transaction, "San Sebastian Cheesecake", "PAS-001", catPastryId, supBaristaId, "adet", 120.00m, 4m, 6m, now);
        InsertProduct(connection, transaction, "Karton Bardak 8oz (50'li)", "SRF-001", catSuppliesId, supBaristaId, "paket", 145.00m, 25m, 10m, now);

        // 5. Giriş (IN), çıkış (OUT) ve fire (WASTE) örnek stok hareketleri
        InsertTransaction(connection, transaction, prodEspressoId, adminId, "IN", 20m, 650.00m, now.AddDays(-5), "Haftalık kavrum sevkiyatı teslim alındı.", now);
        InsertTransaction(connection, transaction, prodEspressoId, baristaId, "OUT", 2m, 650.00m, now.AddDays(-2), "Sabah vardiya espresso barı kullanımı.", now);
        InsertTransaction(connection, transaction, prodMilkId, adminId, "IN", 40m, 42.50m, now.AddDays(-3), "Soğuk zincir süt teslimatı.", now);
        InsertTransaction(connection, transaction, prodOatMilkId, baristaId, "OUT", 4m, 95.00m, now.AddDays(-1), "Günlük yulaf sütlü içecek tüketimi.", now);
        InsertTransaction(connection, transaction, prodCheesecakeId, baristaId, "WASTE", 2m, 120.00m, now.AddHours(-6), "Son kullanma tarihi yaklaşan dilimler zayi edildi.", now);
    }

    // Belirtilen tabloda hiç kayıt olup olmadığını kontrol eder.
    private static bool IsTableEmpty(MySqlConnection connection, string tableName)
    {
        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT COUNT(1) FROM `{tableName}`;";
        long count = Convert.ToInt64(command.ExecuteScalar(), CultureInfo.InvariantCulture);
        return count == 0;
    }

    // Parametreli INSERT sorgusuyla kullanıcıyı ekler; parolayı SHA-256 ile özetler ve üretilen Id değerini döndürür.
    private static int InsertUser(
        MySqlConnection connection,
        MySqlTransaction transaction,
        string username,
        string plainPassword,
        string fullName,
        string role,
        bool isActive,
        DateTime createdAt)
    {
        using var cmd = connection.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"
            INSERT INTO Users (Username, PasswordHash, FullName, Role, IsActive, CreatedAt)
            VALUES (@Username, @PasswordHash, @FullName, @Role, @IsActive, @CreatedAt);
            SELECT LAST_INSERT_ID();";
        cmd.Parameters.AddWithValue("@Username", username);
        cmd.Parameters.AddWithValue("@PasswordHash", PasswordHasher.HashPassword(plainPassword));
        cmd.Parameters.AddWithValue("@FullName", fullName);
        cmd.Parameters.AddWithValue("@Role", role);
        cmd.Parameters.AddWithValue("@IsActive", isActive ? 1 : 0);
        cmd.Parameters.AddWithValue("@CreatedAt", createdAt);
        return Convert.ToInt32(cmd.ExecuteScalar(), CultureInfo.InvariantCulture);
    }

    // Parametreli INSERT sorgusuyla kategoriyi ekler ve yabancı anahtar eşlemeleri için LAST_INSERT_ID() döndürür.
    private static int InsertCategory(
        MySqlConnection connection,
        MySqlTransaction transaction,
        string name,
        string description,
        DateTime createdAt)
    {
        using var cmd = connection.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"
            INSERT INTO Categories (Name, Description, CreatedAt)
            VALUES (@Name, @Description, @CreatedAt);
            SELECT LAST_INSERT_ID();";
        cmd.Parameters.AddWithValue("@Name", name);
        cmd.Parameters.AddWithValue("@Description", description);
        cmd.Parameters.AddWithValue("@CreatedAt", createdAt);
        return Convert.ToInt32(cmd.ExecuteScalar(), CultureInfo.InvariantCulture);
    }

    // Parametreli INSERT sorgusuyla tedarikçi firmayı ekler ve üretilen Id değerini döndürür.
    private static int InsertSupplier(
        MySqlConnection connection,
        MySqlTransaction transaction,
        string companyName,
        string contactPerson,
        string phone,
        string email,
        DateTime createdAt)
    {
        using var cmd = connection.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"
            INSERT INTO Suppliers (CompanyName, ContactPerson, Phone, Email, CreatedAt)
            VALUES (@CompanyName, @ContactPerson, @Phone, @Email, @CreatedAt);
            SELECT LAST_INSERT_ID();";
        cmd.Parameters.AddWithValue("@CompanyName", companyName);
        cmd.Parameters.AddWithValue("@ContactPerson", contactPerson);
        cmd.Parameters.AddWithValue("@Phone", phone);
        cmd.Parameters.AddWithValue("@Email", email);
        cmd.Parameters.AddWithValue("@CreatedAt", createdAt);
        return Convert.ToInt32(cmd.ExecuteScalar(), CultureInfo.InvariantCulture);
    }

    // Parametreli INSERT sorgusuyla ürünü kategori ve tedarikçi yabancı anahtarlarıyla birlikte ekler.
    private static int InsertProduct(
        MySqlConnection connection,
        MySqlTransaction transaction,
        string name,
        string sku,
        int categoryId,
        int supplierId,
        string unit,
        decimal unitPrice,
        decimal currentStock,
        decimal minStockLevel,
        DateTime createdAt)
    {
        using var cmd = connection.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"
            INSERT INTO Products (Name, SKU, CategoryId, SupplierId, Unit, UnitPrice, CurrentStock, MinStockLevel, CreatedAt)
            VALUES (@Name, @SKU, @CategoryId, @SupplierId, @Unit, @UnitPrice, @CurrentStock, @MinStockLevel, @CreatedAt);
            SELECT LAST_INSERT_ID();";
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

    // İlk stok hareketi geçmişini ürün ve kullanıcı ilişkisiyle birlikte kaydeder.
    private static void InsertTransaction(
        MySqlConnection connection,
        MySqlTransaction transaction,
        int productId,
        int userId,
        string transactionType,
        decimal quantity,
        decimal unitPrice,
        DateTime transactionDate,
        string notes,
        DateTime createdAt)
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
        cmd.Parameters.AddWithValue("@TransactionDate", transactionDate);
        cmd.Parameters.AddWithValue("@Notes", notes);
        cmd.Parameters.AddWithValue("@CreatedAt", createdAt);
        cmd.ExecuteNonQuery();
    }

    #endregion
}
