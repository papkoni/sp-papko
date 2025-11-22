using System.Security.Cryptography;
using FluentEmail.Core;
using SalaryProlect.Application.Abstractions.Authentication;
using SalaryProlect.Application.Abstractions.Security;
using SalaryProlect.Application.Abstractions.Services;
using SalaryProlect.Application.DTOs.Auth;
using SalaryProlect.Application.Exceptions;
using SalaryProlect.Persistence.Abstractions; 
using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Application.Services;

public class AuthService(
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IJwtProvider jwtProvider,
    IFluentEmail fluentEmail): IAuthService
{
    public async Task<TokensDto> LoginAsync(
        LoginRequestDto loginDto,
        CancellationToken cancellationToken)
    {
        var user = await unitOfWork.UserRepository.GetByEmailAsync(loginDto.Email, cancellationToken);
        if (user == null)
        {
            throw new UnauthorizedException("Invalid password or email");
        }
        
        var isPasswordValid = passwordHasher.Verify(loginDto.Password, user.PasswordHash);
        if (!isPasswordValid)
        {
            throw new UnauthorizedException("Invalid password or email");
        }
        
        var tokens = await jwtProvider.GenerateTokens(user);
        
        if (user.RefreshToken == null)
        {
            var refreshToken = new RefreshToken(tokens.RefreshToken, jwtProvider.GetRefreshTokenExpirationMinutes(), user.Id);
           
            await unitOfWork.RefreshTokenRepository.CreateAsync(refreshToken, cancellationToken);
        }
        else
        {
            UpdateRefreshToken(
                user,
                tokens.RefreshToken, 
                jwtProvider.GetRefreshTokenExpirationMinutes());
        }
        
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return tokens;
    }

    public async Task<TokensDto> RefreshTokens(
        string refreshToken, 
        CancellationToken cancellationToken)
    {
        var isValidToken = jwtProvider.ValidateRefreshToken(refreshToken);
        if (!isValidToken)
        {
            throw new InvalidTokenException("Token was expire");
        }
        
        var extractedUserId = jwtProvider.GetUserIdFromRefreshToken(refreshToken);
        var user = await unitOfWork.UserRepository.GetByIdAsync(extractedUserId, cancellationToken);
        if (user == null)
        {
            throw new NotFoundException("User not found");
        }
        
        var isInvalidToken = user.RefreshToken == null || user.RefreshToken.IsRevoked || (user.RefreshToken.ExpiryDate < DateTime.UtcNow);
        if (isInvalidToken)
        {
            throw new InvalidTokenException("Token is invalid");
        }
        
        var tokens = await jwtProvider.GenerateTokens(user);
        UpdateRefreshToken(user, tokens.RefreshToken, jwtProvider.GetRefreshTokenExpirationMinutes() );
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return tokens;
    }

    public async Task RevokeToken(Guid id, CancellationToken cancellationToken)
    {
        var existingUser = await unitOfWork.UserRepository.GetByIdAsync(id, cancellationToken)
                           ?? throw new NotFoundException($"User with id {id} doesn't exists");

        existingUser.RefreshToken.IsRevoked = true;        
        
        unitOfWork.RefreshTokenRepository.Update(existingUser.RefreshToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
    
    public async Task LoginWithForgotPasswordAsync(string email, CancellationToken cancellationToken)
    {
        var user = await unitOfWork.UserRepository.GetByEmailAsync(email, cancellationToken);
        if (user == null)
        {
            return;
        }
        
        var code = GenerateCode();
        var codeHash = passwordHasher.Generate(code.ToString());
        var verificationToken = new EmailVerificationToken(user.Id, codeHash);
        
        await unitOfWork.EmailVerificationTokenRepository
            .CreateAsync(
                verificationToken, 
                cancellationToken);

        await fluentEmail
            .To(email)
            .Subject("Forgot Password")
            .Body($"Your code: {code} ")
            .SendAsync();

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
    
    public async Task<TokensDto> VerifyEmailAsync(VerifyEmailRequestDto verifyEmailRequestDto, CancellationToken cancellationToken)
    {
        var user = await unitOfWork.UserRepository.GetByEmailAsync(verifyEmailRequestDto.Email, cancellationToken);
        if (user == null)
        {
            throw new UnauthorizedException("Invalid code or email");
        }
        
        var userCodes = await unitOfWork.EmailVerificationTokenRepository
            .GetEmailVerificationTokesByUserIdAsync(user.Id, cancellationToken);
        
        var matchingCode = userCodes.FirstOrDefault(uc =>
            passwordHasher.Verify(verifyEmailRequestDto.Code.ToString(), uc.CodeHash));
        
        var isInvalidCode = matchingCode is null || matchingCode.ExpiresOnUtc < DateTime.UtcNow;
        if (isInvalidCode)
        {
            throw new UnauthorizedException("Invalid code or email");
        }
        
        unitOfWork.EmailVerificationTokenRepository.Delete(matchingCode);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        var tokens = await jwtProvider.GenerateTokens(user);
        
        if (user.RefreshToken == null)
        {
            var refreshToken = new RefreshToken(tokens.RefreshToken, jwtProvider.GetRefreshTokenExpirationMinutes(), user.Id);
           
            await unitOfWork.RefreshTokenRepository.CreateAsync(refreshToken, cancellationToken);
        }
        else
        {
            UpdateRefreshToken(
                user,
                tokens.RefreshToken, 
                jwtProvider.GetRefreshTokenExpirationMinutes());
        }
        return tokens;
    }
    
    private void UpdateRefreshToken(User user, string newToken, int expirationMinutes)
    {
        if (user.RefreshToken == null)
        {
            throw new InvalidOperationException("RefreshToken must be initialized before update.");
        }
        
        user.RefreshToken.Token = newToken;
        user.RefreshToken.CreatedDate = DateTime.UtcNow;
        user.RefreshToken.ExpiryDate = DateTime.UtcNow.AddMinutes(expirationMinutes);
        user.RefreshToken.IsRevoked = false;

        unitOfWork.RefreshTokenRepository.Update(user.RefreshToken);
    }
    
    private int GenerateCode(int digits = 6)
    {
        int min = (int)Math.Pow(10, digits - 1);
        int max = (int)Math.Pow(10, digits) - 1;
        return RandomNumberGenerator.GetInt32(min, max + 1);
    }
}