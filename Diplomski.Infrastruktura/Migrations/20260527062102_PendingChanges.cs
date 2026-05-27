using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diplomski.Infrastruktura.Migrations
{
    /// <inheritdoc />
    public partial class PendingChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Turniri",
                keyColumn: "Id",
                keyValue: 1,
                column: "WeightBucketCount",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Turniri",
                keyColumn: "Id",
                keyValue: 2,
                column: "WeightBucketCount",
                value: 5);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Turniri",
                keyColumn: "Id",
                keyValue: 1,
                column: "WeightBucketCount",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Turniri",
                keyColumn: "Id",
                keyValue: 2,
                column: "WeightBucketCount",
                value: 0);
        }
    }
}
