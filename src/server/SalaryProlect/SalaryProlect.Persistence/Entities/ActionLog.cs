namespace SalaryProlect.Persistence.Entities;

public class ActionLog
{
    private ActionLog() { }
    
    public ActionLog(Guid userId, string url)
    {
        UserId = userId;
        Url = url;
        Date = DateTime.UtcNow;
        Id = Guid.NewGuid();
    }
    
    public Guid Id { get; private set; }
    public DateTime Date { get; private set; }
    public string Url { get; private set; } 
    public Guid UserId { get; private set; }
    public User? User { get; private set; }
}