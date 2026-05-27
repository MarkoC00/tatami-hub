using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diplomski.Infrastruktura.Migrations
{
    /// <inheritdoc />
    public partial class DodajKontenzacijuPoKategoriji : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Kontenzacija",
                table: "Turniri");

            migrationBuilder.AddColumn<int>(
                name: "KontenzacijaEkipne",
                table: "Turniri",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "KontenzacijaPojedinacne",
                table: "Turniri",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Valuta",
                table: "Turniri",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Turniri",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KontenzacijaEkipne", "KontenzacijaPojedinacne", "Valuta" },
                values: new object[] { 800, 500, 0 });

            migrationBuilder.UpdateData(
                table: "Turniri",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "KontenzacijaEkipne", "KontenzacijaPojedinacne", "Valuta" },
                values: new object[] { 500, 300, 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KontenzacijaEkipne",
                table: "Turniri");

            migrationBuilder.DropColumn(
                name: "KontenzacijaPojedinacne",
                table: "Turniri");

            migrationBuilder.DropColumn(
                name: "Valuta",
                table: "Turniri");

            migrationBuilder.AddColumn<int>(
                name: "Kontenzacija",
                table: "Turniri",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Turniri",
                keyColumn: "Id",
                keyValue: 1,
                column: "Kontenzacija",
                value: 500);

            migrationBuilder.UpdateData(
                table: "Turniri",
                keyColumn: "Id",
                keyValue: 2,
                column: "Kontenzacija",
                value: 300);
        }
    }
}
