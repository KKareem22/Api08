using E_Commerce_Talabat.Domain.Common;
using E_Commerce_Talabat.Domain.Contracts;
using E_Commerce_Talabat.Infrastructure.Data;

namespace E_Commerce_Talabat.Infrastructure.Repositories
{
    internal class UnitOfWork(StoreDbContext dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> repos = [];
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var typeName = typeof(TEntity).Name;
            if (repos.TryGetValue(typeName, out object? value))
                return (IGenericRepository<TEntity, TKey>)value;
            var Repo = new GenericRepository<TEntity, TKey>(dbContext);
            repos[typeName] = Repo;
            return Repo;
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await dbContext.SaveChangesAsync(ct);
    }
}
