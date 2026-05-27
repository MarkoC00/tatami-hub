using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diplomski.Infrastruktura.Migrations
{
    /// <inheritdoc />
    public partial class SksKategorijskiSistem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AgeBracketsSpec",
                table: "Turniri");

            migrationBuilder.DropColumn(
                name: "WeightBucketCount",
                table: "Turniri");

            migrationBuilder.AddColumn<int>(
                name: "TipTakmicenja",
                table: "Turniri",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SezonaId",
                table: "Turniri",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Sezone",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Aktivna = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sezone", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UzrasneKategorije",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SezonaId = table.Column<int>(type: "INTEGER", nullable: false),
                    Naziv = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Disciplina = table.Column<int>(type: "INTEGER", nullable: false),
                    GodisteMin = table.Column<int>(type: "INTEGER", nullable: true),
                    GodisteMax = table.Column<int>(type: "INTEGER", nullable: true),
                    Redosled = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UzrasneKategorije", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UzrasneKategorije_Sezone_SezonaId",
                        column: x => x.SezonaId,
                        principalTable: "Sezone",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KataKategorije",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SezonaId = table.Column<int>(type: "INTEGER", nullable: false),
                    UzrasnaKategorijaId = table.Column<int>(type: "INTEGER", nullable: false),
                    TipTakmicenja = table.Column<int>(type: "INTEGER", nullable: false),
                    Apsolutno = table.Column<bool>(type: "INTEGER", nullable: false),
                    Ekipno = table.Column<bool>(type: "INTEGER", nullable: false),
                    Oznaka = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Redosled = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KataKategorije", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KataKategorije_Sezone_SezonaId",
                        column: x => x.SezonaId,
                        principalTable: "Sezone",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KataKategorije_UzrasneKategorije_UzrasnaKategorijaId",
                        column: x => x.UzrasnaKategorijaId,
                        principalTable: "UzrasneKategorije",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TezinskeKategorije",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SezonaId = table.Column<int>(type: "INTEGER", nullable: false),
                    UzrasnaKategorijaId = table.Column<int>(type: "INTEGER", nullable: false),
                    Pol = table.Column<int>(type: "INTEGER", nullable: false),
                    TipTakmicenja = table.Column<int>(type: "INTEGER", nullable: false),
                    Klasa = table.Column<int>(type: "INTEGER", nullable: true),
                    Oznaka = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    GranicaDo = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: true),
                    Redosled = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TezinskeKategorije", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TezinskeKategorije_Sezone_SezonaId",
                        column: x => x.SezonaId,
                        principalTable: "Sezone",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TezinskeKategorije_UzrasneKategorije_UzrasnaKategorijaId",
                        column: x => x.UzrasnaKategorijaId,
                        principalTable: "UzrasneKategorije",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KataKategorijaKlase",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KataKategorijaId = table.Column<int>(type: "INTEGER", nullable: false),
                    Klasa = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KataKategorijaKlase", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KataKategorijaKlase_KataKategorije_KataKategorijaId",
                        column: x => x.KataKategorijaId,
                        principalTable: "KataKategorije",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Turniri_SezonaId",
                table: "Turniri",
                column: "SezonaId");

            migrationBuilder.CreateIndex(
                name: "IX_KataKategorijaKlase_KataKategorijaId",
                table: "KataKategorijaKlase",
                column: "KataKategorijaId");

            migrationBuilder.CreateIndex(
                name: "IX_KataKategorije_SezonaId",
                table: "KataKategorije",
                column: "SezonaId");

            migrationBuilder.CreateIndex(
                name: "IX_KataKategorije_UzrasnaKategorijaId",
                table: "KataKategorije",
                column: "UzrasnaKategorijaId");

            migrationBuilder.CreateIndex(
                name: "IX_TezinskeKategorije_SezonaId",
                table: "TezinskeKategorije",
                column: "SezonaId");

            migrationBuilder.CreateIndex(
                name: "IX_TezinskeKategorije_UzrasnaKategorijaId",
                table: "TezinskeKategorije",
                column: "UzrasnaKategorijaId");

            migrationBuilder.CreateIndex(
                name: "IX_UzrasneKategorije_SezonaId",
                table: "UzrasneKategorije",
                column: "SezonaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Turniri_Sezone_SezonaId",
                table: "Turniri",
                column: "SezonaId",
                principalTable: "Sezone",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Turniri_Sezone_SezonaId",
                table: "Turniri");

            migrationBuilder.DropTable(
                name: "KataKategorijaKlase");

            migrationBuilder.DropTable(
                name: "TezinskeKategorije");

            migrationBuilder.DropTable(
                name: "KataKategorije");

            migrationBuilder.DropTable(
                name: "UzrasneKategorije");

            migrationBuilder.DropTable(
                name: "Sezone");

            migrationBuilder.DropIndex(
                name: "IX_Turniri_SezonaId",
                table: "Turniri");

            migrationBuilder.DropColumn(
                name: "SezonaId",
                table: "Turniri");

            migrationBuilder.DropColumn(
                name: "TipTakmicenja",
                table: "Turniri");

            migrationBuilder.AddColumn<int>(
                name: "WeightBucketCount",
                table: "Turniri",
                type: "INTEGER",
                nullable: false,
                defaultValue: 5);

            migrationBuilder.AddColumn<string>(
                name: "AgeBracketsSpec",
                table: "Turniri",
                type: "TEXT",
                nullable: true);
        }
    }
}
