using Microsoft.AspNetCore.Authorization;
using SalaryProlect.Persistence.Enums;

namespace SalaryProlect.Application.Infrastructure.Authentication;

public sealed class HasPermissionAttribute : AuthorizeAttribute
{
    public HasPermissionAttribute(Permission permission)
        : base(policy: permission.ToString())
    {
    }
}