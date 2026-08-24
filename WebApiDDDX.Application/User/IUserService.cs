using Shared.Application.Dto;
using WebApiDDDX.Application.User.Dto;

namespace WebApiDDDX.Application.User;

public interface IUserService
{
    public Task<UserGetByIdAsyncResponse?> GetByIdAsync(
        long id,
        CancellationToken ct = default);
    
    public Task<UserCreateResponse> CreateAsync(
        UserCreateRequest model, 
        CancellationToken ct = default);

    public Task<PageDto<UserFindPagedByFilterResponse>> FindPagedByFilterAsync(
        UserFindPagedByFilterRequest model,
        CancellationToken ct = default);
}