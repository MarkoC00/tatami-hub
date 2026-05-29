using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diplomski.Infrastruktura.Migrations
{
    /// <inheritdoc />
    public partial class Ekipe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Ekipe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    KlubId = table.Column<int>(type: "INTEGER", nullable: false),
                    TurnirId = table.Column<int>(type: "INTEGER", nullable: false),
                    TipPrijave = table.Column<int>(type: "INTEGER", nullable: false),
                    Pol = table.Column<int>(type: "INTEGER", nullable: false),
                    UzrasnaKategorijaId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ekipe", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ekipe_Klubovi_KlubId",
                        column: x => x.KlubId,
                        principalTable: "Klubovi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Ekipe_Turniri_TurnirId",
                        column: x => x.TurnirId,
                        principalTable: "Turniri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Ekipe_UzrasneKategorije_UzrasnaKategorijaId",
                        column: x => x.UzrasnaKategorijaId,
                        principalTable: "UzrasneKategorije",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EkipaTakmicari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EkipaId = table.Column<int>(type: "INTEGER", nullable: false),
                    TakmicarId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EkipaTakmicari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EkipaTakmicari_Ekipe_EkipaId",
                        column: x => x.EkipaId,
                        principalTable: "Ekipe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EkipaTakmicari_Takmicari_TakmicarId",
                        column: x => x.TakmicarId,
                        principalTable: "Takmicari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EkipaTakmicari_EkipaId_TakmicarId",
                table: "EkipaTakmicari",
                columns: new[] { "EkipaId", "TakmicarId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EkipaTakmicari_TakmicarId",
                table: "EkipaTakmicari",
                column: "TakmicarId");

            migrationBuilder.CreateIndex(
                name: "IX_Ekipe_KlubId",
                table: "Ekipe",
                column: "KlubId");

            migrationBuilder.CreateIndex(
                name: "IX_Ekipe_TurnirId",
                table: "Ekipe",
                column: "TurnirId");

            migrationBuilder.CreateIndex(
                name: "IX_Ekipe_UzrasnaKategorijaId",
                table: "Ekipe",
                column: "UzrasnaKategorijaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EkipaTakmicari");

            migrationBuilder.DropTable(
                name: "Ekipe");
        }
    }
}
