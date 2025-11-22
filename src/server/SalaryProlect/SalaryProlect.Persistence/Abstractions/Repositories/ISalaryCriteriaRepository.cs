using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Persistence.Abstractions.Repositories;

public interface ISalaryCriteriaRepository
{
    Task<SalaryCriteria?> GetByFunctionAndRegionAsync(
        string function,
        string region,
        CancellationToken cancellationToken = default);
}