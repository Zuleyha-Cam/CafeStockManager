namespace CafeStockManager.Models;

/// <summary>
/// Kafeye ürün veya hammadde sağlayan tedarikçi firma varlığını temsil eder (<see cref="BaseEntity"/> sınıfından türer).
/// </summary>
public class Supplier : BaseEntity
{
    private string _companyName = string.Empty;
    private string _contactPerson = string.Empty;
    private string _phone = string.Empty;
    private string _email = string.Empty;

    public string CompanyName
    {
        get => _companyName;
        set => _companyName = value?.Trim() ?? string.Empty;
    }

    public string ContactPerson
    {
        get => _contactPerson;
        set => _contactPerson = value?.Trim() ?? string.Empty;
    }

    public string Phone
    {
        get => _phone;
        set => _phone = value?.Trim() ?? string.Empty;
    }

    public string Email
    {
        get => _email;
        set => _email = value?.Trim() ?? string.Empty;
    }

    public Supplier() : base()
    {
    }

    public Supplier(string companyName, string contactPerson, string phone, string email)
        : base()
    {
        CompanyName = companyName;
        ContactPerson = contactPerson;
        Phone = phone;
        Email = email;
    }

    public Supplier(
        int id,
        string companyName,
        string contactPerson,
        string phone,
        string email,
        DateTime createdAt) : base(id, createdAt)
    {
        CompanyName = companyName;
        ContactPerson = contactPerson;
        Phone = phone;
        Email = email;
    }

    // Arayüz seçim listelerinde tedarikçinin firma adıyla görünmesini sağlar.
    public override string ToString() => CompanyName;
}
