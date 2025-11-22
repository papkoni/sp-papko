using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Persistence.Abstractions.Repositories;

public interface IActionLogRepository : IBaseRepository<ActionLog>
{
    Task<List<ActionLog>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    Task<List<ActionLog>> GetLatestAsync(int count, CancellationToken cancellationToken);
}