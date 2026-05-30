using System.Security.Claims;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Prezentacija.Endpoints
{
    public static class GdprEndpoints
    {
        public static void MapGdprEndpoints(this IEndpointRouteBuilder app)
        {
            // Export all personal data for the authenticated club
            app.MapGet("/moj-klub/podaci-izvoz", async (
                ClaimsPrincipal korisnik,
                IKlubRepozitorijum klubRepo,
                ITakmicarRepozitorijum takmicarRepo) =>
            {
                var klubId = DajKlubId(korisnik);
                if (klubId == null) return Results.Forbid();

                var klub = await klubRepo.DajPoIdAsync(klubId.Value);
                if (klub == null) return Results.NotFound();

                var sviTakmicari = await takmicarRepo.DajSveAsync();
                var takmicari = sviTakmicari.Where(t => t.KlubId == klubId.Value).Select(t => new
                {
                    t.Id,
                    t.Ime,
                    t.Prezime,
                    t.DatumRodjenja,
                    t.Pol,
                    t.Tezina,
                    t.Pojas
                });

                var izvoz = new
                {
                    klub = new
                    {
                        klub.Id,
                        klub.Naziv,
                        klub.Grad,
                        klub.Drzava,
                        klub.Adresa,
                        klub.PostanskiBroj,
                        klub.Email,
                        klub.BrojTelefona,
                        klub.Trener
                    },
                    takmicari,
                    izvezeno = DateTime.UtcNow
                };

                return Results.Ok(izvoz);
            }).RequireAuthorization();

            // Anonymize all competitors for the authenticated club (GDPR right to erasure)
            // Hard delete is not possible due to FK constraints — anonymizes personal data instead
            app.MapDelete("/moj-klub/podaci", async (
                ClaimsPrincipal korisnik,
                ApplicationDbContext baza) =>
            {
                var klubId = DajKlubId(korisnik);
                if (klubId == null) return Results.Forbid();

                var takmicari = await baza.Takmicari
                    .Where(t => t.KlubId == klubId.Value)
                    .ToListAsync();

                var anonimizovano = 0;
                foreach (var t in takmicari)
                {
                    t.Ime = "Anonimni";
                    t.Prezime = $"Takmicar{t.Id}";
                    t.Tezina = null;
                    anonimizovano++;
                }

                await baza.SaveChangesAsync();
                return Results.Ok(new { anonimizovano, poruka = "Lični podaci takmičara su anonimizovani." });
            }).RequireAuthorization();
        }

        private static int? DajKlubId(ClaimsPrincipal korisnik)
        {
            var vrednost = korisnik.FindFirst("KlubId")?.Value;
            return int.TryParse(vrednost, out var id) ? id : null;
        }
    }
}
