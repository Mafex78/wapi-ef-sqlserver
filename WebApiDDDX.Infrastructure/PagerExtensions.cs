using System.Linq.Dynamic.Core;
using Microsoft.EntityFrameworkCore;
using Shared.Application;

namespace WebApiDDDX.Infrastructure;

/// <summary>
/// Utility per gestire la paginazione con EF
/// </summary>
public static class PagerExtensions
{
    /// <summary>
    /// Paginazione
    /// </summary>
    /// <param name="query">Query da eseguire</param>
    /// <param name="paging">Parametri di paginazione</param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="TModel">Entità</typeparam>
    /// <returns>Oggetto paged</returns>
    public static async Task<IPagedList<TModel>> PaginateAsync<TModel>(
        this IQueryable<TModel> query,
        IFilterPaging paging,
        CancellationToken cancellationToken = default) where TModel : class
    {
        var paged = new PagedList<TModel>();
        paged.CurrentPage = paging.Page < 0 ? 1 : paging.Page;
        paged.PageSize = paging.PageSize;

        if (!string.IsNullOrEmpty(paging.SortBy))
        {
            if (string.IsNullOrEmpty(paging.SortDirection))
            {
                paging.SortDirection = "ascending";
            }

            query = query.OrderBy($"{paging.SortBy} {paging.SortDirection}");
        }

        var startRow = (paged.CurrentPage - 1) * paging.PageSize;
        paged.Items = await query
            .Skip(startRow)
            .Take(paging.PageSize)
            .ToListAsync(cancellationToken);

        paged.TotalItems = await query.CountAsync(cancellationToken);
        paged.TotalPages = (int)Math.Ceiling(paged.TotalItems / (double)paging.PageSize);

        return paged;
    }
}