using Microsoft.EntityFrameworkCore;
using SalaryProlect.Persistence.Abstractions.Repositories;
using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Persistence.Repositories;

public class RoleUserRepository (AppDbContext context) 
    : BaseRepository<RoleUser>(context), IRoleUserRepository
{
    public async Task<List<RoleUser>> GetRolesByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await context.RoleUsers
            .AsNoTracking()
            .Where(role => role.UserId == userId) 
            .ToListAsync(cancellationToken);
    }
}
