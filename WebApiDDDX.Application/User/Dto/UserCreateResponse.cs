namespace WebApiDDDX.Application.User.Dto;

public record UserCreateResponse
{
    public required string? Name { get; init; }
    public required string? Surname { get; init; }
    public required string Email { get; init; }

    public static explicit operator UserCreateResponse(Domain.Entities.User entity)
    {
        return new UserCreateResponse()
        {
            Name = entity.Name,
            Surname = entity.Surname,
            Email = entity.Email
        };
    }
}