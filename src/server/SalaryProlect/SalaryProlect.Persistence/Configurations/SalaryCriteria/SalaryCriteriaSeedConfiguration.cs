using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SalaryProlect.Persistence.Configurations.SalaryCriteria;

public class SalaryCriteriaSeedConfiguration : IEntityTypeConfiguration<Entities.SalaryCriteria>
{
    public void Configure(EntityTypeBuilder<Entities.SalaryCriteria> builder)
    {
        builder.HasData(
            new Entities.SalaryCriteria(
                id: Guid.Parse("550E8400-E29B-41D4-A716-446655440000"),
                region: "Boston",
                function: "CTO",
                isLead: true,
                minSalary: 45000.00m,
                maxSalary: 100000.00m
            ),
            new Entities.SalaryCriteria(
                id: Guid.Parse("550E8400-E29B-41D4-A716-446655440001"),
                region: "Denver",
                function: "CTO",
                isLead: true,
                minSalary: 65000.00m,
                maxSalary: 125000.00m
            ),
            new Entities.SalaryCriteria(
                id: Guid.Parse("550E8400-E29B-41D4-A716-446655440002"),
                region: "Los Angeles",
                function: "CTO",
                isLead: true,
                minSalary: 60000.00m,
                maxSalary: 115000.00m
            ),
            new Entities.SalaryCriteria(
                id: Guid.Parse("550E8400-E29B-41D4-A716-446655440003"),
                region: "New York",
                function: "CTO",
                isLead: true,
                minSalary: 72000.00m,
                maxSalary: 200000.00m
            ),
            new Entities.SalaryCriteria(
                id: Guid.Parse("550E8400-E29B-41D4-A716-446655440010"),
                region: "Boston",
                function: "Developer",
                isLead: false,
                minSalary: 35000.00m,
                maxSalary: 90000.00m
            ),
            new Entities.SalaryCriteria(
                id: Guid.Parse("550E8400-E29B-41D4-A716-446655440011"),
                region: "Denver",
                function: "Developer",
                isLead: false,
                minSalary: 55000.00m,
                maxSalary: 115000.00m
            ),
            new Entities.SalaryCriteria(
                id: Guid.Parse("550E8400-E29B-41D4-A716-446655440012"),
                region: "Los Angeles",
                function: "Developer",
                isLead: false,
                minSalary: 50000.00m,
                maxSalary: 140000.00m
            ),
            new Entities.SalaryCriteria(
                id: Guid.Parse("550E8400-E29B-41D4-A716-446655440013"),
                region: "New York",
                function: "Developer",
                isLead: false,
                minSalary: 62000.00m,
                maxSalary: 190000.00m
            ),
            new Entities.SalaryCriteria(
                id: Guid.Parse("550E8400-E29B-41D4-A716-446655440020"),
                region: "Boston",
                function: "Project Manager",
                isLead: true,
                minSalary: 30000.00m,
                maxSalary: 90000.00m
            ),
            new Entities.SalaryCriteria(
                id: Guid.Parse("550E8400-E29B-41D4-A716-446655440021"),
                region: "Denver",
                function: "Project Manager",
                isLead: true,
                minSalary: 50000.00m,
                maxSalary: 110000.00m
            ),
            new Entities.SalaryCriteria(
                id: Guid.Parse("550E8400-E29B-41D4-A716-446655440022"),
                region: "Los Angeles",
                function: "Project Manager",
                isLead: true,
                minSalary: 45000.00m,
                maxSalary: 135000.00m
            ),
            new Entities.SalaryCriteria(
                id: Guid.Parse("550E8400-E29B-41D4-A716-446655440023"),
                region: "New York",
                function: "Project Manager",
                isLead: true,
                minSalary: 57000.00m,
                maxSalary: 185000.00m
            ),
            new Entities.SalaryCriteria(
                id: Guid.Parse("550E8400-E29B-41D4-A716-446655440030"),
                region: "Boston",
                function: "Team lead",
                isLead: true,
                minSalary: 40000.00m,
                maxSalary: 95000.00m
            ),
            new Entities.SalaryCriteria(
                id: Guid.Parse("550E8400-E29B-41D4-A716-446655440031"),
                region: "Denver",
                function: "Team lead",
                isLead: true,
                minSalary: 60000.00m,
                maxSalary: 120000.00m
            ),
            new Entities.SalaryCriteria(
                id: Guid.Parse("550E8400-E29B-41D4-A716-446655440032"),
                region: "Los Angeles",
                function: "Team lead",
                isLead: true,
                minSalary: 55000.00m,
                maxSalary: 145000.00m
            ),
            new Entities.SalaryCriteria(
                id: Guid.Parse("550E8400-E29B-41D4-A716-446655440033"),
                
                region: "New York",
                function: "Team lead",
                isLead: true,
                minSalary: 67000.00m,
                maxSalary: 195000.00m
            )
        );
    }
}