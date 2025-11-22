using Microsoft.EntityFrameworkCore;
using SalaryProlect.Persistence.Abstractions.Repositories;
using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Persistence.Repositories;

public class RoleRepository(AppDbContext context) 
    : BaseRepository<Role>(context), IRoleRepository
{
    public async Task<HashSet<string>> GetPermissionsByRolesAsync(IEnumerable<string> roleNames)
    {
        var roles = await context.Roles
            .AsNoTracking()
            .Where(role => roleNames.Contains(role.Name)) 
            .Include(role => role.Permissions) 
            .ToListAsync();

        return roles
            .SelectMany(role => role.Permissions)
            .Select(permission => permission.Name) 
            .ToHashSet(); 
    }
    
    public async Task<List<Role>> GetRolesByNameAsync(
        IEnumerable<string> roleNames,
        CancellationToken cancellationToken = default)
    {
        return await context.Roles
            .Where(role => roleNames.Contains(role.Name)) 
            .ToListAsync(cancellationToken);
    }
}