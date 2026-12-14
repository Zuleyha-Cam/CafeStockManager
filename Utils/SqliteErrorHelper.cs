using Microsoft.Data.Sqlite;

namespace CafeStockManager.Utils;

/// <summary>
/// Translates SQLite constraint exceptions (foreign key restrictions, unique duplicates)
/// into clear Turkish user-facing error messages.
/// </summary>
public static class SqliteErrorHelper
{
    public static SqliteException? ExtractSqliteException(Exception ex)
    {
        Exception? current = ex;
        while (current is not null)
        {
            if (current is SqliteException sqliteEx)
            {
                return sqliteEx;
            }
            current = current.InnerException;
        }
        return null;
    }

    public static bool IsForeignKeyViolation(Exception ex)
    {
        SqliteException? sqlEx = ExtractSqliteException(ex);
        if (sqlEx is null)
        {
            return false;
        }

        return sqlEx.SqliteErrorCode == 19 &&
               (sqlEx.SqliteExtendedErrorCode == 787 ||
                sqlEx.Message.Contains("FOREIGN KEY", StringComparison.OrdinalIgnoreCase));
    }

    public static bool IsUniqueViolation(Exception ex)
    {
        SqliteException? sqlEx = ExtractSqliteException(ex);
        if (sqlEx is null)
        {
            return false;
        }

        return sqlEx.SqliteErrorCode == 19 &&
               (sqlEx.SqliteExtendedErrorCode == 2067 ||
                sqlEx.Message.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase));
    }
}
