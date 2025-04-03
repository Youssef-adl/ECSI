using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECS_Informatique.Migrations
{
    /// <inheritdoc />
    public partial class OfferTableAdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Offers",
                columns: table => new
                {
                    Id_offer = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom_poste = table.Column<string>(type: "varchar(255)", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Diplome = table.Column<string>(type: "varchar(255)", nullable: false),
                    Langue = table.Column<string>(type: "varchar(255)", nullable: false),
                    Experience = table.Column<string>(type: "varchar(255)", nullable: false),
                    Competence = table.Column<string>(type: "text", nullable: false),
                    TypeContrat = table.Column<string>(type: "varchar(255)", nullable: false),
                    ModeTravail = table.Column<string>(type: "varchar(255)", nullable: false),
                    IsActive = table.Column<string>(type: "varchar(10)", nullable: false),
                    Date_Poste = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Offers", x => x.Id_offer);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Offers");
        }
    }
}
