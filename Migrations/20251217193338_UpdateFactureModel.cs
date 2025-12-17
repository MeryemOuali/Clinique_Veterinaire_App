using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clinique_VeterinaireApp.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFactureModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DatePaiement",
                table: "Factures",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EstPaye",
                table: "Factures",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ModePaiement",
                table: "Factures",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DatePaiement",
                table: "Factures");

            migrationBuilder.DropColumn(
                name: "EstPaye",
                table: "Factures");

            migrationBuilder.DropColumn(
                name: "ModePaiement",
                table: "Factures");
        }
    }
}
