using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Shared.Application;
using Shared.Domain;
using WebApiDDDX.Application;

namespace WebApiDDDX.Infrastructure;

public class RepositoryBase<T, TKey> : IRepositoryBase<T>
    where T : class, IEntity<TKey>
{
    private readonly DbSet<T> _dbSet;

    protected RepositoryBase(TestDbContext dbContext)
    {
        _dbSet = dbContext.Set<T>();
    }

    public Task Insert(T? item, CancellationToken cancellationToken = default)
    {
        if (item == null)
        {
            return Task.CompletedTask;
        }

        _dbSet.AddAsync(item, cancellationToken);
        return Task.CompletedTask;
    }

    public Task Delete(T? item, CancellationToken cancellationToken = default)
    {
        if (item == null)
        {
            return Task.CompletedTask;
        }

        _dbSet.Remove(item);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Recupera gli elementi di una tabella senza paginazione applicando dei filtri
    /// </summary>
    /// <param name="filter">Filtro da applicare nella where</param>
    /// <param name="includes">Funzione che prende in input un oggetto di tipo IQueryable
    /// e restituisce in output un oggetto di tipo IIncludableQueryable
    /// (permette di specificare le entità da includere alla query tramite i metodi 
    /// "Include" e "ThenInclude")
    /// </param>
    /// <param name="orderBy">Ordinamento dei dati</param>
    /// <param name="numberOfItems"></param>
    /// <param name="cancellationToken"></param>
    /// <returns>Elementi trovati</returns>
    protected async Task<IList<T>> FindByFilterAsync(
        Expression<Func<T, bool>>? filter,
        Func<IQueryable<T>, IIncludableQueryable<T, object>>? includes = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        int? numberOfItems = null,
        CancellationToken cancellationToken = default)
    {
        // Fake filter, always true
        filter ??= x => true;

        // Take requires OrderBy to avoid unpredictable results
        orderBy ??= q => q.OrderBy(e => e.Id);
        
        var query = _dbSet
            .AsQueryable()
            .AsNoTracking();

        if (includes != null)
        {
            query = includes(query);
        }
        
        query = query.Where(filter);

        query = orderBy(query);
        
        if (numberOfItems.HasValue)
        {
            query = query.Take(numberOfItems.Value);
        }

        return await query
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IList<TResult>> FindByFilterAsync<TResult>(
        Expression<Func<T, bool>>? filter,
        Expression<Func<T, TResult>> select,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        int? numberOfItems = null,
        CancellationToken cancellationToken = default)
    {
        // Fake filter, always true
        filter ??= x => true;

        var query = _dbSet
            .AsQueryable()
            .AsNoTracking();
        
        query = query.Where(filter);

        if (orderBy != null)
        {
            query = orderBy(query);
        }
        
        if (numberOfItems.HasValue)
        {
            query = query.Take(numberOfItems.Value);
        }

        return await query
            .Select(select)
            .ToListAsync(cancellationToken);
    }
    
    protected async Task<IPagedList<T>> FindPagedByFilterAsync(
        Expression<Func<T, bool>>? filter, 
        IFilterPaging paging,
        Func<IQueryable<T>, IIncludableQueryable<T, object>>? includes = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .AsQueryable()
            .AsNoTracking();
             
        if (includes != null)
        {
            query = includes(query);
        }
         
        if (filter != null)
        {
            query = query.Where(filter);
        }

        return await query.PaginateAsync(
            paging, 
            cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IPagedList<TResult>> FindPagedByFilter<TResult>(
        Expression<Func<T, bool>>? filter,
        Expression<Func<T, TResult>> selector,
        IFilterPaging paging,
        CancellationToken cancellationToken = default) where TResult : class
    {
        var query = _dbSet
            .AsQueryable()
            .AsNoTracking();

        if (filter != null)
        {
            query = query.Where(filter);
        }

        var projectedQuery = query
            .AsNoTracking()
            .Select(selector);

        return await projectedQuery.PaginateAsync(
                paging, 
                cancellationToken);
    }
}