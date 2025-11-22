using SalaryProlect.Application.DTOs.Auth;
using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Application.Abstractions.Services;

public interface IAuthService
{
    Task<TokensDto> LoginAsync(
        LoginRequestDto loginDto,
        CancellationToken cancellationToken);
    Task<TokensDto> RefreshTokens(
        string refreshToken,
        CancellationToken cancellationToken);
    Task RevokeToken(Guid id, CancellationToken cancellationToken);
    Task<TokensDto> VerifyEmailAsync(
        VerifyEmailRequestDto verifyEmailRequestDto,
        CancellationToken cancellationToken);
    Task LoginWithForgotPasswordAsync(string email, CancellationToken cancellationToken);
    
}