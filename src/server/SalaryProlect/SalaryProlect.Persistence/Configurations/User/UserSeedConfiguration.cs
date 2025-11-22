using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalaryProlect.Persistence.Enums;

namespace SalaryProlect.Persistence.Configurations.User;

public class UserSeedConfiguration: IEntityTypeConfiguration<Entities.User>
{
    public void Configure(EntityTypeBuilder<Entities.User> builder)
    {
        builder.HasData(
            new Entities.User(
                Guid.Parse("AF6A1DD6-39BC-47EB-B302-B88585101CA6"),
                DateTime.Parse("2025-09-29T14:30:45.1234567Z"), 
                "admin1",
                "admin",
                "admin@gmail.com",
                "$2a$11$.ZpjD7Mqk3revBkgfw4v.eFTU3nSex2lZFlZXpIq15XQgOOEcQaLy",
                true
            )
        );
    }
}