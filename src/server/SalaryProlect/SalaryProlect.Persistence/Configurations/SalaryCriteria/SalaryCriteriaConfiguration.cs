using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalaryProlect.Persistence.Entities;

namespace SalaryProlect.Persistence.Configurations.SalaryCriteria;

public class SalaryCriteriaConfiguration : IEntityTypeConfiguration<Entities.SalaryCriteria>
{
    public void Configure(EntityTypeBuilder<Entities.SalaryCriteria> builder)
    {
        builder.ToTable("SalaryCriteria");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Region)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.Function)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.MinSalary)
            .IsRequired()
            .HasColumnType("decimal(18,2)"); 

        builder.Property(s => s.MaxSalary)
            .IsRequired()
            .HasColumnType("decimal(18,2)"); 
    }
}