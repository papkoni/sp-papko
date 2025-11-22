using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Persistence.Configurations.RoleUser;

public class RoleUserSeedConfiguration : IEntityTypeConfiguration<Entities.RoleUser>
{
    public void Configure(EntityTypeBuilder<Entities.RoleUser> builder)
    {
        builder.HasData(
            new Entities.RoleUser( 
                Role.Admin.Id, 
                Guid.Parse("AF6A1DD6-39BC-47EB-B302-B88585101CA6"))
        );
    }
}
