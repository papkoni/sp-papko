using Microsoft.EntityFrameworkCore;
using SalaryProlect.Persistence.Abstractions.Repositories;
using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Persistence.Repositories;

public class UserRepository(AppDbContext context):
    BaseRepository<User>(context), IUserRepository
{

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await context.Users
            .AsNoTracking()
            .Include(u => u.RefreshToken)
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<User?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await context.Users
            .AsNoTracking()
            .Include(u => u.RefreshToken)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }
    
    public async Task<List<User>> GetActiveUsersAsync(CancellationToken cancellationToken)
    {
        return await context.Users
            .Where(u => u.Status)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
    
    public async Task<HashSet<string>> GetUserRoleNamesAsync(Guid userId)
    {
        return await context.Users
            .Where(user => user.Id == userId)
            .SelectMany(user => user.Roles) 
            .Select(role => role.Name) 
            .ToHashSetAsync();
    }
    
    public async Task<HashSet<string>> GetUserPermissionsAsync(Guid userId)
    {
        ICollection<Role>[] roles = await context.Users
            .Include(x => x.Roles)
            .ThenInclude(x => x.Permissions)
            .Where(x => x.Id == userId)
            .Select(x => x.Roles)
            .ToArrayAsync();

        return roles
            .SelectMany(x => x)
            .SelectMany(x => x.Permissions)
            .Select(x => x.Name)
            .ToHashSet();
    }
    
    public async Task<User?> GetUserWithRolesAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await context.Users
            .AsNoTracking()
            .Include(u => u.RoleUsers)
            .ThenInclude(ru => ru.Role)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
    }

    public async Task<List<User>> GetAllUsersWithRolesAsync(CancellationToken cancellationToken)
    {
        return await context.Users
            .AsNoTracking()
            .Include(u => u.RoleUsers)
            .ThenInclude(ru => ru.Role)
            .ToListAsync(cancellationToken);
    }
}
