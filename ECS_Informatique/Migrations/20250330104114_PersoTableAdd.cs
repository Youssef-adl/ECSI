using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECS_Informatique.Migrations
{
    /// <inheritdoc />
    public partial class PersoTableAdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "id_Competence",
                table: "Offers");

            migrationBuilder.CreateTable(
                name: "Personnelles",
                columns: table => new
                {
                    Id_perso = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom_complet = table.Column<string>(type: "varchar(255)", nullable: false),
                    Email = table.Column<string>(type: "varchar(255)", nullable: false),
                    Password = table.Column<string>(type: "varchar(255)", nullable: false),
                    Role = table.Column<string>(type: "varchar(255)", nullable: false),
                    IsActif = table.Column<string>(type: "varchar(255)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personnelles", x => x.Id_perso);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Personnelles");

            migrationBuilder.AddColumn<int>(
                name: "id_Competence",
                table: "Offers",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
