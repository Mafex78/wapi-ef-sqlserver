using System.Linq.Expressions;
using Shared.Application;

namespace WebApiDDDX.Application;

public interface IRepositoryBase<T>
    where T : class
{
     Task Insert(T? item, CancellationToken cancellationToken = default);

     Task Delete(T? item, CancellationToken cancellationToken = default);

     /// <summary>
     /// Recupera solo gli elementi richiesti di una tabella 
     /// applicando il selettore in modo tale da recuperare solo i
     /// dati richiesti. La query a db è paginata
     /// </summary>
     /// <param name="filter">Filtro sulla tabella</param>
     /// <param name="selector">Selettore per applicare il filtro
     /// sui campi della tabella e sotto-entità</param>
     /// <param name="paging">Filtro per la paginazione</param>
     /// <param name="cancellationToken"></param>
     /// <typeparam name="TResult">Dto di output dinamico</typeparam>
     /// <returns>Lista paginata del tipo del selettore</returns>
     Task<IPagedList<TResult>> FindPagedByFilter<TResult>(
         Expression<Func<T, bool>>? filter,
         Expression<Func<T, TResult>> selector,
         IFilterPaging paging,
         CancellationToken cancellationToken = default) where TResult : class;

     /// <summary>
     /// Recupera gli elementi di una tabella senza paginazione applicando dei filtri
     /// </summary>
     /// <param name="filter">Filtro da applicare nella where</param>
     /// <param name="select">Filtro da applicare nella select</param>
     /// <param name="orderBy">Ordinamento dei dati</param>
     /// <param name="numberOfItems">Numero di elementi da recuperare</param>
     /// <param name="cancellationToken"></param>
     /// <returns>Elementi trovati</returns>
     Task<IList<TResult>> FindByFilterAsync<TResult>(
         Expression<Func<T, bool>>? filter,
         Expression<Func<T, TResult>> select,
         Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
         int? numberOfItems = null,
         CancellationToken cancellationToken = default);
}