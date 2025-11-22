namespace SalaryProlect.Application.DTOs.Auth;

public record TokensDto(
    string RefreshToken,
    string AccessToken
);