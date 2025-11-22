using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalaryProlect.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedUserTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FirstName", "LastName", "PasswordHash", "Role", "Status" },
                values: new object[] { new Guid("af6a1dd6-39bc-47eb-b302-b88585101ca6"), new DateTime(2025, 9, 29, 14, 30, 45, 123, DateTimeKind.Utc).AddTicks(4567), "admin@gmail.com", "admin", "admin", "$2a$11$.ZpjD7Mqk3revBkgfw4v.eFTU3nSex2lZFlZXpIq15XQgOOEcQaLy", "Admin", true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("af6a1dd6-39bc-47eb-b302-b88585101ca6"));
        }
    }
}
