using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddTeamKeuzes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Keuzes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naam = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Beschrijving = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Kosten = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Keuzes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TeamKeuzes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeamId = table.Column<int>(type: "int", nullable: false),
                    RondeId = table.Column<int>(type: "int", nullable: false),
                    KeuzeId = table.Column<int>(type: "int", nullable: false),
                    GemaaktOp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamKeuzes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeamKeuzes_Keuzes_KeuzeId",
                        column: x => x.KeuzeId,
                        principalTable: "Keuzes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeamKeuzes_Rondes_RondeId",
                        column: x => x.RondeId,
                        principalTable: "Rondes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeamKeuzes_Teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TeamKeuzes_KeuzeId",
                table: "TeamKeuzes",
                column: "KeuzeId");

            migrationBuilder.CreateIndex(
                name: "IX_TeamKeuzes_RondeId",
                table: "TeamKeuzes",
                column: "RondeId");

            migrationBuilder.CreateIndex(
                name: "IX_TeamKeuzes_TeamId",
                table: "TeamKeuzes",
                column: "TeamId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TeamKeuzes");

            migrationBuilder.DropTable(
                name: "Keuzes");
        }
    }
}
