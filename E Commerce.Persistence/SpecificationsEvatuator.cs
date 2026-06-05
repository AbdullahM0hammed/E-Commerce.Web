using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Persistence
{
    internal static class SpecificationsEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(
            IQueryable<TEntity> entryPoint,
            ISpecifications<TEntity, TKey> specifications)
            where TEntity : BaseEntity<TKey>
        {
            var Query = entryPoint;

            if (specifications is not null)
            {
                if (specifications.Criteria is not null)
                    Query = Query.Where(specifications.Criteria);

                if (specifications.IncludeExpressions is not null && specifications.IncludeExpressions.Any())
                    foreach (var include in specifications.IncludeExpressions)
                        Query = Query.Include(include);

                if (specifications.Orderby is not null)
                    Query= Query.OrderBy(specifications.Orderby);
                if (specifications.OrderByDescending is not null)
                    Query=Query.OrderByDescending(specifications.OrderByDescending);
                if (specifications.IsPaginated)
                {
                    Query = Query.Skip(count: specifications.Skip).Take(count: specifications.Take);
                }
            }

            return Query;
        }
    }
}