using SalaryProlect.Persistence.Entities;
using SalaryProlect.Persistence.Enums;

namespace SalaryProlect.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserConfiguration : IEntityTypeConfiguration<Entities.User>
{
    public void Configure(EntityTypeBuilder<Entities.User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(u => u.Status)
            .IsRequired();

        builder.Property(u => u.CreatedAt)
            .IsRequired()
            .HasConversion(
                v => v.ToUniversalTime(),
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
        
        builder.HasMany(u => u.ActionLogs)
            .WithOne(a => a.User)
            .HasForeignKey(a => a.UserId);
        
        builder.HasMany(u => u.Roles)
            .WithMany()
            .UsingEntity<Entities.RoleUser>();
        
        builder.HasOne(u => u.RefreshToken)
            .WithOne(r => r.User)
            .IsRequired(false)
            .HasForeignKey<RefreshToken>(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
