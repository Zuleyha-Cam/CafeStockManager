namespace CafeStockManager.Models;

/// <summary>
/// Kafe ürünlerini gruplayan kategori varlığını temsil eder (<see cref="BaseEntity"/> sınıfından türer).
/// </summary>
public class Category : BaseEntity
{
    private string _name = string.Empty;
    private string _description = string.Empty;

    // Kategori adı ve açıklama değerleri atanırken baştaki/sondaki boşluklar temizlenir.
    public string Name
    {
        get => _name;
        set => _name = value?.Trim() ?? string.Empty;
    }

    public string Description
    {
        get => _description;
        set => _description = value?.Trim() ?? string.Empty;
    }

    public Category() : base()
    {
    }

    public Category(string name, string description = "") : base()
    {
        Name = name;
        Description = description;
    }

    public Category(int id, string name, string description, DateTime createdAt)
        : base(id, createdAt)
    {
        Name = name;
        Description = description;
    }

    // ComboBox ve liste kontrollerinde kategorinin doğrudan adıyla görüntülenmesini sağlar.
    public override string ToString() => Name;
}
