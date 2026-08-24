using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WebApiDDDX.Application.User;

namespace WebApiDDDX.Infrastructure.DataAccess.User;

public class UserRepository : RepositoryBase<Domain.Entities.User, long>, IUserRepository
{
    private readonly TestDbContext _dbContext;
    
    public UserRepository(TestDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<Domain.Entities.User?> GetByIdAsync(long id, CancellationToken ct = default)
    {
        return await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    // public async Task<IPagedList<Domain.Entities.User>> FindPagedByFilterAsync(
    //     Expression<Func<Domain.Entities.User, bool>>? filter,
    //     IFilterPaging paging,
    //     CancellationToken cancellationToken = default)
    // {
    //     return await FindPagedByFilterAsync(filter, paging, null, cancellationToken);
    // }
    
    public async Task<IList<Domain.Entities.User>> FindByFilterAsync(
        Expression<Func<Domain.Entities.User, bool>>? filter,
        Func<IQueryable<Domain.Entities.User>, IOrderedQueryable<Domain.Entities.User>>? orderBy = null,
        CancellationToken cancellationToken = default)
    {
        return await FindByFilterAsync(filter, null, orderBy, null, cancellationToken);
    }
}