using SharedKernel;

namespace Sawemni.Domain.Users;

public sealed record Permission
{
    private Permission(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public static Permission Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new Exception("Permission name cannot be empty");
        }

        return new Permission(name);
    }

    // Predefined permissions
    public static class Permissions
    {
        public static readonly Permission CreateUser = new("users.create");
        public static readonly Permission ReadUser = new("users.read");
        public static readonly Permission UpdateUser = new("users.update");
        public static readonly Permission DeleteUser = new("users.delete");

        // Add more permissions as needed
        public static readonly Permission ManageRoles = new("roles.manage");
        public static readonly Permission ManagePermissions = new("permissions.manage");
    }
} 
