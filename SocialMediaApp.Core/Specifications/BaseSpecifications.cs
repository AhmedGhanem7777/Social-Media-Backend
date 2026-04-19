using SocialMediaApp.Core.Contracts.SpecificationDP;
using SocialMediaApp.Core.Entities._Common;
using System.Linq.Expressions;

namespace SocialMediaApp.Core.Specifications
{
    public class BaseSpecifications<TEntity, TKey> : ISpecifications<TEntity, TKey>
    where TEntity : class, IBaseEntity<TKey>
    where TKey : IEquatable<TKey>
    {
        public Expression<Func<TEntity, bool>>? Criteria { get; set; }
        public List<Expression<Func<TEntity, object>>> Includes { get; set; } = new();
        public List<string> IncludeStrings { get; set; } = new();

        public Expression<Func<TEntity, object>>? OrderBy { get; set; }
        public Expression<Func<TEntity, object>>? OrderByDescending { get; set; }
        public Expression<Func<TEntity, object>>? DistinctByExpression { get; private set; }
        public int? Skip { get; set; }
        public int? Take { get; set; }

        public BaseSpecifications() { }

        public BaseSpecifications(Expression<Func<TEntity, bool>> criteriaExpression)
            => Criteria = criteriaExpression;

        protected void AddInclude(Expression<Func<TEntity, object>> includeExpression)
            => Includes.Add(includeExpression);

        protected void AddInclude(string includeString)
            => IncludeStrings.Add(includeString);

        protected void ApplyOrderByAsc(Expression<Func<TEntity, object>> orderByExpression)
            => OrderBy = orderByExpression;

        protected void ApplyOrderByDescending(Expression<Func<TEntity, object>> orderByDescExpression)
            => OrderByDescending = orderByDescExpression;

        protected void ApplyDistinctBy(Expression<Func<TEntity, object>> expression)
            => DistinctByExpression = expression;

        protected void ApplyPagination(int skip, int take)
        {
            Skip = skip;
            Take = take;
        }

        protected void ApplyPaging(int skip, int take) => ApplyPagination(skip, take);
    }
}
