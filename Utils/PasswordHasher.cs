using System.Security.Cryptography;
using System.Text;

namespace CafeStockManager.Utils;

/// <summary>
/// Kullanıcı parolalarının güvenli saklanması ve doğrulanması için SHA-256 tabanlı kriptografik yardımcı sınıftır.
/// </summary>
public static class PasswordHasher
{
    /// <summary>
    /// Düz metin parolanın küçük harfli onaltılık (hex) SHA-256 özetini hesaplar.
    /// </summary>
    public static string HashPassword(string plainTextPassword)
    {
        if (string.IsNullOrWhiteSpace(plainTextPassword))
        {
            throw new ArgumentException("Password cannot be null or whitespace.", nameof(plainTextPassword));
        }

        byte[] inputBytes = Encoding.UTF8.GetBytes(plainTextPassword);
        byte[] hashBytes = SHA256.HashData(inputBytes);
        return Convert.ToHexString(hashBytes).ToLowerInvariant();
    }

    /// <summary>
    /// Girilen düz metin parolayı saklanan SHA-256 özetle sabit zamanlı (timing attack'a dayanıklı) karşılaştırmayla doğrular.
    /// </summary>
    public static bool VerifyPassword(string plainTextPassword, string storedHash)
    {
        if (string.IsNullOrWhiteSpace(plainTextPassword) || string.IsNullOrWhiteSpace(storedHash))
        {
            return false;
        }

        string computedHash = HashPassword(plainTextPassword);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(computedHash),
            Encoding.UTF8.GetBytes(storedHash.Trim().ToLowerInvariant()));
    }
}
