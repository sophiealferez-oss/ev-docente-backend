using Domain.Abstractions;
using Domain.Common.Querying;
using Domain.Primitives;
using Domain.Specifications;
using System.Linq.Expressions;

namespace Domain.Extensions;

public static class RepositoryExtensions
{
    public static async Task<PaginatedList<TDto>> GetProjectedFilteredPaginatedAsync<T, TId, TDto>(
        this IRepository<T, TId> repository,
        Expression<Func<T, bool>> criteria,
        Expression<Func<T, object>>? orderBy,
        bool isAscending,
        int skip,
        int take,
        Expression<Func<T, TDto>> selector,
        CancellationToken cancellationToken = default)
        where T : AggregateRoot<TId>
        where TId : notnull
    {
        var query = repository.GetAll().Where(criteria);

        if (orderBy != null)
        {
            query = isAscending 
                ? query.OrderBy(orderBy) 
                : query.OrderByDescending(orderBy);
        }

        var totalCount = await Task.Run(() => query.Count(), cancellationToken);

        var items = await Task.Run(() => 
            query
                .Skip(skip)
                .Take(take)
                .Select(selector)
                .ToList(), cancellationToken);

        return new PaginatedList<TDto>(items, totalCount, (skip / take) + 1, take);
    }
}