using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WTEFileUploader.Migrations
{
    /// <inheritdoc />
    public partial class AddOperationalSettingsToClientDomains : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AllowedExtensions",
                table: "ClientDomains",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "ClientDomains",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "MaxFileSizeMb",
                table: "ClientDomains",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "ClientDomains",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NotificationEmail",
                table: "ClientDomains",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AllowedExtensions",
                table: "ClientDomains");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "ClientDomains");

            migrationBuilder.DropColumn(
                name: "MaxFileSizeMb",
                table: "ClientDomains");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "ClientDomains");

            migrationBuilder.DropColumn(
                name: "NotificationEmail",
                table: "ClientDomains");
        }
    }
}
