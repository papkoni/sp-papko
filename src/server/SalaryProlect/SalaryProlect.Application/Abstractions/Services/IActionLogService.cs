namespace SalaryProlect.Application.Abstractions.Services;

public interface IActionLogService
{
    Task CreateActionLogAsync(
        Guid userId,
        string url,
        CancellationToken cancellationToken);
}