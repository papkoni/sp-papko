using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Persistence.Abstractions.Repositories;

public interface IRoleRepository: IBaseRepository<Role>
{
    Task<HashSet<string>> GetPermissionsByRolesAsync(IEnumerable<string> roleNames);
    Task<List<Role>> GetRolesByNameAsync(
        IEnumerable<string> roleNames,  
        CancellationToken cancellationToken);
}