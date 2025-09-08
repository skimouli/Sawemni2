using SharedKernel;

namespace Sawemni.Domain.Users;

public sealed class Role : Entity
{
    private readonly HashSet<Permission> _permissions = [];

    private Role(Guid id, string name)
    {
        Id = id;
        Name = name;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public IReadOnlySet<Permission> Permissions => _permissions;

    public static Role Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new Exception("Role name cannot be empty");
        }

        return new Role(Guid.NewGuid(), name);
    }

    public void AddPermission(Permission permission)
    {
        _permissions.Add(permission);
    }

    public void RemovePermission(Permission permission)
    {
        _permissions.Remove(permission);
    }

    public bool HasPermission(Permission permission)
    {
        return _permissions.Contains(permission);
    }
} 
