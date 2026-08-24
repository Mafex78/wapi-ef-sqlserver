namespace WebApiDDDX.Application.User.Dto;

public record UserGetByIdAsyncResponse
{
    public required string? Name { get; init; }
    public required string? Surname { get; init; }
    public required string Email { get; init; }

    public static explicit operator UserGetByIdAsyncResponse(Domain.Entities.User entity)
    {
        return new UserGetByIdAsyncResponse()
        {
            Name = entity.Name ?? string.Empty,
            Surname = entity.Surname ?? string.Empty,
            Email = entity.Email
        };
    }
}