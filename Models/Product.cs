namespace CafeStockManager.Models;

/// <summary>
/// Represents an inventory product tracked in the cafe stock system.
/// </summary>
public class Product : BaseEntity
{
    private string _name = string.Empty;
    private string _sku = string.Empty;
    private int _categoryId;
    private string _categoryName = string.Empty;
    private int _supplierId;
    private string _supplierName = string.Empty;
    private string _unit = "adet";
    private decimal _unitPrice;
    private decimal _currentStock;
    private decimal _minStockLevel;

    private static readonly string[] AllowedUnits = { "kg", "litre", "adet", "paket" };

    public string Name
    {
        get => _name;
        set => _name = value?.Trim() ?? string.Empty;
    }

    public string SKU
    {
        get => _sku;
        set => _sku = value?.Trim().ToUpperInvariant() ?? string.Empty;
    }

    public int CategoryId
    {
        get => _categoryId;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(CategoryId), "CategoryId cannot be negative.");
            }
            _categoryId = value;
        }
    }

    /// <summary>
    /// Display-only category name populated via SQL JOIN queries.
    /// </summary>
    public string CategoryName
    {
        get => _categoryName;
        set => _categoryName = value?.Trim() ?? string.Empty;
    }

    public int SupplierId
    {
        get => _supplierId;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(SupplierId), "SupplierId cannot be negative.");
            }
            _supplierId = value;
        }
    }

    /// <summary>
    /// Display-only supplier company name populated via SQL JOIN queries.
    /// </summary>
    public string SupplierName
    {
        get => _supplierName;
        set => _supplierName = value?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// Measurement unit: "kg", "litre", "adet", or "paket".
    /// </summary>
    public string Unit
    {
        get => _unit;
        set
        {
            var normalized = value?.Trim().ToLowerInvariant() ?? string.Empty;
            if (!AllowedUnits.Contains(normalized))
            {
                throw new ArgumentException("Unit must be one of: kg, litre, adet, paket.", nameof(Unit));
            }
            _unit = normalized;
        }
    }

    public decimal UnitPrice
    {
        get => _unitPrice;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(UnitPrice), "UnitPrice cannot be negative.");
            }
            _unitPrice = value;
        }
    }

    public decimal CurrentStock
    {
        get => _currentStock;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(CurrentStock), "CurrentStock cannot be negative.");
            }
            _currentStock = value;
        }
    }

    public decimal MinStockLevel
    {
        get => _minStockLevel;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(MinStockLevel), "MinStockLevel cannot be negative.");
            }
            _minStockLevel = value;
        }
    }

    /// <summary>
    /// Computed read-only indicator that returns true when current stock is at or below the minimum threshold.
    /// </summary>
    public bool IsLowStock => CurrentStock <= MinStockLevel;

    public Product() : base()
    {
    }

    public Product(
        string name,
        string sku,
        int categoryId,
        int supplierId,
        string unit,
        decimal unitPrice,
        decimal currentStock,
        decimal minStockLevel) : base()
    {
        Name = name;
        SKU = sku;
        CategoryId = categoryId;
        SupplierId = supplierId;
        Unit = unit;
        UnitPrice = unitPrice;
        CurrentStock = currentStock;
        MinStockLevel = minStockLevel;
    }

    public Product(
        int id,
        string name,
        string sku,
        int categoryId,
        string categoryName,
        int supplierId,
        string supplierName,
        string unit,
        decimal unitPrice,
        decimal currentStock,
        decimal minStockLevel,
        DateTime createdAt) : base(id, createdAt)
    {
        Name = name;
        SKU = sku;
        CategoryId = categoryId;
        CategoryName = categoryName;
        SupplierId = supplierId;
        SupplierName = supplierName;
        Unit = unit;
        UnitPrice = unitPrice;
        CurrentStock = currentStock;
        MinStockLevel = minStockLevel;
    }

    public override string ToString() => $"{Name} ({SKU}) - {CurrentStock} {Unit}";
}
