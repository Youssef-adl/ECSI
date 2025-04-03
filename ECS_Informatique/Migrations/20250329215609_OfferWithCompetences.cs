using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECS_Informatique.Migrations
{
    /// <inheritdoc />
    public partial class OfferWithCompetences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Competence",
                table: "Offers");

            migrationBuilder.AddColumn<int>(
                name: "id_Competence",
                table: "Offers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Competences",
                columns: table => new
                {
                    Id_Competence = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_offer = table.Column<int>(type: "int", nullable: false),
                    Competencee = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Competences", x => x.Id_Competence);
                });

            migrationBuilder.CreateTable(
                name: "DemandesEmplois",
                columns: table => new
                {
                    Id_demandeOffer = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_offer = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "varchar(255)", nullable: false),
                    Email = table.Column<string>(type: "varchar(255)", nullable: false),
                    Phone = table.Column<string>(type: "varchar(20)", nullable: false),
                    CVPath = table.Column<string>(type: "varchar(500)", nullable: true),
                    Message = table.Column<string>(type: "text", nullable: false),
                    Date_demande = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DemandesEmplois", x => x.Id_demandeOffer);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Competences");

            migrationBuilder.DropTable(
                name: "DemandesEmplois");

            migrationBuilder.DropColumn(
                name: "id_Competence",
                table: "Offers");

            migrationBuilder.AddColumn<string>(
                name: "Competence",
                table: "Offers",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
