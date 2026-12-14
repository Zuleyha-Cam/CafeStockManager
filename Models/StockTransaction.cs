namespace CafeStockManager.Models;

/// <summary>
/// Represents an inventory movement (IN, OUT, or WASTE) performed by a user on a product.
/// </summary>
public class StockTransaction : BaseEntity
{
    private int _productId;
    private string _productName = string.Empty;
    private int _userId;
    private string _userFullName = string.Empty;
    private string _transactionType = "IN";
    private decimal _quantity;
    private decimal _unitPrice;
    private DateTime _transactionDate = DateTime.Now;
    private string _notes = string.Empty;

    private static readonly string[] AllowedTypes = { "IN", "OUT", "WASTE" };

    public int ProductId
    {
        get => _productId;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(ProductId), "ProductId cannot be negative.");
            }
            _productId = value;
        }
    }

    /// <summary>
    /// Display-only product name populated via SQL JOIN queries.
    /// </summary>
    public string ProductName
    {
        get => _productName;
        set => _productName = value?.Trim() ?? string.Empty;
    }

    public int UserId
    {
        get => _userId;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(UserId), "UserId cannot be negative.");
            }
            _userId = value;
        }
    }

    /// <summary>
    /// Display-only user full name populated via SQL JOIN queries.
    /// </summary>
    public string UserFullName
    {
        get => _userFullName;
        set => _userFullName = value?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// Movement type: "IN", "OUT", or "WASTE".
    /// </summary>
    public string TransactionType
    {
        get => _transactionType;
        set
        {
            var normalized = value?.Trim().ToUpperInvariant() ?? string.Empty;
            if (!AllowedTypes.Contains(normalized))
            {
                throw new ArgumentException("TransactionType must be 'IN', 'OUT', or 'WASTE'.", nameof(TransactionType));
            }
            _transactionType = normalized;
        }
    }

    public decimal Quantity
    {
        get => _quantity;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Quantity), "Quantity must be greater than zero.");
            }
            _quantity = value;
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

    public DateTime TransactionDate
    {
        get => _transactionDate;
        set => _transactionDate = value;
    }

    public string Notes
    {
        get => _notes;
        set => _notes = value?.Trim() ?? string.Empty;
    }

    public StockTransaction() : base()
    {
    }

    public StockTransaction(
        int productId,
        int userId,
        string transactionType,
        decimal quantity,
        decimal unitPrice,
        DateTime transactionDate,
        string notes = "") : base()
    {
        ProductId = productId;
        UserId = userId;
        TransactionType = transactionType;
        Quantity = quantity;
        UnitPrice = unitPrice;
        TransactionDate = transactionDate;
        Notes = notes;
    }

    public StockTransaction(
        int id,
        int productId,
        string productName,
        int userId,
        string userFullName,
        string transactionType,
        decimal quantity,
        decimal unitPrice,
        DateTime transactionDate,
        string notes,
        DateTime createdAt) : base(id, createdAt)
    {
        ProductId = productId;
        ProductName = productName;
        UserId = userId;
        UserFullName = userFullName;
        TransactionType = transactionType;
        Quantity = quantity;
        UnitPrice = unitPrice;
        TransactionDate = transactionDate;
        Notes = notes;
    }

    public override string ToString() => $"[{TransactionType}] {ProductName}: {Quantity} @ {TransactionDate:yyyy-MM-dd}";
}
