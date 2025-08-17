using System.Linq.Expressions;

namespace TestAPiJWT.Repository
{
    public interface IRepository<T> where T : class
    {
        // READ operations
        Task<T?> GetByIdAsync(Guid id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

        // CREATE operations
        Task AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);

        // DELETE operations
        void Remove(T entity);
        void RemoveRange(IEnumerable<T> entities);

        // UPDATE operation
        void Update(T entity);

    }
}
