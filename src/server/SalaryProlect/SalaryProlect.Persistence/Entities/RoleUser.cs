namespace SalaryProlect.Persistence.Entities;

public class RoleUser
{
    public RoleUser(int roleId, Guid userId)
    {
        RoleId = roleId;
        UserId = userId;
    }
    public int RoleId { get; set; }
    public Role Role { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } 
}
