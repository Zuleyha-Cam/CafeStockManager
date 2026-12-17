using CafeStockManager.DataAccess;
using CafeStockManager.Models;
using CafeStockManager.Utils;
using MySqlConnector;

namespace CafeStockManager.Services;

/// <summary>
/// Kimlik doğrulama girişiminin sonucunu (başarı durumu, kullanıcı nesnesi ve hata mesajı) kapsüller.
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
/// Kullanıcı kimlik bilgilerini doğrulamaktan, hesap aktifliğini denetlemekten
/// ve aktif <see cref="CurrentSession"/> oturumunu yönetmekten sorumlu servis sınıfıdır.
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

    #region Giriş ve Çıkış İşlemleri

    /// <summary>
    /// Kullanıcıyı MySQL veritabanı üzerinden doğrular; geçerli ve aktifse oturumu başlatır.
    /// </summary>
    public AuthResult Login(string username, string password)
    {
        // Veritabanı sorgusu öncesinde boş giriş alanları hızlıca doğrulanır.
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

            // Pasif durumdaki hesapların sisteme erişimi engellenir.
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
    /// Aktif kullanıcı oturumunu sonlandırır.
    /// </summary>
    public void Logout()
    {
        CurrentSession.EndSession();
    }

    #endregion

    #region Parola Doğrulama

    /// <summary>
    /// Parolaları SHA-256 özeti üzerinden doğrular; düz metinle manuel eklenmiş eski kayıtlar için güvenli yedek kontrol sağlar.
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

        // Yalnızca veritabanına 64 karakterlik SHA-256 hex özeti yerine düz metin yazılmış eski kayıtlar için son çare karşılaştırmasıdır.
        bool looksLikeSha256Hex = storedPasswordValue.Length == 64 &&
                                  storedPasswordValue.All(Uri.IsHexDigit);

        return !looksLikeSha256Hex && string.Equals(plainPassword, storedPasswordValue, StringComparison.Ordinal);
    }

    #endregion
}
