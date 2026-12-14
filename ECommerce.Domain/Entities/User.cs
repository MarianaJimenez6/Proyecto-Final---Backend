using ECommerce.Domain.Exceptions;

namespace ECommerce.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string Role { get; private set; } = "Customer";
    public DateTime CreatedAt { get; private set; }

    private User() { }

    public User(string name, string email, string passwordHash, string role = "Customer")
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainRuleException("El nombre es obligatorio.");
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainRuleException("El email es obligatorio.");
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainRuleException("La contraseña es obligatoria.");
        if (string.IsNullOrWhiteSpace(role))
            throw new DomainRuleException("El rol es obligatorio.");

        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
        CreatedAt = DateTime.UtcNow;
    }
}
