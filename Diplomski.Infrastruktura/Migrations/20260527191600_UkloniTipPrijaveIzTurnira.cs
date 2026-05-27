using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diplomski.Infrastruktura.Migrations
{
    /// <inheritdoc />
    public partial class UkloniTipPrijaveIzTurnira : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TipPrijave",
                table: "Turniri");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipPrijave",
                table: "Turniri",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Turniri",
                keyColumn: "Id",
                keyValue: 1,
                column: "TipPrijave",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Turniri",
                keyColumn: "Id",
                keyValue: 2,
                column: "TipPrijave",
                value: 2);
        }
    }
}
