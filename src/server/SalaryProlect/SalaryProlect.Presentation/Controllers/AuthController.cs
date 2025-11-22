using System.ComponentModel;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SalaryProlect.Application.Abstractions.Services;
using SalaryProlect.Application.DTOs.Auth;
using Swashbuckle.AspNetCore.Annotations;

namespace SalaryProlect.Presentation.Controllers;

[ApiController]
[Route("api/auth")]
[SwaggerTag("Endpoints for user authentication and authorization.")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    [SwaggerOperation(
        Summary = "User Login",
        Description =
            "Authenticates a user with their email and password. Returns an access token in the response body and sets a refresh token in an HTTP-only 'secretCookie'.")]
    [SwaggerResponse(200, "Login successful. Access token is returned.",
        typeof(LoginResponseDto))] 
    [SwaggerResponse(401, "Authentication failed due to an invalid password (handles `UnauthorizedException`).")]
    [SwaggerResponse(404, "User with the specified email was not found (handles `NotFoundException`).")]
    [SwaggerResponse(500, "An unexpected internal server error occurred.")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto loginDto, CancellationToken cancellationToken)
    {
        var tokens = await authService.LoginAsync(loginDto, cancellationToken);

        HttpContext.Response.Cookies.Append("secretCookie", tokens.RefreshToken);

        return Ok(new LoginResponseDto(tokens.AccessToken));
    }

    [HttpPost("refresh")]
    [SwaggerOperation(
        Summary = "Refresh Access Token",
        Description =
            "Generates a new access and refresh token pair. This endpoint reads the refresh token from the 'secretCookie', validates it, and returns a new access token while refreshing the cookie.")]
    [SwaggerResponse(200, "Tokens refreshed successfully. A new access token is returned.", typeof(LoginResponseDto))]
    [SwaggerResponse(401,
        "The refresh token is missing, invalid, expired, or revoked (handles `InvalidTokenException`).")]
    [SwaggerResponse(404, "The user associated with the refresh token was not found (handles `NotFoundException`).")]
    [SwaggerResponse(500, "An unexpected internal server error occurred.")]
    public async Task<ActionResult<string>> RefreshTokens(CancellationToken cancellationToken)
    {
        var refreshToken = Request.Cookies["secretCookie"];

        var tokens = await authService.RefreshTokens(refreshToken, cancellationToken);

        Response.Cookies.Append("secretCookie", tokens.RefreshToken);

        return Ok(new LoginResponseDto(tokens.AccessToken));
    }

    [HttpPost("logout")]
    [SwaggerOperation(
        Summary = "User Logout",
        Description =
            "Logs the user out by revoking their current refresh token and deleting the 'secretCookie'. Requires a valid access token for authorization.")]
    [SwaggerResponse(204, "Logout successful. The refresh token has been revoked.")]
    [SwaggerResponse(401, "The user is not authenticated (missing or invalid access token).")]
    [SwaggerResponse(404, "The user to be logged out was not found (handles `NotFoundException`).")]
    [SwaggerResponse(500, "An unexpected internal server error occurred.")]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        Response.Cookies.Delete("secretCookie");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (userIdClaim != null)
        {
            await authService.RevokeToken(Guid.Parse(userIdClaim), cancellationToken);
        }

        return NoContent();
    }

    [HttpPost("forgot-password")]
    [SwaggerOperation(
        Summary = "Initiate Password Reset",
        Description =
            "Sends a verification code to the user's email if the account exists. This endpoint always returns a success status to prevent email enumeration attacks.")]
    [SwaggerResponse(204, "The request has been processed. If the email exists, a code has been sent.")]
    [SwaggerResponse(500, "An unexpected internal server error occurred (e.g., email service failure).")]
    public async Task<IActionResult> LoginWithForgotPassword(
        [FromBody] LoginWithForgotPasswordRequestDto loginWithForgotPasswordRequestDto,
        CancellationToken cancellationToken)
    {
        await authService.LoginWithForgotPasswordAsync(loginWithForgotPasswordRequestDto.Email, cancellationToken);

        return NoContent();
    }

    [HttpPost("verify-email")]
    [SwaggerOperation(
        Summary = "Verify Password Reset Code",
        Description =
            "Verifies the code sent to the user's email. If the code is valid and not expired, it logs the user in by returning a new set of tokens.")]
    [SwaggerResponse(200, "Email verification successful. New access and refresh tokens are provided.", typeof(object))]
    [SwaggerResponse(401,
        "The provided verification code is invalid or has expired (handles `InvalidTokenException`).")]
    [SwaggerResponse(404, "The user associated with the email was not found (handles `NotFoundException`).")]
    [SwaggerResponse(500, "An unexpected internal server error occurred.")]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailRequestDto verifyEmailRequestDto,
        CancellationToken cancellationToken)
    {
        var tokens = await authService.VerifyEmailAsync(verifyEmailRequestDto, cancellationToken);

        Response.Cookies.Append("secretCookie", tokens.RefreshToken);

        return Ok(new { tokens.AccessToken });
    }
}