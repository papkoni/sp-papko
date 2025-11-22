using System.Text.Json.Serialization;

namespace SalaryProlect.Application.DTOs.Salary;

public record SalaryCalculationRequestDto(
    [property: JsonPropertyName("job_function")]
        string Function,
        int Experience, 
        string Region);