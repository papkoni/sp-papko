using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Persistence.Abstractions.Repositories;

public interface IUserRepository : IBaseRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);
    Task<List<User>> GetActiveUsersAsync(CancellationToken cancellationToken);
    Task<User?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);
    Task<HashSet<string>> GetUserRoleNamesAsync(Guid userId);
    Task<HashSet<string>> GetUserPermissionsAsync(Guid userId);
    Task<User?> GetUserWithRolesAsync(Guid userId, CancellationToken cancellationToken);
    Task<List<User>> GetAllUsersWithRolesAsync(CancellationToken cancellationToken);
}