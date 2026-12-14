namespace CafeStockManager.Models;

/// <summary>
/// Abstract base class for all persistent domain entities in CafeStockManager.
/// Provides shared identity and audit timestamp properties.
/// </summary>
public abstract class BaseEntity
{
    private int _id;
    private DateTime _createdAt;

    /// <summary>
    /// Gets or sets the unique database primary key identifier.
    /// </summary>
    public int Id
    {
        get => _id;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Id), "Id cannot be negative.");
            }
            _id = value;
        }
    }

    /// <summary>
    /// Gets or sets the UTC/local creation timestamp of the entity.
    /// </summary>
    public DateTime CreatedAt
    {
        get => _createdAt;
        set => _createdAt = value;
    }

    /// <summary>
    /// Initializes a new instance of <see cref="BaseEntity"/> with default creation timestamp.
    /// </summary>
    protected BaseEntity()
    {
        _createdAt = DateTime.Now;
    }

    /// <summary>
    /// Initializes a new instance of <see cref="BaseEntity"/> with a specified identifier and creation timestamp.
    /// </summary>
    protected BaseEntity(int id, DateTime createdAt)
    {
        Id = id;
        CreatedAt = createdAt;
    }
}
