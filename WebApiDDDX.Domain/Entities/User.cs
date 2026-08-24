using Shared.Domain;

namespace WebApiDDDX.Domain.Entities;

public class User : IEntity<long>
{
    public long Id { get; private set; }
    public string? Name { get; private set; }
    public string? Surname { get; private set; }
    public string Email { get; private set; }

    public User(string email, string? name = null, string? surname = null)
    {
        if(string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email cannot be null or empty.", nameof(email));
        }
        
        Email = email;
        Name = name;
        Surname = surname;
    }
}