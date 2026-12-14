using CafeStockManager.Models;

namespace CafeStockManager.DataAccess;

/// <summary>
/// Defines a standard CRUD contract for entity repositories.
/// </summary>
/// <typeparam name="T">Entity type derived from <see cref="BaseEntity"/>.</typeparam>
public interface IRepository<T> where T : BaseEntity
{
    List<T> GetAll();
    T? GetById(int id);
    int Add(T entity);
    bool Update(T entity);
    bool Delete(int id);
}
