using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Persistence.Abstractions.Repositories;

public interface IRoleUserRepository: IBaseRepository<RoleUser>
{
    Task<List<RoleUser>> GetRolesByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}