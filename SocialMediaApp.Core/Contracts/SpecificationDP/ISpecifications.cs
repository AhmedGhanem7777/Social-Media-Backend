using SocialMediaApp.Core.Entities._Common;
using System.Linq.Expressions;

namespace SocialMediaApp.Core.Contracts.SpecificationDP
{
    public interface ISpecifications<TEntity, TKey>
    where TEntity : class, IBaseEntity<TKey>
    where TKey : IEquatable<TKey>
    {
        Expression<Func<TEntity, bool>>? Criteria { get; set; }
        List<Expression<Func<TEntity, object>>> Includes { get; set; }
        Expression<Func<TEntity, object>>? OrderBy { get; set; }
        Expression<Func<TEntity, object>>? OrderByDescending { get; set; }
        Expression<Func<TEntity, object>>? DistinctByExpression { get; }
        int? Skip { get; set; }
        int? Take { get; set; }
    }
}
