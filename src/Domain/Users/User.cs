using SharedKernel;

namespace Sawemni.Domain.Users;

public sealed class User : Entity
{
    private readonly HashSet<Role> _roles = [];
    private readonly HashSet<Permission> _directPermissions = [];

    private User(
        Guid id,
        string email,
        string firstName,
        string lastName,
        string passwordHash)
    {
        Id = id;
        Email = email;
        FirstName = firstName;
        LastName = lastName;
        PasswordHash = passwordHash;
    }

    public Guid Id { get; private set; }
    public string Email { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string PasswordHash { get; private set; }
    public IReadOnlySet<Role> Roles => _roles;
    public IReadOnlySet<Permission> DirectPermissions => _directPermissions;

    public static User Create(
        string email,
        string firstName,
        string lastName,
        string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new DomainException("Email cannot be empty");
        }

        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new DomainException("First name cannot be empty");
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new DomainException("Last name cannot be empty");
        }

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new DomainException("Password hash cannot be empty");
        }

        return new User(
            Guid.NewGuid(),
            email,
            firstName,
            lastName,
            passwordHash);
    }

    public void AddRole(Role role)
    {
        _roles.Add(role);
    }

    public void RemoveRole(Role role)
    {
        _roles.Remove(role);
    }

    public void AddDirectPermission(Permission permission)
    {
        _directPermissions.Add(permission);
    }

    public void RemoveDirectPermission(Permission permission)
    {
        _directPermissions.Remove(permission);
    }

    public bool HasPermission(Permission permission)
    {
        // Check direct permissions first
        if (_directPermissions.Contains(permission))
        {
            return true;
        }

        // Then check permissions from roles
        return _roles.Any(role => role.HasPermission(permission));
    }
}
