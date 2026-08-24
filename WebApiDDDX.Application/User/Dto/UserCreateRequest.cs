namespace WebApiDDDX.Application.User.Dto;

public record UserCreateRequest
{
    public required string? Name { get; init; }
    public required string? Surname { get; init; }
    public required string Email { get; init; }

    public static explicit operator Domain.Entities.User(UserCreateRequest dto)
    {
        return new Domain.Entities.User(dto.Email, dto.Name, dto.Surname);
    }
}