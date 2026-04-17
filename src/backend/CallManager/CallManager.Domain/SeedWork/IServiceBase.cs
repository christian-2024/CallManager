namespace CallManager.Domain.SeedWork
{
    public interface IServiceBase<TEntity> where TEntity : class
    {
        Task<TEntity> CreateAsync(TEntity entity);

        Task<TEntity> UpdateAsync(TEntity entity);

        Task<bool> DeleteAsync(long id);

        Task<TEntity> GetByIdAsync(long id);

        Task<IEnumerable<TEntity>> GetAllActiveAsync();

        Task<bool> ValidateAsync(TEntity entity);
    }
}