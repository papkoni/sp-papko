using Microsoft.EntityFrameworkCore;
using SalaryProlect.Persistence.Abstractions.Repositories;
using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Persistence.Repositories;

public class ActionLogRepository(AppDbContext context) 
    : BaseRepository<ActionLog>(context), IActionLogRepository
{
    public async Task<List<ActionLog>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await context.ActionLogs
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.Date)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ActionLog>> GetLatestAsync(int count, CancellationToken cancellationToken)
    {
        return await context.ActionLogs
            .OrderByDescending(l => l.Date)
            .Take(count)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}
