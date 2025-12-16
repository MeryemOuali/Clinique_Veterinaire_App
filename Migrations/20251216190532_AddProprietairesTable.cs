using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clinique_VeterinaireApp.Migrations
{
    /// <inheritdoc />
    public partial class AddProprietairesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Animals_Proprietaire_ProprietaireId",
                table: "Animals");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Proprietaire",
                table: "Proprietaire");

            migrationBuilder.RenameTable(
                name: "Proprietaire",
                newName: "Proprietaires");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Proprietaires",
                table: "Proprietaires",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Animals_Proprietaires_ProprietaireId",
                table: "Animals",
                column: "ProprietaireId",
                principalTable: "Proprietaires",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Animals_Proprietaires_ProprietaireId",
                table: "Animals");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Proprietaires",
                table: "Proprietaires");

            migrationBuilder.RenameTable(
                name: "Proprietaires",
                newName: "Proprietaire");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Proprietaire",
                table: "Proprietaire",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Animals_Proprietaire_ProprietaireId",
                table: "Animals",
                column: "ProprietaireId",
                principalTable: "Proprietaire",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
