using System.Linq.Expressions;
using Domain.Specifications;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Specifications;

public static class SpecificationEvaluatorWithProjection
{
    public static IQueryable<TResult> GetQuery<TEntity, TResult>(
        IQueryable<TEntity> inputQuery, 
        ISpecification<TEntity> specification, 
        Expression<Func<TEntity, TResult>> selector) where TEntity : class
    {
        var query = inputQuery;

        if (specification.Criteria is not null)
        {
            query = query.Where(specification.Criteria);
        }

        query = specification.Includes.Aggregate(query, (current, include) => current.Include(include));

        if (specification.OrderBy is not null)
        {
            query = query.OrderBy(specification.OrderBy);
        }
        else if (specification.OrderByDescending is not null)
        {
            query = query.OrderByDescending(specification.OrderByDescending);
        }

        if (specification.IsPagingEnabled)
        {
            query = query.Skip(specification.Skip).Take(specification.Take);
        }

        return query.Select(selector);
    }
}