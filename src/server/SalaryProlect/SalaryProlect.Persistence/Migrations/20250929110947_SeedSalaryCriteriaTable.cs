using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SalaryProlect.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedSalaryCriteriaTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "SalaryCriteria",
                columns: new[] { "Id", "Function", "IsLead", "MaxSalary", "MinSalary", "Region" },
                values: new object[,]
                {
                    { new Guid("550e8400-e29b-41d4-a716-446655440000"), "CTO", true, 100000.00m, 45000.00m, "Boston" },
                    { new Guid("550e8400-e29b-41d4-a716-446655440001"), "CTO", true, 125000.00m, 65000.00m, "Denver" },
                    { new Guid("550e8400-e29b-41d4-a716-446655440002"), "CTO", true, 115000.00m, 60000.00m, "Los Angeles" },
                    { new Guid("550e8400-e29b-41d4-a716-446655440003"), "CTO", true, 200000.00m, 72000.00m, "New York" },
                    { new Guid("550e8400-e29b-41d4-a716-446655440010"), "Developer", false, 90000.00m, 35000.00m, "Boston" },
                    { new Guid("550e8400-e29b-41d4-a716-446655440011"), "Developer", false, 115000.00m, 55000.00m, "Denver" },
                    { new Guid("550e8400-e29b-41d4-a716-446655440012"), "Developer", false, 140000.00m, 50000.00m, "Los Angeles" },
                    { new Guid("550e8400-e29b-41d4-a716-446655440013"), "Developer", false, 190000.00m, 62000.00m, "New York" },
                    { new Guid("550e8400-e29b-41d4-a716-446655440020"), "Project Manager", true, 90000.00m, 30000.00m, "Boston" },
                    { new Guid("550e8400-e29b-41d4-a716-446655440021"), "Project Manager", true, 110000.00m, 50000.00m, "Denver" },
                    { new Guid("550e8400-e29b-41d4-a716-446655440022"), "Project Manager", true, 135000.00m, 45000.00m, "Los Angeles" },
                    { new Guid("550e8400-e29b-41d4-a716-446655440023"), "Project Manager", true, 185000.00m, 57000.00m, "New York" },
                    { new Guid("550e8400-e29b-41d4-a716-446655440030"), "Team lead", true, 95000.00m, 40000.00m, "Boston" },
                    { new Guid("550e8400-e29b-41d4-a716-446655440031"), "Team lead", true, 120000.00m, 60000.00m, "Denver" },
                    { new Guid("550e8400-e29b-41d4-a716-446655440032"), "Team lead", true, 145000.00m, 55000.00m, "Los Angeles" },
                    { new Guid("550e8400-e29b-41d4-a716-446655440033"), "Team lead", true, 195000.00m, 67000.00m, "New York" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SalaryCriteria",
                keyColumn: "Id",
                keyValue: new Guid("550e8400-e29b-41d4-a716-446655440000"));

            migrationBuilder.DeleteData(
                table: "SalaryCriteria",
                keyColumn: "Id",
                keyValue: new Guid("550e8400-e29b-41d4-a716-446655440001"));

            migrationBuilder.DeleteData(
                table: "SalaryCriteria",
                keyColumn: "Id",
                keyValue: new Guid("550e8400-e29b-41d4-a716-446655440002"));

            migrationBuilder.DeleteData(
                table: "SalaryCriteria",
                keyColumn: "Id",
                keyValue: new Guid("550e8400-e29b-41d4-a716-446655440003"));

            migrationBuilder.DeleteData(
                table: "SalaryCriteria",
                keyColumn: "Id",
                keyValue: new Guid("550e8400-e29b-41d4-a716-446655440010"));

            migrationBuilder.DeleteData(
                table: "SalaryCriteria",
                keyColumn: "Id",
                keyValue: new Guid("550e8400-e29b-41d4-a716-446655440011"));

            migrationBuilder.DeleteData(
                table: "SalaryCriteria",
                keyColumn: "Id",
                keyValue: new Guid("550e8400-e29b-41d4-a716-446655440012"));

            migrationBuilder.DeleteData(
                table: "SalaryCriteria",
                keyColumn: "Id",
                keyValue: new Guid("550e8400-e29b-41d4-a716-446655440013"));

            migrationBuilder.DeleteData(
                table: "SalaryCriteria",
                keyColumn: "Id",
                keyValue: new Guid("550e8400-e29b-41d4-a716-446655440020"));

            migrationBuilder.DeleteData(
                table: "SalaryCriteria",
                keyColumn: "Id",
                keyValue: new Guid("550e8400-e29b-41d4-a716-446655440021"));

            migrationBuilder.DeleteData(
                table: "SalaryCriteria",
                keyColumn: "Id",
                keyValue: new Guid("550e8400-e29b-41d4-a716-446655440022"));

            migrationBuilder.DeleteData(
                table: "SalaryCriteria",
                keyColumn: "Id",
                keyValue: new Guid("550e8400-e29b-41d4-a716-446655440023"));

            migrationBuilder.DeleteData(
                table: "SalaryCriteria",
                keyColumn: "Id",
                keyValue: new Guid("550e8400-e29b-41d4-a716-446655440030"));

            migrationBuilder.DeleteData(
                table: "SalaryCriteria",
                keyColumn: "Id",
                keyValue: new Guid("550e8400-e29b-41d4-a716-446655440031"));

            migrationBuilder.DeleteData(
                table: "SalaryCriteria",
                keyColumn: "Id",
                keyValue: new Guid("550e8400-e29b-41d4-a716-446655440032"));

            migrationBuilder.DeleteData(
                table: "SalaryCriteria",
                keyColumn: "Id",
                keyValue: new Guid("550e8400-e29b-41d4-a716-446655440033"));
        }
    }
}
