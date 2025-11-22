namespace SalaryProlect.Application.DTOs.Salary;

public record SalaryCalculationResponseDto(
    decimal  MinSalary,
    decimal  MaxSalary);