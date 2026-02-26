using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WTEFileUploader.Migrations
{
    /// <inheritdoc />
    public partial class AddBrandingToClientDomains : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add per-domain branding override columns to existing ClientDomains table.
            // The other tables already exist in the database (created before EF migrations were introduced).
            migrationBuilder.AddColumn<string>(
                name: "BrandingCompanyName",
                table: "ClientDomains",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BrandingLogoUrl",
                table: "ClientDomains",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BrandingLogoAlt",
                table: "ClientDomains",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BrandingSupportEmail",
                table: "ClientDomains",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BrandingPortalName",
                table: "ClientDomains",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "BrandingCompanyName",  table: "ClientDomains");
            migrationBuilder.DropColumn(name: "BrandingLogoUrl",      table: "ClientDomains");
            migrationBuilder.DropColumn(name: "BrandingLogoAlt",      table: "ClientDomains");
            migrationBuilder.DropColumn(name: "BrandingSupportEmail", table: "ClientDomains");
            migrationBuilder.DropColumn(name: "BrandingPortalName",   table: "ClientDomains");
        }
    }
}
