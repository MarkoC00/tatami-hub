using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diplomski.Infrastruktura.Migrations
{
    /// <inheritdoc />
    public partial class KotizacijaRsdEur : Migration
    {
        // Stari model: jedna valuta (Valuta: 0 = EUR, 1 = RSD, 2 = USD) + 2 iznosa.
        // Novi model: uvek 4 iznosa — pojedinačno/ekipno u RSD i u EUR.
        // Postojeći iznosi se prebacuju u RSD kolone ako je valuta bila RSD,
        // u suprotnom (EUR, USD) u EUR kolone.

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach (var kolona in new[] { "KotizacijaPojedinacneRsd", "KotizacijaEkipneRsd", "KotizacijaPojedinacneEur", "KotizacijaEkipneEur" })
            {
                migrationBuilder.AddColumn<int>(
                    name: kolona,
                    table: "Turniri",
                    type: "integer",
                    nullable: false,
                    defaultValue: 0);
            }

            migrationBuilder.Sql(
                "UPDATE \"Turniri\" SET \"KotizacijaPojedinacneRsd\" = \"KontenzacijaPojedinacne\", \"KotizacijaEkipneRsd\" = \"KontenzacijaEkipne\" WHERE \"Valuta\" = 1;");
            migrationBuilder.Sql(
                "UPDATE \"Turniri\" SET \"KotizacijaPojedinacneEur\" = \"KontenzacijaPojedinacne\", \"KotizacijaEkipneEur\" = \"KontenzacijaEkipne\" WHERE \"Valuta\" <> 1;");

            migrationBuilder.DropColumn(name: "KontenzacijaPojedinacne", table: "Turniri");
            migrationBuilder.DropColumn(name: "KontenzacijaEkipne", table: "Turniri");
            migrationBuilder.DropColumn(name: "Valuta", table: "Turniri");

            var seedKotizacije = new (int Id, int PojRsd, int EkiRsd, int PojEur, int EkiEur)[]
            {
                (1, 58500, 93600, 500, 800),
                (2, 35000, 58500, 300, 500),
                (3, 23500, 41000, 200, 350),
            };
            foreach (var t in seedKotizacije)
            {
                migrationBuilder.UpdateData(
                    table: "Turniri",
                    keyColumn: "Id",
                    keyValue: t.Id,
                    columns: new[] { "KotizacijaPojedinacneRsd", "KotizacijaEkipneRsd", "KotizacijaPojedinacneEur", "KotizacijaEkipneEur" },
                    values: new object[] { t.PojRsd, t.EkiRsd, t.PojEur, t.EkiEur });
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(name: "KontenzacijaPojedinacne", table: "Turniri", type: "integer", nullable: false, defaultValue: 0);
            migrationBuilder.AddColumn<int>(name: "KontenzacijaEkipne", table: "Turniri", type: "integer", nullable: false, defaultValue: 0);
            migrationBuilder.AddColumn<int>(name: "Valuta", table: "Turniri", type: "integer", nullable: false, defaultValue: 0);

            // Ako postoji EUR iznos, vraća se kao EUR; inače kao RSD.
            migrationBuilder.Sql(
                "UPDATE \"Turniri\" SET \"KontenzacijaPojedinacne\" = \"KotizacijaPojedinacneEur\", \"KontenzacijaEkipne\" = \"KotizacijaEkipneEur\", \"Valuta\" = 0 WHERE \"KotizacijaPojedinacneEur\" > 0 OR \"KotizacijaEkipneEur\" > 0;");
            migrationBuilder.Sql(
                "UPDATE \"Turniri\" SET \"KontenzacijaPojedinacne\" = \"KotizacijaPojedinacneRsd\", \"KontenzacijaEkipne\" = \"KotizacijaEkipneRsd\", \"Valuta\" = 1 WHERE \"KotizacijaPojedinacneEur\" = 0 AND \"KotizacijaEkipneEur\" = 0;");

            migrationBuilder.DropColumn(name: "KotizacijaPojedinacneRsd", table: "Turniri");
            migrationBuilder.DropColumn(name: "KotizacijaEkipneRsd", table: "Turniri");
            migrationBuilder.DropColumn(name: "KotizacijaPojedinacneEur", table: "Turniri");
            migrationBuilder.DropColumn(name: "KotizacijaEkipneEur", table: "Turniri");
        }
    }
}
