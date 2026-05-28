using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diplomski.Infrastruktura.Migrations
{
    /// <inheritdoc />
    public partial class DodajMeceveZrebanja : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MeceviZrebanja",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ZrebKategorijaId = table.Column<int>(type: "INTEGER", nullable: false),
                    Noga = table.Column<int>(type: "INTEGER", nullable: true),
                    Runda = table.Column<int>(type: "INTEGER", nullable: false),
                    BrojMecaURundi = table.Column<int>(type: "INTEGER", nullable: false),
                    Takmicar1Id = table.Column<int>(type: "INTEGER", nullable: true),
                    Takmicar1JeBye = table.Column<bool>(type: "INTEGER", nullable: false),
                    Takmicar2Id = table.Column<int>(type: "INTEGER", nullable: true),
                    Takmicar2JeBye = table.Column<bool>(type: "INTEGER", nullable: false),
                    PobednikId = table.Column<int>(type: "INTEGER", nullable: true),
                    JeTreceMesto = table.Column<bool>(type: "INTEGER", nullable: false),
                    JeFinale = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeceviZrebanja", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeceviZrebanja_PrijaveZrebanja_PobednikId",
                        column: x => x.PobednikId,
                        principalTable: "PrijaveZrebanja",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_MeceviZrebanja_PrijaveZrebanja_Takmicar1Id",
                        column: x => x.Takmicar1Id,
                        principalTable: "PrijaveZrebanja",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_MeceviZrebanja_PrijaveZrebanja_Takmicar2Id",
                        column: x => x.Takmicar2Id,
                        principalTable: "PrijaveZrebanja",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_MeceviZrebanja_ZrebKategorija_ZrebKategorijaId",
                        column: x => x.ZrebKategorijaId,
                        principalTable: "ZrebKategorija",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Turniri",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DatumOdrzavanja", "DatumPocetkaPrijave", "DatumZavrsetkaPrijave" },
                values: new object[] { new DateTime(2026, 7, 12, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 4, 28, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 6, 7, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Turniri",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DatumOdrzavanja", "DatumPocetkaPrijave", "DatumZavrsetkaPrijave" },
                values: new object[] { new DateTime(2026, 7, 17, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 5, 8, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 6, 12, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.CreateIndex(
                name: "IX_MeceviZrebanja_PobednikId",
                table: "MeceviZrebanja",
                column: "PobednikId");

            migrationBuilder.CreateIndex(
                name: "IX_MeceviZrebanja_Takmicar1Id",
                table: "MeceviZrebanja",
                column: "Takmicar1Id");

            migrationBuilder.CreateIndex(
                name: "IX_MeceviZrebanja_Takmicar2Id",
                table: "MeceviZrebanja",
                column: "Takmicar2Id");

            migrationBuilder.CreateIndex(
                name: "IX_MeceviZrebanja_ZrebKategorijaId",
                table: "MeceviZrebanja",
                column: "ZrebKategorijaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MeceviZrebanja");

            migrationBuilder.UpdateData(
                table: "Turniri",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DatumOdrzavanja", "DatumPocetkaPrijave", "DatumZavrsetkaPrijave" },
                values: new object[] { new DateTime(2026, 7, 11, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 4, 27, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 6, 6, 0, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Turniri",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DatumOdrzavanja", "DatumPocetkaPrijave", "DatumZavrsetkaPrijave" },
                values: new object[] { new DateTime(2026, 7, 16, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 5, 7, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 6, 11, 0, 0, 0, 0, DateTimeKind.Local) });
        }
    }
}
