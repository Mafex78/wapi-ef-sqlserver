using System.Linq.Expressions;
using Shared.Application;
using Shared.Application.Dto;
using WebApiDDDX.Application.User.Dto;

namespace WebApiDDDX.Application.User;

public class UserService(IUserRepository userRepository, IUnitOfWork unitOfWork) : IUserService
{
    public async Task<UserGetByIdAsyncResponse?> GetByIdAsync(
        long id, 
        CancellationToken ct = default)
    {
        Domain.Entities.User? result = await userRepository.GetByIdAsync(id, ct);
        return result != null ? (UserGetByIdAsyncResponse)result : null;
    }
    
    public async Task<UserCreateResponse> CreateAsync(
        UserCreateRequest model, 
        CancellationToken ct = default)
    {
        Domain.Entities.User user = (Domain.Entities.User)model;
        await userRepository.Insert(user, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return (UserCreateResponse)user;
    }
    
    public async Task<PageDto<UserFindPagedByFilterResponse>> FindPagedByFilterAsync(
        UserFindPagedByFilterRequest model, 
        CancellationToken ct = default)
    {
        Expression<Func<Domain.Entities.User, bool>> filter = ExpressionExtensions.True<Domain.Entities.User>();
        
        var result = await userRepository
            .FindPagedByFilter(
                filter, 
                source => new UserFindPagedByFilterResponse()
                {
                    Name = source.Name,
                    Surname = source.Surname,
                    Email = source.Email
                },
                model, 
                ct);
        
        return new PageDto<UserFindPagedByFilterResponse>()
        {
            PageSize = result.PageSize,
            CurrentPage = result.CurrentPage,
            TotalItems = result.TotalItems,
            TotalPages = result.TotalPages,
            Items = result.Items?.Select(x => (UserFindPagedByFilterResponse)x).ToList()
                    ?? new List<UserFindPagedByFilterResponse>()
        };
    }
}