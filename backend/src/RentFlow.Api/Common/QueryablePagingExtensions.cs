using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace RentFlow.Api.Common;

public static class QueryablePagingExtensions
{
    public static async Task<PagedResult<T>> ToPagedAsync<T>(
        this IQueryable<T> query,
        int page,
        int pageSize,
        string? sortBy = null,
        string? sortDir = "asc")
    {
        var totalCount = await query.CountAsync();

        var validPage = page < 1 ? 1 : page;
        var validSize = pageSize < 1 ? 20 : pageSize;

        var sorted = ApplySort(query, sortBy, sortDir);
        var items = await sorted
            .Skip((validPage - 1) * validSize)
            .Take(validSize)
            .ToListAsync();

        return new PagedResult<T>
        {
            Data = items,
            Pagination = new PaginationMetadata
            {
                Page = validPage,
                PageSize = validSize,
                TotalCount = totalCount,
                TotalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)validSize)
            }
        };
    }

    private static IQueryable<T> ApplySort<T>(IQueryable<T> query, string? sortBy, string? sortDir)
    {
        if (string.IsNullOrWhiteSpace(sortBy))
        {
            return query;
        }

        var prop = typeof(T).GetProperty(sortBy, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        if (prop is null)
        {
            return query;
        }

        var parameter = Expression.Parameter(typeof(T), "e");
        var propertyAccess = Expression.Property(parameter, prop);
        var keySelector = Expression.Lambda(propertyAccess, parameter);

        var methodName = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase)
            ? "OrderByDescending"
            : "OrderBy";
        var method = typeof(Queryable).GetMethods()
            .First(m => m.Name == methodName && m.GetParameters().Length == 2)
            .MakeGenericMethod(typeof(T), prop.PropertyType);

        return (IQueryable<T>)method.Invoke(null, new object[] { query, keySelector })!;
    }
}
