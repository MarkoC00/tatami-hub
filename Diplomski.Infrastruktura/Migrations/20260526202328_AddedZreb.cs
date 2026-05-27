using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diplomski.Infrastruktura.Migrations
{
    /// <inheritdoc />
    public partial class AddedZreb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DrawEntries");

            migrationBuilder.DropTable(
                name: "DrawCategories");

            migrationBuilder.DropTable(
                name: "Draws");

            migrationBuilder.AddColumn<string>(
                name: "AgeBracketsSpec",
                table: "Turniri",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WeightBucketCount",
                table: "Turniri",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Zreb",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TurnirId = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zreb", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Zreb_Turniri_TurnirId",
                        column: x => x.TurnirId,
                        principalTable: "Turniri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ZrebKategorija",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ZrebId = table.Column<int>(type: "INTEGER", nullable: false),
                    Naziv = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ZrebKategorija", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ZrebKategorija_Zreb_ZrebId",
                        column: x => x.ZrebId,
                        principalTable: "Zreb",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PrijaveZrebanja",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ZrebKategorijaId = table.Column<int>(type: "INTEGER", nullable: false),
                    TakmicarId = table.Column<int>(type: "INTEGER", nullable: false),
                    Pozicija = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrijaveZrebanja", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrijaveZrebanja_Takmicari_TakmicarId",
                        column: x => x.TakmicarId,
                        principalTable: "Takmicari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PrijaveZrebanja_ZrebKategorija_ZrebKategorijaId",
                        column: x => x.ZrebKategorijaId,
                        principalTable: "ZrebKategorija",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PrijaveZrebanja_TakmicarId",
                table: "PrijaveZrebanja",
                column: "TakmicarId");

            migrationBuilder.CreateIndex(
                name: "IX_PrijaveZrebanja_ZrebKategorijaId",
                table: "PrijaveZrebanja",
                column: "ZrebKategorijaId");

            migrationBuilder.CreateIndex(
                name: "IX_Zreb_TurnirId",
                table: "Zreb",
                column: "TurnirId");

            migrationBuilder.CreateIndex(
                name: "IX_ZrebKategorija_ZrebId",
                table: "ZrebKategorija",
                column: "ZrebId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrijaveZrebanja");

            migrationBuilder.DropTable(
                name: "ZrebKategorija");

            migrationBuilder.DropTable(
                name: "Zreb");

            migrationBuilder.DropColumn(
                name: "AgeBracketsSpec",
                table: "Turniri");

            migrationBuilder.DropColumn(
                name: "WeightBucketCount",
                table: "Turniri");

            migrationBuilder.CreateTable(
                name: "Draws",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TurnirId = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Draws", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Draws_Turniri_TurnirId",
                        column: x => x.TurnirId,
                        principalTable: "Turniri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DrawCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DrawId = table.Column<int>(type: "INTEGER", nullable: false),
                    Naziv = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DrawCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DrawCategories_Draws_DrawId",
                        column: x => x.DrawId,
                        principalTable: "Draws",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DrawEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DrawCategoryId = table.Column<int>(type: "INTEGER", nullable: false),
                    TakmicarId = table.Column<int>(type: "INTEGER", nullable: false),
                    Position = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DrawEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DrawEntries_DrawCategories_DrawCategoryId",
                        column: x => x.DrawCategoryId,
                        principalTable: "DrawCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DrawEntries_Takmicari_TakmicarId",
                        column: x => x.TakmicarId,
                        principalTable: "Takmicari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DrawCategories_DrawId",
                table: "DrawCategories",
                column: "DrawId");

            migrationBuilder.CreateIndex(
                name: "IX_DrawEntries_DrawCategoryId",
                table: "DrawEntries",
                column: "DrawCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_DrawEntries_TakmicarId",
                table: "DrawEntries",
                column: "TakmicarId");

            migrationBuilder.CreateIndex(
                name: "IX_Draws_TurnirId",
                table: "Draws",
                column: "TurnirId");
        }
    }
}
