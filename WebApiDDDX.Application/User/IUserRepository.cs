using System.Linq.Expressions;

namespace WebApiDDDX.Application.User;

public interface IUserRepository : IRepositoryBase<Domain.Entities.User>
{
    Task<Domain.Entities.User?> GetByIdAsync(long id, CancellationToken ct = default);
    
    Task<IList<Domain.Entities.User>> FindByFilterAsync(
        Expression<Func<Domain.Entities.User, bool>>? filter,
        Func<IQueryable<Domain.Entities.User>, IOrderedQueryable<Domain.Entities.User>>? orderBy = null,
        CancellationToken cancellationToken = default);
}