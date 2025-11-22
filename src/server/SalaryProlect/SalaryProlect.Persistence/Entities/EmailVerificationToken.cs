namespace SalaryProlect.Persistence.Entities;

public class EmailVerificationToken
{
    public EmailVerificationToken(
        Guid userId,
        string codeHash)
    {
        UserId =  userId;
        CodeHash = codeHash;
        Id = Guid.NewGuid();
        CreatedOnUtc = DateTime.UtcNow;
        ExpiresOnUtc = DateTime.UtcNow.AddMinutes(10);
    }
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public string CodeHash { get; init; } 
    public DateTime ExpiresOnUtc { get; set; }
    public User User { get; set; }
}