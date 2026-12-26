using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovaCore.Accounts.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAccountAuthVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "auth_version",
                table: "accounts",
                type: "integer",
                nullable: false,
                defaultValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "auth_version",
                table: "accounts");
        }
    }
}
