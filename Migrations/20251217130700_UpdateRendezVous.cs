using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clinique_VeterinaireApp.Migrations
{
    /// <inheritdoc />
    public partial class UpdateRendezVous : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RendezVous_AspNetUsers_ReceptionnisteId",
                table: "RendezVous");

            migrationBuilder.AddColumn<string>(
                name: "Statut",
                table: "RendezVous",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VeterinaireId",
                table: "RendezVous",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_RendezVous_VeterinaireId",
                table: "RendezVous",
                column: "VeterinaireId");

            migrationBuilder.AddForeignKey(
                name: "FK_RendezVous_AspNetUsers_ReceptionnisteId",
                table: "RendezVous",
                column: "ReceptionnisteId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RendezVous_AspNetUsers_VeterinaireId",
                table: "RendezVous",
                column: "VeterinaireId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RendezVous_AspNetUsers_ReceptionnisteId",
                table: "RendezVous");

            migrationBuilder.DropForeignKey(
                name: "FK_RendezVous_AspNetUsers_VeterinaireId",
                table: "RendezVous");

            migrationBuilder.DropIndex(
                name: "IX_RendezVous_VeterinaireId",
                table: "RendezVous");

            migrationBuilder.DropColumn(
                name: "Statut",
                table: "RendezVous");

            migrationBuilder.DropColumn(
                name: "VeterinaireId",
                table: "RendezVous");

            migrationBuilder.AddForeignKey(
                name: "FK_RendezVous_AspNetUsers_ReceptionnisteId",
                table: "RendezVous",
                column: "ReceptionnisteId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
