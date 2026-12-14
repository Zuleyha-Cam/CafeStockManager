namespace CafeStockManager.Models;

/// <summary>
/// Represents a product category (e.g., coffee beans, dairy, syrups, pastries, consumables).
/// </summary>
public class Category : BaseEntity
{
    private string _name = string.Empty;
    private string _description = string.Empty;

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

    public override string ToString() => Name;
}
