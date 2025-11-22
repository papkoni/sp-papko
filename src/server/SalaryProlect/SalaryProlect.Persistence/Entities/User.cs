
namespace SalaryProlect.Persistence.Entities;

public class User
{
    private User() { }
    
    public User(
        string firstName,
        string lastName, 
        string email,
        string passwordHash,
        bool status)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PasswordHash = passwordHash;
        Status = status;
        CreatedAt = DateTime.UtcNow;
        Id = Guid.NewGuid();
    }
    
    public User(
        Guid id,
        DateTime createdAt,
        string firstName,
        string lastName, 
        string email,
        string passwordHash,
        bool status)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PasswordHash = passwordHash;
        Status = status;
        CreatedAt = createdAt;
    }
    
    public Guid Id { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public bool Status { get; private set; } 
    public DateTime CreatedAt { get; private set; }
    
    public ICollection<Role> Roles { get; set; } = new List<Role>();
    public ICollection<RoleUser> RoleUsers { get; set; } = new List<RoleUser>();
    public ICollection<ActionLog>? ActionLogs { get; private set; } = new List<ActionLog>();
    public virtual RefreshToken? RefreshToken { get; private set; }
}


