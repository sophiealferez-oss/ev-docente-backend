using Domain.Common.Querying;
using Microsoft.EntityFrameworkCore;

namespace Application.Common.Queries;

public static class QueryableExtensions
{
    public static async Task<PaginatedList<TDestination>> ToPaginatedListAsync<TDestination>(
        this IQueryable<TDestination> queryable,
        PaginationParameters pagination)
    {
        var count = await queryable.CountAsync();
        var items = await queryable
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return new PaginatedList<TDestination>(items, count, pagination.Page, pagination.PageSize);
    }
}