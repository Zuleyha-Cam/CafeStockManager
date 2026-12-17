namespace CafeStockManager.Models;

/// <summary>
/// Kafe envanterinde takip edilen ürün varlığını temsil eder (<see cref="BaseEntity"/> sınıfından türer).
/// Stok, fiyat ve ölçü birimi kurallarını kapsülleme (encapsulation) yoluyla korur.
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
    /// İlişkisel SQL JOIN sorgularıyla doldurulan, yalnızca arayüzde gösterim amaçlı kategori adıdır.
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
    /// İlişkisel SQL JOIN sorgularıyla doldurulan, yalnızca arayüzde gösterim amaçlı tedarikçi firma adıdır.
    /// </summary>
    public string SupplierName
    {
        get => _supplierName;
        set => _supplierName = value?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// Ürünün ölçü birimidir; yalnızca izin verilen "kg", "litre", "adet" veya "paket" değerlerini kabul eder.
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

    // Birim fiyat, mevcut stok ve minimum eşik değerlerinin alan düzeyinde negatif girilmesini engeller.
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
    /// Mevcut stok miktarının minimum eşik değerine eşit veya altında olup olmadığını hesaplayan salt okunur özelliktir.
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

    // Veritabanından okunan satırı Product nesnesine dönüştüren parametreli kurucu metottur.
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
