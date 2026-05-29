using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diplomski.Infrastruktura.Migrations
{
    /// <inheritdoc />
    public partial class UzrasneKategorijeTemplate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TemplateId",
                table: "UzrasneKategorije",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "UzrasneKategorijeTemplate",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Disciplina = table.Column<int>(type: "INTEGER", nullable: false),
                    Redosled = table.Column<int>(type: "INTEGER", nullable: false),
                    DozvoljeneKlase = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UzrasneKategorijeTemplate", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UzrasneKategorije_TemplateId",
                table: "UzrasneKategorije",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_UzrasneKategorijeTemplate_Naziv_Disciplina",
                table: "UzrasneKategorijeTemplate",
                columns: new[] { "Naziv", "Disciplina" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_UzrasneKategorije_UzrasneKategorijeTemplate_TemplateId",
                table: "UzrasneKategorije",
                column: "TemplateId",
                principalTable: "UzrasneKategorijeTemplate",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UzrasneKategorije_UzrasneKategorijeTemplate_TemplateId",
                table: "UzrasneKategorije");

            migrationBuilder.DropTable(
                name: "UzrasneKategorijeTemplate");

            migrationBuilder.DropIndex(
                name: "IX_UzrasneKategorije_TemplateId",
                table: "UzrasneKategorije");

            migrationBuilder.DropColumn(
                name: "TemplateId",
                table: "UzrasneKategorije");
        }
    }
}
