using Microsoft.EntityFrameworkCore;

namespace Aspenhealth.Core.Repositories;

public interface IEfCoreRepository<TEntity> : IRepository<TEntity>
    where TEntity : class
{
    [Obsolete("Use GetDbContextAsync() method.")]
    DbContext DbContext { get; }

    [Obsolete("Use GetDbSetAsync() method.")]
    DbSet<TEntity> DbSet { get; }

    Task<DbContext> GetDbContextAsync();

    Task<DbSet<TEntity>> GetDbSetAsync();
}

public interface IEfCoreRepository<TEntity, TKey> : IEfCoreRepository<TEntity>, IRepository<TEntity, TKey>
    where TEntity : class
{

}
