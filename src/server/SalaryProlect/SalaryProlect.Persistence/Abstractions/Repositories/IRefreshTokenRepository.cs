using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Persistence.Abstractions.Repositories;

public interface IRefreshTokenRepository: IBaseRepository<RefreshToken>
{
    Task<RefreshToken?> GetRefreshTokenAsync(
        string token,
        CancellationToken cancellationToken);
}