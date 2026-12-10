using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class GameTeamLimits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaxAantalTeams",
                table: "Games",
                type: "int",
                nullable: false,
                defaultValue: 2147483647);

            migrationBuilder.AddColumn<int>(
                name: "MaxTeamgrootte",
                table: "Games",
                type: "int",
                nullable: false,
                defaultValue: 2147483647);

            migrationBuilder.CreateIndex(
                name: "IX_Teams_game",
                table: "Teams",
                column: "game");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Teams_game",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "MaxAantalTeams",
                table: "Games");

            migrationBuilder.DropColumn(
                name: "MaxTeamgrootte",
                table: "Games");
        }
    }
}
