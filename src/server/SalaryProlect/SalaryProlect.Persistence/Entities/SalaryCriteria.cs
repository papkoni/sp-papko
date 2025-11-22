namespace SalaryProlect.Persistence.Entities;

public class SalaryCriteria
{
    public SalaryCriteria(
        string region,
        string function,
        bool isLead,
        decimal  minSalary,
        decimal  maxSalary)
    {
        Id = Guid.NewGuid();
        Region = region;
        Function = function;
        IsLead = isLead;
        MinSalary = minSalary;
        MaxSalary = maxSalary;
    }

    public SalaryCriteria(
        Guid id,
        string region,
        string function,
        bool isLead,
        decimal  minSalary,
        decimal  maxSalary)
    {
        Id = id;
        Region = region;
        Function = function;
        IsLead = isLead;
        MinSalary = minSalary;
        MaxSalary = maxSalary;
    }
    
    private SalaryCriteria(){}
    public bool IsLead  { get; init; }
    public Guid Id { get; init; }
    public string Region { get; init; }
    public string Function { get; init; }
    public decimal  MinSalary { get; init; }
    public decimal  MaxSalary { get; init; }
}