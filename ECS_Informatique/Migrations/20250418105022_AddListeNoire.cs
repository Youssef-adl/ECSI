using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECS_Informatique.Migrations
{
    /// <inheritdoc />
    public partial class AddListeNoire : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ListesNoire",
                columns: table => new
                {
                    IdListeNoire = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IpAddress = table.Column<string>(type: "varchar(50)", nullable: false),
                    Raison = table.Column<string>(type: "varchar(255)", nullable: false),
                    EmailTente = table.Column<string>(type: "varchar(255)", nullable: true),
                    DateBan = table.Column<DateTime>(type: "datetime", nullable: false),
                    DateExpirationBan = table.Column<DateTime>(type: "datetime", nullable: true),
                    TypeAttaque = table.Column<string>(type: "varchar(200)", nullable: false),
                    NombreTentatives = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListesNoire", x => x.IdListeNoire);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ListesNoire");
        }
    }
}
