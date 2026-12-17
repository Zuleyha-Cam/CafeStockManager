using System.Text.Json;
using MySqlConnector;

namespace CafeStockManager.Utils;

/// <summary>
/// CafeStockManager için merkezi MySQL bağlantı yapılandırmasını yönetir.
/// Varsayılan yerel ayarları kullanır; isteğe bağlı olarak mysql.config.json veya ortam değişkenleriyle ezilebilir.
/// </summary>
public static class MySqlConfig
{
    private const string ConfigFileName = "mysql.config.json";

    private static string _server = "localhost";
    private static uint _port = 3306;
    private static string _database = "cafestock_db";
    private static string _userId = "root";
    private static string _password = string.Empty;
    private static string? _customConnectionString;

    static MySqlConfig()
    {
        LoadConfiguration();
    }

    #region Bağlantı Özellikleri

    public static string Server => _server;
    public static uint Port => _port;
    public static string DatabaseName => _database;

    /// <summary>
    /// Veritabanı adı belirtmeden yalnızca MySQL sunucusuna bağlanan bağlantı dizesini üretir.
    /// İlk kurulumda veritabanı şeması henüz mevcut değilken oluşturma işlemi için kullanılır.
    /// </summary>
    public static string ServerConnectionString
    {
        get
        {
            var builder = CreateBaseBuilder();
            builder.Database = string.Empty;
            return builder.ConnectionString;
        }
    }

    /// <summary>
    /// Yapılandırılmış CafeStockManager veritabanını hedefleyen MySQL bağlantı dizesini döndürür.
    /// </summary>
    public static string ConnectionString
    {
        get
        {
            var builder = CreateBaseBuilder();
            builder.Database = _database;
            return builder.ConnectionString;
        }
    }

    #endregion

    #region Yapılandırma Yükleme

    // Özel bağlantı dizesi tanımlıysa onu kullanır; yoksa temel alanlardan ConnectionStringBuilder oluşturur.
    private static MySqlConnectionStringBuilder CreateBaseBuilder()
    {
        if (!string.IsNullOrWhiteSpace(_customConnectionString))
        {
            var customBuilder = new MySqlConnectionStringBuilder(_customConnectionString);
            SyncFieldsFromBuilder(customBuilder);
            return customBuilder;
        }

        return new MySqlConnectionStringBuilder
        {
            Server = _server,
            Port = _port,
            UserID = _userId,
            Password = _password,
            SslMode = MySqlSslMode.Preferred,
            AllowUserVariables = true,
            ConnectionTimeout = 10,
            DefaultCommandTimeout = 30
        };
    }

    // Başlangıçta yapılandırma öncelik sırasını uygular: Varsayılan değerler -> mysql.config.json -> Ortam değişkenleri.
    private static void LoadConfiguration()
    {
        LoadFromJsonFile();
        LoadFromEnvironmentVariables();
    }

    private static void LoadFromJsonFile()
    {
        string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigFileName);
        if (!File.Exists(configPath))
        {
            return;
        }

        try
        {
            string json = File.ReadAllText(configPath);
            var settings = JsonSerializer.Deserialize<MySqlJsonSettings>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (settings is null)
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                ApplyCustomConnectionString(settings.ConnectionString);
                return;
            }

            if (!string.IsNullOrWhiteSpace(settings.Server)) _server = settings.Server.Trim();
            if (settings.Port is > 0) _port = settings.Port.Value;
            if (!string.IsNullOrWhiteSpace(settings.Database)) _database = settings.Database.Trim();
            if (!string.IsNullOrWhiteSpace(settings.UserId)) _userId = settings.UserId.Trim();
            if (settings.Password is not null) _password = settings.Password;
        }
        catch
        {
            // İsteğe bağlı harici JSON dosyası bozuksa uygulamanın çökmemesi için varsayılan ayarlar korunur.
        }
    }

    private static void LoadFromEnvironmentVariables()
    {
        string? envConn = Environment.GetEnvironmentVariable("CAFESTOCK_MYSQL_CONNECTION_STRING");
        if (!string.IsNullOrWhiteSpace(envConn))
        {
            ApplyCustomConnectionString(envConn);
            return;
        }

        string? envServer = Environment.GetEnvironmentVariable("CAFESTOCK_MYSQL_SERVER");
        if (!string.IsNullOrWhiteSpace(envServer)) _server = envServer.Trim();

        string? envPort = Environment.GetEnvironmentVariable("CAFESTOCK_MYSQL_PORT");
        if (uint.TryParse(envPort, out uint parsedPort) && parsedPort > 0) _port = parsedPort;

        string? envDb = Environment.GetEnvironmentVariable("CAFESTOCK_MYSQL_DATABASE");
        if (!string.IsNullOrWhiteSpace(envDb)) _database = envDb.Trim();

        string? envUser = Environment.GetEnvironmentVariable("CAFESTOCK_MYSQL_USER");
        if (!string.IsNullOrWhiteSpace(envUser)) _userId = envUser.Trim();

        string? envPass = Environment.GetEnvironmentVariable("CAFESTOCK_MYSQL_PASSWORD");
        if (envPass is not null) _password = envPass;
    }

    private static void ApplyCustomConnectionString(string connectionString)
    {
        _customConnectionString = connectionString.Trim();
        var parsed = new MySqlConnectionStringBuilder(_customConnectionString);
        SyncFieldsFromBuilder(parsed);
        if (!string.IsNullOrWhiteSpace(parsed.UserID)) _userId = parsed.UserID;
        _password = parsed.Password ?? string.Empty;
    }

    private static void SyncFieldsFromBuilder(MySqlConnectionStringBuilder builder)
    {
        if (!string.IsNullOrWhiteSpace(builder.Server)) _server = builder.Server;
        if (builder.Port > 0) _port = builder.Port;
        if (!string.IsNullOrWhiteSpace(builder.Database)) _database = builder.Database;
    }

    #endregion

    private sealed class MySqlJsonSettings
    {
        public string? ConnectionString { get; set; }
        public string? Server { get; set; }
        public uint? Port { get; set; }
        public string? Database { get; set; }
        public string? UserId { get; set; }
        public string? Password { get; set; }
    }
}
