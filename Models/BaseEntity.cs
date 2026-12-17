namespace CafeStockManager.Models;

/// <summary>
/// Tüm kalıcı alan varlıkları (domain entities) için soyut (abstract) taban sınıftır.
/// Ortak birincil anahtar kimliği (Id) ve oluşturulma zamanı (CreatedAt) özelliklerini kalıtımla sağlar.
/// </summary>
public abstract class BaseEntity
{
    private int _id;
    private DateTime _createdAt;

    /// <summary>
    /// Veritabanındaki benzersiz birincil anahtar (Primary Key) değerini kapsüller.
    /// Negatif değer atanmasını önlemek için alan doğrulaması uygular.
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
    /// Varlığın veritabanına ilk eklendiği tarih ve saat bilgisini tutar.
    /// </summary>
    public DateTime CreatedAt
    {
        get => _createdAt;
        set => _createdAt = value;
    }

    /// <summary>
    /// Yeni oluşturulacak varlıklar için varsayılan oluşturulma zamanını atayan yapıcı metot.
    /// </summary>
    protected BaseEntity()
    {
        _createdAt = DateTime.Now;
    }

    /// <summary>
    /// Veritabanından okunan mevcut kayıtlar için kimlik ve zaman bilgisini yükleyen yapıcı metot.
    /// </summary>
    protected BaseEntity(int id, DateTime createdAt)
    {
        Id = id;
        CreatedAt = createdAt;
    }
}
