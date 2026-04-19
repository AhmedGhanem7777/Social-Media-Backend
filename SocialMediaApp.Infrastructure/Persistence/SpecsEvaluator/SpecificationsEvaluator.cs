using Microsoft.EntityFrameworkCore;
using SocialMediaApp.Core.Contracts.SpecificationDP;
using SocialMediaApp.Core.Entities._Common;

namespace SocialMediaApp.Infrastructure.Persistence.SpecsEvaluator
{
    public static class SpecificationsEvaluator<TEntity, TKey>
    where TEntity : class, IBaseEntity<TKey>
    where TKey : IEquatable<TKey>
    {
        public static IQueryable<TEntity> GetQuery(IQueryable<TEntity> inputQuery, ISpecifications<TEntity, TKey> spec)
        {
            var query = inputQuery;

            if (spec.Criteria is not null)
                query = query.Where(spec.Criteria);

            if (spec.DistinctByExpression is not null)
                query = query.DistinctBy(spec.DistinctByExpression);

            if (spec.OrderBy is not null)
                query = query.OrderBy(spec.OrderBy);
            else if (spec.OrderByDescending is not null)
                query = query.OrderByDescending(spec.OrderByDescending);

            if (spec.Skip.HasValue)
                query = query.Skip(spec.Skip.Value);

            if (spec.Take.HasValue)
                query = query.Take(spec.Take.Value);

            if (spec.Includes?.Count > 0)
                query = spec.Includes.Aggregate(query, (q, include) => q.Include(include));

            return query;
        }
    }
}
