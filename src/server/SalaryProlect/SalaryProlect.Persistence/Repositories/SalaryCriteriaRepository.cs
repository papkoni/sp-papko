using Microsoft.EntityFrameworkCore;
using SalaryProlect.Persistence.Abstractions.Repositories;
using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Persistence.Repositories;

public class SalaryCriteriaRepository(AppDbContext context):
    BaseRepository<SalaryCriteria>(context), ISalaryCriteriaRepository
{
    public async Task<SalaryCriteria?> GetByFunctionAndRegionAsync(
        string function,
        string region,
        CancellationToken cancellationToken = default)
    {
        return await context.SalaryCriteria
            .FirstOrDefaultAsync(s =>
                s.Function == function &&
                s.Region == region,
                cancellationToken);
    }
    
    
}