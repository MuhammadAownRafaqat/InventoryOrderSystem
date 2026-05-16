using System.Collections.Generic;
using System.Threading.Tasks;
namespace InventoryOrderSystem.Core.Repositories;
public interface IRepository<T> where T : class {
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task SaveChangesAsync();
}
