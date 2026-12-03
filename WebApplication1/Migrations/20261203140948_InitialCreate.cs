using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OrvosApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Betegek",
                columns: table => new
                {
                    TajSzam = table.Column<string>(type: "TEXT", nullable: false),
                    Nev = table.Column<string>(type: "TEXT", nullable: false),
                    Telefonszam = table.Column<string>(type: "TEXT", nullable: false),
                    SzuletesiDatum = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Lakcim = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Betegek", x => x.TajSzam);
                });

            migrationBuilder.CreateTable(
                name: "Vizsgalatok",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    BetegTajSzam = table.Column<string>(type: "TEXT", nullable: false),
                    Kategoria = table.Column<int>(type: "INTEGER", nullable: false),
                    Sulyossag = table.Column<int>(type: "INTEGER", nullable: false),
                    Statusz = table.Column<int>(type: "INTEGER", nullable: false),
                    Zarojelentes = table.Column<string>(type: "TEXT", nullable: true),
                    FelirtGyogyszerek = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vizsgalatok", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vizsgalatok_Betegek_BetegTajSzam",
                        column: x => x.BetegTajSzam,
                        principalTable: "Betegek",
                        principalColumn: "TajSzam",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Vizsgalatok_BetegTajSzam",
                table: "Vizsgalatok",
                column: "BetegTajSzam");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Vizsgalatok");

            migrationBuilder.DropTable(
                name: "Betegek");
        }
    }
}
