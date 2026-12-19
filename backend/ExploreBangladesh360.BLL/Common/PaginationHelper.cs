using Microsoft.EntityFrameworkCore;

namespace ExploreBangladesh360.BLL.Common;

public static class PaginationHelper
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        PaginationRequest request)
    {
        if (request.Page < 1 ||
            request.PageSize < 1 ||
            request.PageSize > 100)
        {
            throw new ArgumentException(
                "Invalid pagination parameters.");
        }

        var totalCount = await query.CountAsync();

        long offset = (long)(request.Page - 1)
                      * request.PageSize;

        var items = offset >= totalCount
            ? new List<T>()
            : await query
                .Skip((int)offset)
                .Take(request.PageSize)
                .ToListAsync();

        return new PagedResult<T>
        {
            Items = items,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}