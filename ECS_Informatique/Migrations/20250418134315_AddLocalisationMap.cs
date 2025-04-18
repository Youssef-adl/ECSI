using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECS_Informatique.Migrations
{
    /// <inheritdoc />
    public partial class AddLocalisationMap : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LocalisationMap",
                table: "ListesNoire",
                type: "varchar(200)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LocalisationMap",
                table: "ListesNoire");
        }
    }
}
