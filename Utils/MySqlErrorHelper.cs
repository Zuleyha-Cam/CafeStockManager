using System.Net.Sockets;
using MySqlConnector;

namespace CafeStockManager.Utils;

/// <summary>
/// MySQL istisnalarını (yabancı anahtar kısıtlamaları, benzersiz alan çakışmaları, bağlantı hataları)
/// son kullanıcıya anlaşılır Türkçe hata mesajlarına dönüştüren yardımcı sınıftır.
/// </summary>
public static class MySqlErrorHelper
{
    /// <summary>
    /// İç içe sarmalanmış (InnerException) hata zincirini tarayarak asıl MySqlException nesnesini çıkarır.
    /// </summary>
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

    /// <summary>
    /// Hatanın yabancı anahtar (Foreign Key - 1451, 1452, 1216, 1217) kısıtlamasından kaynaklanıp kaynaklanmadığını belirler.
    /// </summary>
    public static bool IsForeignKeyViolation(Exception ex)
    {
        MySqlException? sqlEx = ExtractMySqlException(ex);
        return sqlEx is not null &&
               (sqlEx.Number is 1451 or 1452 or 1216 or 1217 ||
                sqlEx.ErrorCode is MySqlErrorCode.RowIsReferenced2 or MySqlErrorCode.NoReferencedRow2);
    }

    /// <summary>
    /// Hatanın benzersiz indeks / tekrar eden kayıt (Unique Key - 1062, 1022) ihlali olup olmadığını kontrol eder.
    /// </summary>
    public static bool IsUniqueViolation(Exception ex)
    {
        MySqlException? sqlEx = ExtractMySqlException(ex);
        return sqlEx is not null &&
               (sqlEx.Number is 1062 or 1022 ||
                sqlEx.ErrorCode is MySqlErrorCode.DuplicateKeyEntry or MySqlErrorCode.DuplicateKey);
    }

    /// <summary>
    /// MySQL sunucu erişim, ağ soketi veya zaman aşımı kaynaklı bağlantı hatalarını tespit eder.
    /// </summary>
    public static bool IsConnectionError(Exception ex)
    {
        MySqlException? sqlEx = ExtractMySqlException(ex);
        if (sqlEx is not null)
        {
            if (sqlEx.Number is 0 or 1042 or 1043 or 1044 or 1045 or 1049 or 2002 or 2003 or 2005 or 2006 or 2013 ||
                sqlEx.ErrorCode is MySqlErrorCode.UnableToConnectToHost or MySqlErrorCode.AccessDenied or MySqlErrorCode.UnknownDatabase)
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

    /// <summary>
    /// Teknik veritabanı istisna kodlarını analiz ederek kullanıcı dostu, açıklayıcı bir Türkçe mesaj üretir.
    /// </summary>
    public static string GetFriendlyErrorMessage(Exception ex, string defaultMessage)
    {
        MySqlException? sqlEx = ExtractMySqlException(ex);
        if (sqlEx is not null && (sqlEx.Number is 1044 or 1045 || sqlEx.ErrorCode == MySqlErrorCode.AccessDenied))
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

        return sqlEx is not null
            ? $"{defaultMessage}\nMySQL Hatası ({sqlEx.Number}): {sqlEx.Message}"
            : $"{defaultMessage}\n{ex.Message}";
    }
}
