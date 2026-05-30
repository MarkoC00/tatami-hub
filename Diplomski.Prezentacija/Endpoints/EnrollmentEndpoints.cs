using System.Security.Claims;
using Diplomski.Aplikacija.DTOs;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Diplomski.Prezentacija.Extensions;

namespace Diplomski.Prezentacija.Endpoints
{
    public static class PrijaveEndpoints
    {
        public static void MapPrijaveEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/turniri/{turnirId:int}/prijave", async (int turnirId, int stranica, int velicinaStranice,
                ClaimsPrincipal korisnik,
                ITurnirTakmicarRepozitorijum prijavaRepozitorijum,
                ApplicationDbContext db) =>
            {
                if (stranica < 1) stranica = 1;
                if (velicinaStranice < 1 || velicinaStranice > 100) velicinaStranice = 20;
                var prijave = await prijavaRepozitorijum.DajSveAsync();
                var skup = prijave.Where(pt => pt.TurnirId == turnirId);

                var moze = await korisnik.MozeVidetiPrivatnePrijaveAsync(turnirId, db);
                if (!moze)
                {
                    if (korisnik.JeKlub())
                    {
                        var klubId = korisnik.KlubId();
                        skup = skup.Where(pt => pt.Takmicar != null && pt.Takmicar.KlubId == klubId);
                    }
                    else
                    {
                        skup = skup.Where(_ => false);
                    }
                }

                var lista = skup.ToList();
                var stranica_stavke = lista.Skip((stranica - 1) * velicinaStranice).Take(velicinaStranice);

                if (moze)
                {
                    var stavke = stranica_stavke.Select(pt => new
                    {
                        id = pt.Id,
                        turnirId = pt.TurnirId,
                        takmicarId = pt.TakmicarId,
                        tipPrijave = pt.TipPrijave,
                        ime = pt.Takmicar?.Ime ?? "",
                        prezime = pt.Takmicar?.Prezime ?? "",
                        klubId = pt.Takmicar?.KlubId,
                        klubNaziv = pt.Takmicar?.Klub?.Naziv ?? ""
                    });
                    return Results.Ok(new { stavke, ukupno = lista.Count, stranica, velicinaStranice });
                }
                else
                {
                    var stavke = stranica_stavke.Select(pt => new
                    {
                        id = pt.Id,
                        turnirId = pt.TurnirId,
                        takmicarId = pt.TakmicarId,
                        tipPrijave = pt.TipPrijave,
                        ime = pt.Takmicar?.Ime ?? "",
                        prezime = pt.Takmicar?.Prezime ?? ""
                    });
                    return Results.Ok(new { stavke, ukupno = lista.Count, stranica, velicinaStranice });
                }
            }).RequireAuthorization();

            app.MapGet("/turniri/{turnirId:int}/ucesnici", async (int turnirId,
                ClaimsPrincipal korisnik,
                ITurnirTakmicarRepozitorijum prijavaRepozitorijum,
                ApplicationDbContext db) =>
            {
                var svePrijave = await prijavaRepozitorijum.DajSveAsync();
                var prijaveZaTurnir = svePrijave.Where(pt => pt.TurnirId == turnirId).ToList();

                var ukupnoTakmicara = prijaveZaTurnir.Select(p => p.TakmicarId).Distinct().Count();
                var ukupnoKlubova = prijaveZaTurnir
                    .Where(pt => pt.Takmicar != null)
                    .Select(pt => pt.Takmicar!.KlubId)
                    .Distinct()
                    .Count();

                var moze = await korisnik.MozeVidetiPrivatnePrijaveAsync(turnirId, db);
                if (!moze)
                {
                    // Klubu i javnosti vraćamo samo agregat — bez naziva ostalih klubova.
                    return Results.Ok(new { ukupnoTakmicara, ukupnoKlubova, klubovi = Array.Empty<object>() });
                }

                var klubovi = prijaveZaTurnir
                    .Where(pt => pt.Takmicar?.Klub != null)
                    .GroupBy(pt => pt.Takmicar!.KlubId)
                    .Select(g => new
                    {
                        klubId = g.Key,
                        naziv = g.First().Takmicar!.Klub!.Naziv,
                        brojTakmicara = g.Select(p => p.TakmicarId).Distinct().Count()
                    })
                    .OrderByDescending(k => k.brojTakmicara)
                    .ToList();

                return Results.Ok(new { ukupnoTakmicara, ukupnoKlubova, klubovi });
            });

            app.MapPost("/turniri/{turnirId:int}/prijava", async (int turnirId, TurnirPrijavaDto prijava,
                ClaimsPrincipal korisnik,
                ITurnirRepozitorijum turnirRepozitorijum,
                ITakmicarRepozitorijum takmicarRepozitorijum,
                ITurnirTakmicarRepozitorijum prijavaRepozitorijum,
                ITurnirServis turnirServis) =>
            {
                if (prijava.TipoviPrijave == null || prijava.TipoviPrijave.Count == 0)
                    return Results.BadRequest("Morate odabrati barem jednu kategoriju.");

                var turnir = await turnirRepozitorijum.DajPoIdAsync(turnirId);
                if (turnir == null) return Results.NotFound("Turnir ne postoji.");
                if (turnir.Status != StatusTurnira.Aktivan)
                    return Results.BadRequest("Prijava je moguća samo za aktivne turnire.");

                var takmicar = await takmicarRepozitorijum.DajPoIdAsync(prijava.TakmicarId);
                if (takmicar == null) return Results.NotFound("Takmicar ne postoji.");

                if (!korisnik.IsInRole("Admin"))
                {
                    var vrednost = korisnik.FindFirst("KlubId")?.Value;
                    var klubId = int.TryParse(vrednost, out var id) ? id : (int?)null;
                    if (klubId == null || takmicar.KlubId != klubId)
                        return Results.Forbid();
                }

                var moze = await turnirServis.MozeLiTakmicarDaSePrijavi(turnirId, prijava.TakmicarId);
                if (!moze) return Results.BadRequest("Prijave za ovaj turnir nisu otvorene.");

                var svePrijave = await prijavaRepozitorijum.DajSveAsync();
                var postojeciTipovi = svePrijave
                    .Where(p => p.TurnirId == turnirId && p.TakmicarId == prijava.TakmicarId)
                    .Select(p => p.TipPrijave)
                    .ToHashSet();

                var noviTipovi = prijava.TipoviPrijave.Where(t => !postojeciTipovi.Contains(t)).ToList();
                if (noviTipovi.Count == 0)
                    return Results.BadRequest("Takmicar je već prijavljen u svim odabranim kategorijama.");

                foreach (var tip in noviTipovi)
                {
                    await prijavaRepozitorijum.DodajAsync(new TurnirTakmicar
                    {
                        TurnirId = turnirId,
                        TakmicarId = prijava.TakmicarId,
                        TipPrijave = tip
                    });
                }

                await prijavaRepozitorijum.SnimiPromeneAsync();
                return Results.Ok(new { prijavljenoKategorija = noviTipovi.Count });
            }).RequireAuthorization();

            // Eligibilne kategorije: SKS pravila (uzrast, APS pojas, pol, tezinska) → lista TipPrijave.
            app.MapGet("/turniri/{turnirId:int}/eligibilne-kategorije", async (int turnirId, int takmicarId,
                ITurnirServisZrebanja zrebServis) =>
            {
                var lista = await zrebServis.EligibilneKategorijeAsync(turnirId, takmicarId);
                return Results.Ok(lista);
            }).RequireAuthorization();

            // Brisanje prijave: vlasnik kluba ili admin. Omogucava ispravku pogresno cekirane
            // kategorije (npr. takmicar je oznacen za kumite ali ne ucestvuje u kumite).
            app.MapDelete("/prijave/{id:int}", async (int id,
                ClaimsPrincipal korisnik,
                ITurnirTakmicarRepozitorijum prijavaRepo,
                ITakmicarRepozitorijum takmicarRepo) =>
            {
                var prijava = await prijavaRepo.DajPoIdAsync(id);
                if (prijava == null) return Results.NotFound();

                if (!korisnik.IsInRole("Admin"))
                {
                    var takmicar = await takmicarRepo.DajPoIdAsync(prijava.TakmicarId);
                    if (takmicar == null) return Results.NotFound();
                    var v = korisnik.FindFirst("KlubId")?.Value;
                    var klubId = int.TryParse(v, out var k) ? k : (int?)null;
                    if (klubId == null || takmicar.KlubId != klubId) return Results.Forbid();
                }

                await prijavaRepo.ObrisiAsync(id);
                await prijavaRepo.SnimiPromeneAsync();
                return Results.NoContent();
            }).RequireAuthorization();
        }
    }
}
