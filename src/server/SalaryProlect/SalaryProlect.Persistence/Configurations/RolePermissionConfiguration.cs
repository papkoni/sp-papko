using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Persistence.Configurations;

public sealed class RolePermissionConfiguration
    : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        builder.HasKey(x => new { x.RoleId, x.PermissionId });

        builder.HasData(
            Create(Role.User, Enums.Permission.SalaryCalculate),
            Create(Role.User, Enums.Permission.SalaryGenerateReport),
            Create(Role.Admin, Enums.Permission.SalaryCalculate),
            Create(Role.Admin, Enums.Permission.SalaryGenerateReport),
            Create(Role.Admin, Enums.Permission.UserCreate),
            Create(Role.Admin, Enums.Permission.UserDelete),
            Create(Role.Admin, Enums.Permission.UserUpdate),
            Create(Role.Admin, Enums.Permission.UserReadAll),
            Create(Role.Admin, Enums.Permission.UserRead)
            );
    }

    private static RolePermission Create(
        Role role, Enums.Permission permission)
    {
        return new RolePermission
        {
            RoleId = role.Id,
            PermissionId = (int)permission
        };
    }
}