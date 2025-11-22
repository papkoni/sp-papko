using SalaryProlect.Application.DTOs.Auth;
using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Application.Abstractions.Authentication;

public interface IJwtProvider
{
    Task<TokensDto> GenerateTokens(User user);
    Task<string> GenerateAccessToken(User user);
    string GenerateRefreshToken(Guid userId);
    int GetRefreshTokenExpirationMinutes();
    Guid GetUserIdFromRefreshToken(string refreshToken);
    bool ValidateRefreshToken(string refreshToken);
}