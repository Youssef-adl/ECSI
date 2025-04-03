using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECS_Informatique.Migrations
{
    /// <inheritdoc />
    public partial class TextareaMultipeLigne : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Message",
                table: "Contacts",
                type: "varchar(5000)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)");

            migrationBuilder.CreateIndex(
                name: "IX_DemandesEmplois_Id_offer",
                table: "DemandesEmplois",
                column: "Id_offer");

            migrationBuilder.AddForeignKey(
                name: "FK_DemandesEmplois_Offers_Id_offer",
                table: "DemandesEmplois",
                column: "Id_offer",
                principalTable: "Offers",
                principalColumn: "Id_offer",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DemandesEmplois_Offers_Id_offer",
                table: "DemandesEmplois");

            migrationBuilder.DropIndex(
                name: "IX_DemandesEmplois_Id_offer",
                table: "DemandesEmplois");

            migrationBuilder.AlterColumn<string>(
                name: "Message",
                table: "Contacts",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(5000)");
        }
    }
}
