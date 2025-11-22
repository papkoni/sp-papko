namespace SalaryProlect.Application.DTOs.Auth;

public record VerifyEmailRequestDto(
    int Code,
    string Email);