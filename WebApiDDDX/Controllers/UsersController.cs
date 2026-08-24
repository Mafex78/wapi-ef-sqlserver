using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Shared.Application.Dto;
using WebApiDDDX.Application.User;
using WebApiDDDX.Application.User.Dto;

namespace WebApiDDDX.Controllers;

[ApiVersion("1.0")]
[ApiController]
[Route("api/v{version:apiVersion}/users")]
[Produces("application/json")]
public class UsersController(IUserService userService) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(long id, CancellationToken ct = default)
    {
        UserGetByIdAsyncResponse? result = await userService.GetByIdAsync(id, ct);
        return Ok(result);
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateAsync(UserCreateRequest model, CancellationToken ct = default)
    {
        UserCreateResponse result = await userService.CreateAsync(model, ct);
        return Ok(result);
    }
    
    [HttpGet]
    public async Task<IActionResult> FindPagedByFilterAsync(
        [FromQuery] UserFindPagedByFilterRequest model, 
        CancellationToken cancellationToken)
    {
        PageDto<UserFindPagedByFilterResponse> result = await userService.FindPagedByFilterAsync(model, cancellationToken);
        return Ok(result);
    }
}