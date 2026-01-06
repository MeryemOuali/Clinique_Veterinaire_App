using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clinique_VeterinaireApp.Migrations
{
    /// <inheritdoc />
    public partial class AddUserIdToProprietaire : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RendezVous_AspNetUsers_ReceptionnisteId",
                table: "RendezVous");

            migrationBuilder.AlterColumn<string>(
                name: "ReceptionnisteId",
                table: "RendezVous",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Proprietaires",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Proprietaires_UserId",
                table: "Proprietaires",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Proprietaires_AspNetUsers_UserId",
                table: "Proprietaires",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RendezVous_AspNetUsers_ReceptionnisteId",
                table: "RendezVous",
                column: "ReceptionnisteId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Proprietaires_AspNetUsers_UserId",
                table: "Proprietaires");

            migrationBuilder.DropForeignKey(
                name: "FK_RendezVous_AspNetUsers_ReceptionnisteId",
                table: "RendezVous");

            migrationBuilder.DropIndex(
                name: "IX_Proprietaires_UserId",
                table: "Proprietaires");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Proprietaires");

            migrationBuilder.AlterColumn<string>(
                name: "ReceptionnisteId",
                table: "RendezVous",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RendezVous_AspNetUsers_ReceptionnisteId",
                table: "RendezVous",
                column: "ReceptionnisteId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
