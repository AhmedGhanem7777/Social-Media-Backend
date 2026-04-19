using SocialMediaApp.Core.Contracts.GenericRepository;
using SocialMediaApp.Core.Contracts.UnitOfWork;
using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Infrastructure.Persistence._Data;
using SocialMediaApp.Infrastructure.Persistence.GenericRepository;
using System.Collections.Concurrent;

namespace SocialMediaApp.Infrastructure.Persistence.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SocialMediaDbContext _dbContext;
        private readonly ConcurrentDictionary<string, object> _repositories;

        public UnitOfWork(SocialMediaDbContext dbContext)
        {
            _dbContext = dbContext;
            _repositories = new ConcurrentDictionary<string, object>();
        }

        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>()
            where TEntity : class, IBaseEntity<TKey>
            where TKey : IEquatable<TKey>
            => (IGenericRepository<TEntity, TKey>)_repositories.GetOrAdd(typeof(TEntity).Name,_ => new GenericRepository<TEntity, TKey>(_dbContext));

        public async Task<int> CompleteAsync(CancellationToken cancellationToken = default)
            => await _dbContext.SaveChangesAsync(cancellationToken);

        public async ValueTask DisposeAsync()
            => await _dbContext.DisposeAsync();
    }
}
