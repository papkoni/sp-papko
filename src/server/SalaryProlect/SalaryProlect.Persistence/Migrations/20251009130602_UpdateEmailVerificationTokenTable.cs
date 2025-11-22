using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalaryProlect.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateEmailVerificationTokenTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CodeHash",
                table: "EmailVerificationTokens",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CodeHash",
                table: "EmailVerificationTokens");
        }
    }
}
