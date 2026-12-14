using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diplomski.Infrastruktura.Migrations
{
    /// <inheritdoc />
    public partial class PrijavaIzborKategorije : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "KataKategorijaId",
                table: "TurnirTakmicari",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TezinskaKategorijaId",
                table: "TurnirTakmicari",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 144,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 145,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 146,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 147,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 148,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 149,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 150,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 151,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 152,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 153,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 154,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 155,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 156,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 157,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 158,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 159,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 160,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 161,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 162,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 163,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 164,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 165,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 166,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 167,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 168,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 169,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 170,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 171,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 172,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 173,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 174,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 175,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 176,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 177,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 178,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 179,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 180,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 181,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 182,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 183,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 184,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 185,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 186,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 187,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 188,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 189,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 190,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 191,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 192,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 193,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 194,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 195,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 196,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 197,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 198,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 199,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 200,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 201,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 202,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 203,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 204,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 205,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 206,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 207,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 208,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 209,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 210,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 211,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 212,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 213,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 214,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 215,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 216,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 217,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 218,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 219,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 220,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 221,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 222,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 223,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 224,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 225,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 226,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 227,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 228,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 229,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 230,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 231,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 232,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 233,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 234,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 235,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 236,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 237,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 238,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 239,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 240,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 241,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 242,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 243,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 244,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 245,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 246,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 247,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 248,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 249,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 250,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 251,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 252,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 253,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 254,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 255,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 256,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 257,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 258,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 259,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 260,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 261,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 262,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 263,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 264,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 265,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 266,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 267,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 268,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 269,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 270,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 271,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 272,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 273,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 274,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 275,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 276,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 277,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 278,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 279,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 280,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 281,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 282,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 283,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 284,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 285,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 286,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 287,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 288,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 289,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 290,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 291,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 292,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 293,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 294,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 295,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 296,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 297,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 298,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 299,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 300,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 301,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 302,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 303,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 304,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 305,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 306,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 307,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 308,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 309,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 310,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 311,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 312,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 313,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 314,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 315,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 316,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 317,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 318,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 319,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 320,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 321,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 322,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 323,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 324,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 325,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 326,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 327,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 328,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 329,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 330,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 331,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 332,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 333,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 334,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 335,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 336,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 337,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 338,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 339,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 340,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 341,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 342,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 343,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 344,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 345,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 346,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 347,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 348,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 349,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 350,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 351,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 352,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 353,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 354,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 355,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 356,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 357,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 358,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 359,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 360,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 361,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 362,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 363,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 364,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 365,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 366,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 367,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 368,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 369,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 370,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 371,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 372,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 373,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 374,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 375,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 376,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 377,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 378,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 379,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 380,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 381,
                columns: new[] { "KataKategorijaId", "TezinskaKategorijaId" },
                values: new object[] { null, null });

            migrationBuilder.CreateIndex(
                name: "IX_TurnirTakmicari_KataKategorijaId",
                table: "TurnirTakmicari",
                column: "KataKategorijaId");

            migrationBuilder.CreateIndex(
                name: "IX_TurnirTakmicari_TezinskaKategorijaId",
                table: "TurnirTakmicari",
                column: "TezinskaKategorijaId");

            migrationBuilder.AddForeignKey(
                name: "FK_TurnirTakmicari_KataKategorije_KataKategorijaId",
                table: "TurnirTakmicari",
                column: "KataKategorijaId",
                principalTable: "KataKategorije",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_TurnirTakmicari_TezinskeKategorije_TezinskaKategorijaId",
                table: "TurnirTakmicari",
                column: "TezinskaKategorijaId",
                principalTable: "TezinskeKategorije",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TurnirTakmicari_KataKategorije_KataKategorijaId",
                table: "TurnirTakmicari");

            migrationBuilder.DropForeignKey(
                name: "FK_TurnirTakmicari_TezinskeKategorije_TezinskaKategorijaId",
                table: "TurnirTakmicari");

            migrationBuilder.DropIndex(
                name: "IX_TurnirTakmicari_KataKategorijaId",
                table: "TurnirTakmicari");

            migrationBuilder.DropIndex(
                name: "IX_TurnirTakmicari_TezinskaKategorijaId",
                table: "TurnirTakmicari");

            migrationBuilder.DropColumn(
                name: "KataKategorijaId",
                table: "TurnirTakmicari");

            migrationBuilder.DropColumn(
                name: "TezinskaKategorijaId",
                table: "TurnirTakmicari");
        }
    }
}
