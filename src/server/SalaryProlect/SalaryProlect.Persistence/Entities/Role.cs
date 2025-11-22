using SalaryProlect.Persistence.Primitives;

namespace SalaryProlect.Persistence.Entities;

public sealed class Role : Enumeration<Role>
{
    public static readonly Role User = new(1, "User");
    public static readonly Role Admin = new(2, "Admin");
    
    public Role(int id, string name)
        : base(id, name)
    {
    }

    public ICollection<Permission> Permissions { get; set; } =  new List<Permission>();
    public ICollection<RoleUser> RoleUsers { get; set; }
    public ICollection<User> Users { get; set; } =  new List<User>();
} 