using E_Commerce_Talabat.Domain.Common;

namespace E_Commerce_Talabat.Domain.Contracts
{
    public interface IUnitOfWork 
    {
        IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>()
            where TEntity : BaseEntity<TKey>;
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
