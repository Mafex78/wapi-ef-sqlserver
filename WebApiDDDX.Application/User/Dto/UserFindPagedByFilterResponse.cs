namespace WebApiDDDX.Application.User.Dto;

public record UserFindPagedByFilterResponse
{
    public required string? Name { get; init; }
    public required string? Surname { get; init; }
    public required string Email { get; init; }

    public static explicit operator UserFindPagedByFilterResponse(Domain.Entities.User entity)
    {
        return new UserFindPagedByFilterResponse()
        {
            Name = entity.Name,
            Surname = entity.Surname,
            Email = entity.Email
        };
    }
}