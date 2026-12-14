using CafeStockManager.Models;

namespace CafeStockManager.Services;

/// <summary>
/// Holds the active authenticated user session state and role helper flags.
/// </summary>
public static class CurrentSession
{
    private static User? _currentUser;

    /// <summary>
    /// Gets the currently logged-in user, or null if no session is active.
    /// </summary>
    public static User? CurrentUser => _currentUser;

    /// <summary>
    /// Gets whether a user is currently authenticated.
    /// </summary>
    public static bool IsAuthenticated => _currentUser is not null;

    /// <summary>
    /// Gets whether the current user has the Admin role.
    /// </summary>
    public static bool IsAdmin =>
        _currentUser is not null &&
        string.Equals(_currentUser.Role, "Admin", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Gets whether the current user has the Staff role.
    /// </summary>
    public static bool IsStaff =>
        _currentUser is not null &&
        string.Equals(_currentUser.Role, "Staff", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Gets the display name of the active user or a fallback label.
    /// </summary>
    public static string DisplayName => _currentUser?.FullName ?? "Misafir";

    /// <summary>
    /// Gets the role label of the active user.
    /// </summary>
    public static string RoleDisplayName =>
        IsAdmin ? "Admin (Yönetici)" :
        IsStaff ? "Staff (Personel)" :
        "Oturum Yok";

    /// <summary>
    /// Initializes the global session for the authenticated user.
    /// </summary>
    public static void StartSession(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        _currentUser = user;
    }

    /// <summary>
    /// Clears the current user session upon logout.
    /// </summary>
    public static void EndSession()
    {
        _currentUser = null;
    }
}
