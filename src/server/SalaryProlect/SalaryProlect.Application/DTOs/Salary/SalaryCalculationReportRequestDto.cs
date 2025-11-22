using System.Text.Json.Serialization;

namespace SalaryProlect.Application.DTOs.Salary;

public record SalaryCalculationReportRequestDto(
    string FirstName,
    string LastName, 
    DateOnly  BirthDate,
    string EmployeeNumber,
    [property: JsonPropertyName("job_function")]
    string Function,
    int Experience, 
    string Region,
    decimal  MinSalary,
    decimal  MaxSalary);