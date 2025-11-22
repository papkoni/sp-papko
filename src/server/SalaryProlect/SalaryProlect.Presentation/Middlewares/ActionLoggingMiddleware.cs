using System.Security.Claims;
using Microsoft.AspNetCore.Http.Extensions;
using SalaryProlect.Application.Abstractions.Services;
using SalaryProlect.Application.Exceptions;

namespace SalaryProlect.Presentation.Middlewares;

public class ActionLoggingMiddleware(
    RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, IActionLogService actionLogService)
    {
        if (context.Request.Path.StartsWithSegments("/api/auth", StringComparison.OrdinalIgnoreCase))
        {
            await next(context);
            return;
        }
        
        var userId = GetUserIdFromClaims(context.User);
        if (userId == null)
        {
            throw new ForbiddenException("You are not logged in");
        }

        await LogActionAsync(
            userId.Value,
            context.Request.GetDisplayUrl(),
            actionLogService, 
            default);
        await next(context);
    }

    private Guid? GetUserIdFromClaims(ClaimsPrincipal user)
    {
        if (user?.Identity?.IsAuthenticated == true)
        {
            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId))
            {
                return userId;
            }
        }
        return null;
    }

    private async Task LogActionAsync(Guid userId, string url, IActionLogService actionLogService, CancellationToken cancellationToken)
    {
        await actionLogService.CreateActionLogAsync(userId, url, cancellationToken);
    }
}