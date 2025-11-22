using Microsoft.EntityFrameworkCore;
using SalaryProlect.Persistence.Abstractions.Repositories;
using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Persistence.Repositories;

public class EmailVerificationTokenRepository(AppDbContext context) 
    : BaseRepository<EmailVerificationToken>(context), IEmailVerificationTokenRepository
{
    public async Task<List<EmailVerificationToken>> GetEmailVerificationTokesByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await context.EmailVerificationTokens
            .AsNoTracking()
            .Where(token => token.UserId == userId) 
            .ToListAsync(cancellationToken);
    }
    
    public async Task<EmailVerificationToken?> GetEmailVerificationTokenWithUserByIdAsync(
        Guid tokenId,
        CancellationToken cancellationToken = default)
    {
        return await context.EmailVerificationTokens
            .AsNoTracking()
            .Include(e => e.User)
            .FirstOrDefaultAsync(e =>
                e.Id == tokenId, 
                cancellationToken);
    }
}