using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diplomski.Infrastruktura.Migrations
{
    /// <inheritdoc />
    public partial class DodavanjeKorisnikaIStatusaTurnira : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PodnosilacKlubId",
                table: "Turniri",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Turniri",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Korisnici",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KorisnikIme = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    LozinkaHash = table.Column<string>(type: "TEXT", nullable: false),
                    Uloga = table.Column<int>(type: "INTEGER", nullable: false),
                    KlubId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Korisnici", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Korisnici_Klubovi_KlubId",
                        column: x => x.KlubId,
                        principalTable: "Klubovi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.UpdateData(
                table: "Turniri",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "PodnosilacKlubId", "Status" },
                values: new object[] { null, 1 });

            migrationBuilder.UpdateData(
                table: "Turniri",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "PodnosilacKlubId", "Status" },
                values: new object[] { null, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_Korisnici_KlubId",
                table: "Korisnici",
                column: "KlubId");

            migrationBuilder.CreateIndex(
                name: "IX_Korisnici_KorisnikIme",
                table: "Korisnici",
                column: "KorisnikIme",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Korisnici");

            migrationBuilder.DropColumn(
                name: "PodnosilacKlubId",
                table: "Turniri");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Turniri");
        }
    }
}
