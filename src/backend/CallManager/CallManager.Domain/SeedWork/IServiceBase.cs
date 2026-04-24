using System.Linq.Expressions;

namespace CallManager.Domain.SeedWork
{
    public interface IServiceBase<TEntity> where TEntity : class
    {
        Task<TEntity> CreateAsync(TEntity entity);

        Task<TEntity> UpdateAsync(TEntity entity);

        Task<bool> DeleteAsync(long id);

        Task<TEntity> GetByIdAsync(long id);

        Task<IEnumerable<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>> predicate);

        Task<TEntity> GetAsync(Expression<Func<TEntity, bool>> predicate);
    }
}