using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Diplomski.Infrastruktura.Migrations
{
    /// <inheritdoc />
    public partial class UkloniOrganizatorUlogu : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Uloga.Organizator (int value 2) is removed. Delete those users; cascade removes TurnirOrganizatori rows.
            migrationBuilder.Sql("DELETE FROM Korisnici WHERE Uloga = 2;");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
