using Microsoft.EntityFrameworkCore;
using SalaryProlect.Persistence.Abstractions.Repositories;
using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Persistence.Repositories;

public class RefreshTokenRepository(AppDbContext context) 
    : BaseRepository<RefreshToken>(context), IRefreshTokenRepository
{
    public async Task<RefreshToken?> GetRefreshTokenAsync(
        string token, 
        CancellationToken cancellationToken)
    {
        return await context.RefreshTokens
            .AsNoTracking()
            .Include(rt => rt.User) 
            .FirstOrDefaultAsync(rt => rt.Token == token, cancellationToken);
    }
}