using Microsoft.EntityFrameworkCore;
using SocialMediaApp.Core.Contracts.GenericRepository;
using SocialMediaApp.Core.Contracts.SpecificationDP;
using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Infrastructure.Persistence._Data;
using SocialMediaApp.Infrastructure.Persistence.SpecsEvaluator;
using System.Linq.Expressions;

namespace SocialMediaApp.Infrastructure.Persistence.GenericRepository
{
    public class GenericRepository<TEntity, TKey>(SocialMediaDbContext _dbContext) : IGenericRepository<TEntity, TKey>
        where TEntity : class, IBaseEntity<TKey>
        where TKey : IEquatable<TKey>
    {
        public async Task<IReadOnlyList<TEntity>> GetAllAsync(bool withTracking = false, CancellationToken cancellationToken = default)
            => withTracking
                ? await _dbContext.Set<TEntity>().ToListAsync(cancellationToken)
                : await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<TEntity>> GetAllWithSpecAsync(ISpecifications<TEntity, TKey> spec, bool withTracking = false, CancellationToken cancellationToken = default)
            => withTracking 
                ? await ApplySpecifications(spec).ToListAsync(cancellationToken)
                : await ApplySpecifications(spec).AsNoTracking().ToListAsync(cancellationToken);

        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default)
            => await _dbContext.Set<TEntity>().FindAsync(id, cancellationToken);

        public async Task<TEntity?> GetByIdWithSpecAsync(ISpecifications<TEntity, TKey> spec, CancellationToken cancellationToken = default)
            => await ApplySpecifications(spec).FirstOrDefaultAsync(cancellationToken);

        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
            => await _dbContext.Set<TEntity>().FirstOrDefaultAsync(predicate, cancellationToken);

        public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
            => await _dbContext.Set<TEntity>().AddAsync(entity, cancellationToken);

        public async Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
            => await _dbContext.Set<TEntity>().AddRangeAsync(entities, cancellationToken);

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
            => await _dbContext.Set<TEntity>().AnyAsync(predicate, cancellationToken);

        public async Task<int> CountAsync(ISpecifications<TEntity, TKey> spec, CancellationToken cancellationToken = default)
            => await ApplySpecifications(spec).CountAsync(cancellationToken);

        public void Update(TEntity entity)
            => _dbContext.Set<TEntity>().Update(entity);

        public void Delete(TEntity entity)
            => _dbContext.Set<TEntity>().Remove(entity);

        public void DeleteRange(IEnumerable<TEntity> entities)
            => _dbContext.Set<TEntity>().RemoveRange(entities);

        private IQueryable<TEntity> ApplySpecifications(ISpecifications<TEntity, TKey> spec)
               => SpecificationsEvaluator<TEntity, TKey>.GetQuery(_dbContext.Set<TEntity>(), spec);
    }
}
