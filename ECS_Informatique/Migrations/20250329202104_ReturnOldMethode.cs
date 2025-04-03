using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECS_Informatique.Migrations
{
    /// <inheritdoc />
    public partial class ReturnOldMethode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CVContent",
                table: "DemandesLibre");

            migrationBuilder.DropColumn(
                name: "CVFileName",
                table: "DemandesLibre");

            migrationBuilder.DropColumn(
                name: "CVMimeType",
                table: "DemandesLibre");

            migrationBuilder.AddColumn<string>(
                name: "CVPath",
                table: "DemandesLibre",
                type: "varchar(500)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CVPath",
                table: "DemandesLibre");

            migrationBuilder.AddColumn<byte[]>(
                name: "CVContent",
                table: "DemandesLibre",
                type: "varbinary(MAX)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CVFileName",
                table: "DemandesLibre",
                type: "varchar(255)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CVMimeType",
                table: "DemandesLibre",
                type: "varchar(100)",
                nullable: true);
        }
    }
}
