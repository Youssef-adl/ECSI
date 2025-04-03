using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECS_Informatique.Migrations
{
    /// <inheritdoc />
    public partial class DemandeLibreTableAdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DemandesLibre",
                columns: table => new
                {
                    Id_demandeLibre = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "varchar(255)", nullable: false),
                    Email = table.Column<string>(type: "varchar(255)", nullable: false),
                    Phone = table.Column<string>(type: "varchar(20)", nullable: false),
                    JobType = table.Column<string>(type: "varchar(10)", nullable: false),
                    Poste = table.Column<string>(type: "varchar(255)", nullable: false),
                    CVPath = table.Column<string>(type: "varchar(500)", nullable: false),
                    Message = table.Column<string>(type: "text", nullable: false),
                    Date_demande = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DemandesLibre", x => x.Id_demandeLibre);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DemandesLibre");
        }
    }
}
