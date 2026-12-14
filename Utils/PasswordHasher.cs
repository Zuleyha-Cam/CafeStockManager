using System.Security.Cryptography;
using System.Text;

namespace CafeStockManager.Utils;

/// <summary>
/// Provides cryptographic password hashing and verification utilities using SHA-256.
/// </summary>
public static class PasswordHasher
{
    /// <summary>
    /// Computes the lowercase hexadecimal SHA-256 hash for a plain-text password.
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
    /// Verifies a plain-text password against a stored SHA-256 hash using fixed-time comparison.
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
