using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diplomski.Infrastruktura.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Klubovi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Grad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Drzava = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Adresa = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    PostanskiBroj = table.Column<int>(type: "INTEGER", nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    BrojTelefona = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Trener = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Klubovi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Takmicari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KlubId = table.Column<int>(type: "INTEGER", nullable: false),
                    Ime = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Prezime = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    DatumRodjenja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Pol = table.Column<int>(type: "INTEGER", nullable: false),
                    Tezina = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    Pojas = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Takmicari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Takmicari_Klubovi_KlubId",
                        column: x => x.KlubId,
                        principalTable: "Klubovi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Turniri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Opis = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Grad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Drzava = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Adresa = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    MestoOdrzavanja = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DatumPocetkaPrijave = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DatumZavrsetkaPrijave = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DatumOdrzavanja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DuzinaTrajanja = table.Column<int>(type: "INTEGER", nullable: false),
                    Organizator = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    OrganizatorKlub = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    KontaktTelefon = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Kontenzacija = table.Column<int>(type: "INTEGER", nullable: true),
                    TipPrijave = table.Column<int>(type: "INTEGER", nullable: false),
                    KlubId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Turniri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Turniri_Klubovi_KlubId",
                        column: x => x.KlubId,
                        principalTable: "Klubovi",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TurnirTakmicari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TurnirId = table.Column<int>(type: "INTEGER", nullable: false),
                    TakmicarId = table.Column<int>(type: "INTEGER", nullable: false),
                    TipPrijave = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TurnirTakmicari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TurnirTakmicari_Takmicari_TakmicarId",
                        column: x => x.TakmicarId,
                        principalTable: "Takmicari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TurnirTakmicari_Turniri_TurnirId",
                        column: x => x.TurnirId,
                        principalTable: "Turniri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Takmicari_KlubId",
                table: "Takmicari",
                column: "KlubId");

            migrationBuilder.CreateIndex(
                name: "IX_Turniri_KlubId",
                table: "Turniri",
                column: "KlubId");

            migrationBuilder.CreateIndex(
                name: "IX_TurnirTakmicari_TakmicarId",
                table: "TurnirTakmicari",
                column: "TakmicarId");

            migrationBuilder.CreateIndex(
                name: "IX_TurnirTakmicari_TurnirId",
                table: "TurnirTakmicari",
                column: "TurnirId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TurnirTakmicari");

            migrationBuilder.DropTable(
                name: "Takmicari");

            migrationBuilder.DropTable(
                name: "Turniri");

            migrationBuilder.DropTable(
                name: "Klubovi");
        }
    }
}
