using System.Linq.Expressions;

namespace BasicEcommerce.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAll(string? includeProperties = null);
        Task<T> Get(Expression<Func<T, bool>> filter);
        Task<T> Add(T entity);
        Task Update(T entity);
        Task Remove(T entity);
        void RemoveRange(IEnumerable<T> entities);
        Task<int> Save();
    }
}
