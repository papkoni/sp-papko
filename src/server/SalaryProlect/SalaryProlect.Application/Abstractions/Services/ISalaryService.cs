using SalaryProlect.Application.DTOs.Salary;

namespace SalaryProlect.Application.Abstractions.Services;

public interface ISalaryService
{
    Task<SalaryCalculationResponseDto> CalculateSalaryRange(
        SalaryCalculationRequestDto requestDto,
        CancellationToken cancellationToken);
}