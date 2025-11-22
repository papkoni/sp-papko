using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalaryProlect.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUserTableForSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("af6a1dd6-39bc-47eb-b302-b88585101ca6"),
                column: "FirstName",
                value: "admin1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("af6a1dd6-39bc-47eb-b302-b88585101ca6"),
                column: "FirstName",
                value: "admin");
        }
    }
}
