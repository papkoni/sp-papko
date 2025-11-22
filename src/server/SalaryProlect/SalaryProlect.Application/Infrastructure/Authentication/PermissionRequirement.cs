using Microsoft.AspNetCore.Authorization;

namespace SalaryProlect.Application.Infrastructure.Authentication;

public class PermissionRequirement: IAuthorizationRequirement
{
    public PermissionRequirement(string permission)
    {
        Permission = permission;
    }

    public string Permission { get; }
}
