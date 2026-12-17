namespace CafeStockManager.Models;

/// <summary>
/// Sisteme giriş yapabilen ve stok hareketi kaydedebilen kullanıcı hesabını temsil eder (<see cref="BaseEntity"/> sınıfından türer).
/// </summary>
public class User : BaseEntity
{
    private string _username = string.Empty;
    private string _passwordHash = string.Empty;
    private string _fullName = string.Empty;
    private string _role = "Staff";
    private bool _isActive = true;

    public string Username
    {
        get => _username;
        set => _username = value?.Trim() ?? string.Empty;
    }

    public string PasswordHash
    {
        get => _passwordHash;
        set => _passwordHash = value ?? string.Empty;
    }

    public string FullName
    {
        get => _fullName;
        set => _fullName = value?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// Rol bazlı yetkilendirme seviyesi: yalnızca "Admin" (Yönetici) veya "Staff" (Personel) değerlerini kabul eder.
    /// </summary>
    public string Role
    {
        get => _role;
        set
        {
            if (value != "Admin" && value != "Staff")
            {
                throw new ArgumentException("Role must be either 'Admin' or 'Staff'.", nameof(Role));
            }
            _role = value;
        }
    }

    public bool IsActive
    {
        get => _isActive;
        set => _isActive = value;
    }

    public User() : base()
    {
    }

    public User(
        string username,
        string passwordHash,
        string fullName,
        string role = "Staff",
        bool isActive = true) : base()
    {
        Username = username;
        PasswordHash = passwordHash;
        FullName = fullName;
        Role = role;
        IsActive = isActive;
    }

    public User(
        int id,
        string username,
        string passwordHash,
        string fullName,
        string role,
        bool isActive,
        DateTime createdAt) : base(id, createdAt)
    {
        Username = username;
        PasswordHash = passwordHash;
        FullName = fullName;
        Role = role;
        IsActive = isActive;
    }

    public override string ToString() => $"{FullName} ({Username}) - {Role}";
}
