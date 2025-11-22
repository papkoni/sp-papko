using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Persistence.Abstractions.Repositories;

public interface IEmailVerificationTokenRepository: IBaseRepository<EmailVerificationToken>
{
    Task<EmailVerificationToken?> GetEmailVerificationTokenWithUserByIdAsync(
        Guid tokenId,
        CancellationToken cancellationToken = default);

    Task<List<EmailVerificationToken>> GetEmailVerificationTokesByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
