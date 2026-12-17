using CafeStockManager.Models;

namespace CafeStockManager.Services;

/// <summary>
/// Uygulama boyunca oturum açmış aktif kullanıcı durumunu ve rol tabanlı yetki bayraklarını tutan statik oturum sınıfıdır.
/// </summary>
public static class CurrentSession
{
    private static User? _currentUser;

    /// <summary>
    /// Oturumu açık olan mevcut kullanıcı nesnesini döndürür; oturum yoksa null döner.
    /// </summary>
    public static User? CurrentUser => _currentUser;

    /// <summary>
    /// Geçerli bir kullanıcı oturumunun aktif olup olmadığını belirtir.
    /// </summary>
    public static bool IsAuthenticated => _currentUser is not null;

    /// <summary>
    /// Aktif kullanıcının tam yetkili Admin (Yönetici) rolünde olup olmadığını döndürür.
    /// </summary>
    public static bool IsAdmin =>
        _currentUser is not null &&
        string.Equals(_currentUser.Role, "Admin", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Aktif kullanıcının sınırlı operasyonel yetkiye sahip Staff (Personel) rolünde olup olmadığını döndürür.
    /// </summary>
    public static bool IsStaff =>
        _currentUser is not null &&
        string.Equals(_currentUser.Role, "Staff", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Arayüzde gösterilecek kullanıcı adını veya oturum yoksa varsayılan etiketi döndürür.
    /// </summary>
    public static string DisplayName => _currentUser?.FullName ?? "Misafir";

    /// <summary>
    /// Aktif kullanıcının Türkçe rol etiketini döndürür.
    /// </summary>
    public static string RoleDisplayName =>
        IsAdmin ? "Admin (Yönetici)" :
        IsStaff ? "Staff (Personel)" :
        "Oturum Yok";

    /// <summary>
    /// Kimliği doğrulanan kullanıcı için genel uygulama oturumunu başlatır.
    /// </summary>
    public static void StartSession(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        _currentUser = user;
    }

    /// <summary>
    /// Çıkış yapıldığında aktif kullanıcı oturumunu temizler.
    /// </summary>
    public static void EndSession()
    {
        _currentUser = null;
    }
}
