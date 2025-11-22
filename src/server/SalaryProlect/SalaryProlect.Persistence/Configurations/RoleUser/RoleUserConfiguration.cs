using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SalaryProlect.Persistence.Configurations.RoleUser;

public class RoleUserConfiguration : IEntityTypeConfiguration<Entities.RoleUser>
{
    public void Configure(EntityTypeBuilder<Entities.RoleUser> builder)
    {
        builder.ToTable("RoleUser");
        builder.HasKey(ru => new { ru.RoleId, ru.UserId });
        builder.HasOne(ru => ru.Role)
            .WithMany(r => r.RoleUsers)
            .HasForeignKey(ru => ru.RoleId);
        builder.HasOne(ru => ru.User)
            .WithMany(u => u.RoleUsers)
            .HasForeignKey(ru => ru.UserId);
    }
}
