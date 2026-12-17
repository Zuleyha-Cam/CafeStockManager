using System.Text.Json;
using MySqlConnector;

namespace CafeStockManager.Utils;

/// <summary>
/// Central MySQL connection configuration for CafeStockManager.
/// Defaults to local MySQL (localhost:3306, database: cafestock_db, user: root, empty password)
/// and supports optional overrides via mysql.config.json or environment variables.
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

    public static string Server => _server;
    public static uint Port => _port;
    public static string DatabaseName => _database;
    public static string UserId => _userId;
    public static string Password => _password;

    /// <summary>
    /// Gets a short human-readable database identifier for UI status bars.
    /// </summary>
    public static string DisplayTarget => $"{_database} ({_server}:{_port})";

    /// <summary>
    /// Gets the MySQL connection string targeting the server without selecting a database
    /// (used on startup to create the schema if it does not yet exist).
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
    /// Gets the MySQL connection string targeting the configured CafeStockManager database.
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

    /// <summary>
    /// Programmatically updates connection settings at runtime if needed.
    /// </summary>
    public static void Configure(
        string server,
        uint port,
        string database,
        string userId,
        string password = "")
    {
        _customConnectionString = null;
        _server = string.IsNullOrWhiteSpace(server) ? "localhost" : server.Trim();
        _port = port == 0 ? 3306 : port;
        _database = string.IsNullOrWhiteSpace(database) ? "cafestock_db" : database.Trim();
        _userId = string.IsNullOrWhiteSpace(userId) ? "root" : userId.Trim();
        _password = password ?? string.Empty;
    }

    private static MySqlConnectionStringBuilder CreateBaseBuilder()
    {
        if (!string.IsNullOrWhiteSpace(_customConnectionString))
        {
            var customBuilder = new MySqlConnectionStringBuilder(_customConnectionString);
            if (!string.IsNullOrWhiteSpace(customBuilder.Database))
            {
                _database = customBuilder.Database;
            }
            if (!string.IsNullOrWhiteSpace(customBuilder.Server))
            {
                _server = customBuilder.Server;
            }
            if (customBuilder.Port > 0)
            {
                _port = customBuilder.Port;
            }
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

    private static void LoadConfiguration()
    {
        string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigFileName);
        if (File.Exists(configPath))
        {
            try
            {
                string json = File.ReadAllText(configPath);
                var settings = JsonSerializer.Deserialize<MySqlJsonSettings>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (settings is not null)
                {
                    if (!string.IsNullOrWhiteSpace(settings.ConnectionString))
                    {
                        _customConnectionString = settings.ConnectionString.Trim();
                        var parsed = new MySqlConnectionStringBuilder(_customConnectionString);
                        if (!string.IsNullOrWhiteSpace(parsed.Server)) _server = parsed.Server;
                        if (parsed.Port > 0) _port = parsed.Port;
                        if (!string.IsNullOrWhiteSpace(parsed.Database)) _database = parsed.Database;
                        if (!string.IsNullOrWhiteSpace(parsed.UserID)) _userId = parsed.UserID;
                        _password = parsed.Password ?? string.Empty;
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(settings.Server)) _server = settings.Server.Trim();
                        if (settings.Port is > 0) _port = settings.Port.Value;
                        if (!string.IsNullOrWhiteSpace(settings.Database)) _database = settings.Database.Trim();
                        if (!string.IsNullOrWhiteSpace(settings.UserId)) _userId = settings.UserId.Trim();
                        if (settings.Password is not null) _password = settings.Password;
                    }
                }
            }
            catch
            {
                // Keep safe defaults if an optional external config file is malformed.
            }
        }

        string? envConn = Environment.GetEnvironmentVariable("CAFESTOCK_MYSQL_CONNECTION_STRING");
        if (!string.IsNullOrWhiteSpace(envConn))
        {
            _customConnectionString = envConn.Trim();
            var parsed = new MySqlConnectionStringBuilder(_customConnectionString);
            if (!string.IsNullOrWhiteSpace(parsed.Server)) _server = parsed.Server;
            if (parsed.Port > 0) _port = parsed.Port;
            if (!string.IsNullOrWhiteSpace(parsed.Database)) _database = parsed.Database;
            if (!string.IsNullOrWhiteSpace(parsed.UserID)) _userId = parsed.UserID;
            _password = parsed.Password ?? string.Empty;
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
