using System.Net.Sockets;
using MySqlConnector;

namespace CafeStockManager.Utils;

/// <summary>
/// Translates MySQL exceptions (foreign key restrictions, unique duplicates, connection failures)
/// into clear Turkish user-facing error messages.
/// </summary>
public static class MySqlErrorHelper
{
    public static MySqlException? ExtractMySqlException(Exception ex)
    {
        Exception? current = ex;
        while (current is not null)
        {
            if (current is MySqlException mySqlEx)
            {
                return mySqlEx;
            }
            current = current.InnerException;
        }
        return null;
    }

    public static bool IsForeignKeyViolation(Exception ex)
    {
        MySqlException? sqlEx = ExtractMySqlException(ex);
        if (sqlEx is null)
        {
            return false;
        }

        return sqlEx.Number is 1451 or 1452 or 1216 or 1217 ||
               sqlEx.ErrorCode is MySqlErrorCode.RowIsReferenced2 or MySqlErrorCode.NoReferencedRow2;
    }

    public static bool IsUniqueViolation(Exception ex)
    {
        MySqlException? sqlEx = ExtractMySqlException(ex);
        if (sqlEx is null)
        {
            return false;
        }

        return sqlEx.Number is 1062 or 1022 ||
               sqlEx.ErrorCode is MySqlErrorCode.DuplicateKeyEntry or MySqlErrorCode.DuplicateKey;
    }

    public static bool IsConnectionError(Exception ex)
    {
        MySqlException? sqlEx = ExtractMySqlException(ex);
        if (sqlEx is not null)
        {
            if (sqlEx.Number is 0 or 1042 or 1043 or 1044 or 1045 or 1049 or 2002 or 2003 or 2005 or 2006 or 2013)
            {
                return true;
            }

            if (sqlEx.ErrorCode is MySqlErrorCode.UnableToConnectToHost or
                MySqlErrorCode.AccessDenied or
                MySqlErrorCode.UnknownDatabase)
            {
                return true;
            }
        }

        Exception? current = ex;
        while (current is not null)
        {
            if (current is SocketException or TimeoutException)
            {
                return true;
            }
            current = current.InnerException;
        }

        return false;
    }

    public static string GetFriendlyErrorMessage(Exception ex, string defaultMessage)
    {
        MySqlException? sqlEx = ExtractMySqlException(ex);
        if (sqlEx is not null)
        {
            if (sqlEx.Number is 1044 or 1045 || sqlEx.ErrorCode == MySqlErrorCode.AccessDenied)
            {
                return "MySQL veritabanı kimlik doğrulaması başarısız oldu. Kullanıcı adı veya şifre ayarlarını kontrol ediniz.";
            }

            if (IsConnectionError(ex))
            {
                return $"MySQL sunucusuna ({MySqlConfig.Server}:{MySqlConfig.Port}) bağlanılamadı. Lütfen MySQL servisinin çalıştığından emin olunuz.";
            }

            if (IsForeignKeyViolation(ex))
            {
                return "Bu kayıt başka kayıtlarla ilişkili olduğu için silinemez veya güncellenemez.";
            }

            if (IsUniqueViolation(ex))
            {
                return "Bu kayıt veritabanında zaten mevcut (benzersiz alan çakışması).";
            }

            return $"{defaultMessage}\nMySQL Hatası ({sqlEx.Number}): {sqlEx.Message}";
        }

        if (IsConnectionError(ex))
        {
            return $"MySQL sunucusuna ({MySqlConfig.Server}:{MySqlConfig.Port}) bağlanılamadı. Lütfen MySQL servisinin çalıştığından emin olunuz.";
        }

        return $"{defaultMessage}\n{ex.Message}";
    }
}
