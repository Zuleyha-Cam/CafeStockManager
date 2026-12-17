using CafeStockManager.DataAccess;
using CafeStockManager.Models;
using CafeStockManager.Utils;
using MySqlConnector;

namespace CafeStockManager.Services;

/// <summary>
/// Represents the outcome of an authentication attempt.
/// </summary>
public sealed class AuthResult
{
    public bool Success { get; }
    public User? User { get; }
    public string ErrorMessage { get; }

    private AuthResult(bool success, User? user, string errorMessage)
    {
        Success = success;
        User = user;
        ErrorMessage = errorMessage;
    }

    public static AuthResult Succeeded(User user) => new(true, user, string.Empty);
    public static AuthResult Failed(string message) => new(false, null, message);
}

/// <summary>
/// Service responsible for validating user credentials, checking account status,
/// and managing the active <see cref="CurrentSession"/>.
/// </summary>
public sealed class AuthService
{
    private readonly UserRepository _userRepository;

    public AuthService() : this(new UserRepository())
    {
    }

    public AuthService(UserRepository userRepository)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
    }

    /// <summary>
    /// Attempts to authenticate a user against MySQL and start a session if valid and active.
    /// </summary>
    public AuthResult Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return AuthResult.Failed("Lütfen kullanıcı adınızı giriniz.");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            return AuthResult.Failed("Lütfen şifrenizi giriniz.");
        }

        try
        {
            User? user = _userRepository.GetByUsername(username.Trim());
            if (user is null)
            {
                return AuthResult.Failed("Kullanıcı adı veya şifre hatalı.");
            }

            if (!user.IsActive)
            {
                return AuthResult.Failed("Bu kullanıcı hesabı pasif durumdadır. Yönetici ile iletişime geçin.");
            }

            if (!VerifyStoredPassword(password, user.PasswordHash))
            {
                return AuthResult.Failed("Kullanıcı adı veya şifre hatalı.");
            }

            CurrentSession.StartSession(user);
            return AuthResult.Succeeded(user);
        }
        catch (MySqlException ex)
        {
            return AuthResult.Failed(MySqlErrorHelper.GetFriendlyErrorMessage(ex, "Giriş sırasında veritabanı hatası oluştu."));
        }
        catch (Exception ex)
        {
            return AuthResult.Failed($"Giriş sırasında veritabanı hatası oluştu: {ex.Message}");
        }
    }

    /// <summary>
    /// Ends the active user session.
    /// </summary>
    public void Logout()
    {
        CurrentSession.EndSession();
    }

    /// <summary>
    /// Verifies passwords against SHA-256 hashes, with safe fallback for non-hashed legacy rows.
    /// </summary>
    private static bool VerifyStoredPassword(string plainPassword, string storedPasswordValue)
    {
        if (string.IsNullOrWhiteSpace(storedPasswordValue))
        {
            return false;
        }

        if (PasswordHasher.VerifyPassword(plainPassword, storedPasswordValue))
        {
            return true;
        }

        // Fallback only if a database record was manually seeded with plain text instead of a 64-char SHA-256 hex digest.
        bool looksLikeSha256Hex = storedPasswordValue.Length == 64 &&
                                  storedPasswordValue.All(Uri.IsHexDigit);

        return !looksLikeSha256Hex && string.Equals(plainPassword, storedPasswordValue, StringComparison.Ordinal);
    }
}
