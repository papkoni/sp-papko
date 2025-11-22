using SalaryProlect.Application.DTOs.Salary;

namespace SalaryProlect.Application.Abstractions.Services;

public interface IReportService
{
    Task<byte[]> GenerateReport(
        SalaryCalculationReportRequestDto reportRequestDto,
        CancellationToken cancellationToken = default);
}