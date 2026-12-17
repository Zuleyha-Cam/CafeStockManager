using CafeStockManager.Models;

namespace CafeStockManager.DataAccess;

/// <summary>
/// Tüm varlık depoları (repository) için standart CRUD (Ekleme, Okuma, Güncelleme, Silme) sözleşmesini tanımlar.
/// </summary>
/// <typeparam name="T"><see cref="BaseEntity"/> sınıfından türetilmiş alan varlığı türü.</typeparam>
public interface IRepository<T> where T : BaseEntity
{
    List<T> GetAll();
    T? GetById(int id);
    int Add(T entity);
    bool Update(T entity);
    bool Delete(int id);
}
