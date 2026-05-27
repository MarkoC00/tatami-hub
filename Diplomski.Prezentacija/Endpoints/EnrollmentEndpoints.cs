using System.Security.Claims;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Prezentacija.Endpoints
{
    public static class PrijaveEndpoints
    {
        public static void MapPrijaveEndpoints(this WebApplication app)
        {
            app.MapGet("/turniri/{turnirId:int}/prijave", async (int turnirId,
                ITurnirTakmicarRepozitorijum prijavaRepozitorijum) =>
            {
                var prijave = await prijavaRepozitorijum.DajSveAsync();
                var result = prijave
                    .Where(pt => pt.TurnirId == turnirId)
                    .Select(pt => new
                    {
                        id = pt.Id,
                        turnirId = pt.TurnirId,
                        takmicarId = pt.TakmicarId,
                        tipPrijave = pt.TipPrijave,
                        ime = pt.Takmicar?.Ime ?? "",
                        prezime = pt.Takmicar?.Prezime ?? ""
                    });
                return Results.Ok(result);
            });

            app.MapGet("/turniri/{turnirId:int}/ucesnici", async (int turnirId,
                ITurnirTakmicarRepozitorijum prijavaRepozitorijum) =>
            {
                var svePrijave = await prijavaRepozitorijum.DajSveAsync();
                var prijaveZaTurnir = svePrijave.Where(pt => pt.TurnirId == turnirId).ToList();

                var klubovi = prijaveZaTurnir
                    .Where(pt => pt.Takmicar?.Klub != null)
                    .GroupBy(pt => pt.Takmicar!.KlubId)
                    .Select(g => new
                    {
                        klubId = g.Key,
                        naziv = g.First().Takmicar!.Klub!.Naziv,
                        brojTakmicara = g.Count()
                    })
                    .OrderByDescending(k => k.brojTakmicara)
                    .ToList();

                return Results.Ok(new
                {
                    ukupnoTakmicara = prijaveZaTurnir.Count,
                    ukupnoKlubova = klubovi.Count,
                    klubovi
                });
            });

            app.MapPost("/turniri/{turnirId:int}/prijava", async (int turnirId, int takmicarId, TipPrijave tipPrijave,
                ClaimsPrincipal korisnik,
                ITurnirRepozitorijum turnirRepozitorijum,
                ITakmicarRepozitorijum takmicarRepozitorijum,
                ITurnirTakmicarRepozitorijum prijavaRepozitorijum,
                ITurnirServis turnirServis) =>
            {
                var turnir = await turnirRepozitorijum.DajPoIdAsync(turnirId);
                if (turnir == null) return Results.NotFound("Turnir ne postoji.");
                if (turnir.Status != StatusTurnira.Aktivan)
                    return Results.BadRequest("Prijava je moguća samo za aktivne turnire.");

                var takmicar = await takmicarRepozitorijum.DajPoIdAsync(takmicarId);
                if (takmicar == null) return Results.NotFound("Takmicar ne postoji.");

                // Klub može prijaviti samo svog takmičara
                if (!korisnik.IsInRole("Admin"))
                {
                    var vrednost = korisnik.FindFirst("KlubId")?.Value;
                    var klubId = int.TryParse(vrednost, out var id) ? id : (int?)null;
                    if (klubId == null || takmicar.KlubId != klubId)
                        return Results.Forbid();
                }

                var moze = await turnirServis.MozeLiTakmicarDaSePrijavi(turnirId, takmicarId);
                if (!moze) return Results.BadRequest("Takmicar ne može biti prijavljen.");

                var prijava = new TurnirTakmicar { TurnirId = turnirId, TakmicarId = takmicarId, TipPrijave = tipPrijave };
                await prijavaRepozitorijum.DodajAsync(prijava);
                await prijavaRepozitorijum.SnimiPromeneAsync();
                return Results.Created($"/turniri/{turnirId}/prijava/{prijava.Id}", prijava);
            }).RequireAuthorization();
        }
    }
}
