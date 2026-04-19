using SocialMediaApp.Core.Contracts.GenericRepository;
using SocialMediaApp.Core.Entities._Common;

namespace SocialMediaApp.Core.Contracts.UnitOfWork
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>()
            where TEntity : class, IBaseEntity<TKey>
            where TKey : IEquatable<TKey>;

        Task<int> CompleteAsync(CancellationToken cancellationToken = default);
    }
}
