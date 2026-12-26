using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovaCore.Accounts.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleAppId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_roles_code",
                table: "roles");

            migrationBuilder.AddColumn<Guid>(
                name: "app_id",
                table: "roles",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_roles_app_id_code",
                table: "roles",
                columns: new[] { "app_id", "code" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_roles_app_id_code",
                table: "roles");

            migrationBuilder.DropColumn(
                name: "app_id",
                table: "roles");

            migrationBuilder.CreateIndex(
                name: "ix_roles_code",
                table: "roles",
                column: "code",
                unique: true);
        }
    }
}
