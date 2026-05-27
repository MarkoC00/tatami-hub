using System.Security.Claims;
using Diplomski.Aplikacija.DTOs;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Prezentacija.Mapiranje;

namespace Diplomski.Prezentacija.Endpoints
{
    public static class TurnirEndpoints
    {
        public static void MapTurnirEndpoints(this WebApplication app)
        {
            // Javno — ne-admini vide samo aktivne turnire
            app.MapGet("/turniri", async (ClaimsPrincipal korisnik,
                ITurnirRepozitorijum repozitorijum, IMapiranje<Turnir, TurnirDto> mapiranje) =>
            {
                var svi = await repozitorijum.DajSveAsync();
                var filtrirani = JeAdmin(korisnik)
                    ? svi
                    : svi.Where(t => t.Status == StatusTurnira.Aktivan);
                return Results.Ok(filtrirani.Select(t => mapiranje.UDto(t)));
            });

            app.MapGet("/turniri/{id:int}", async (int id, ClaimsPrincipal korisnik,
                ITurnirRepozitorijum repozitorijum, IMapiranje<Turnir, TurnirDto> mapiranje) =>
            {
                var turnir = await repozitorijum.DajPoIdAsync(id);
                if (turnir == null) return Results.NotFound();
                if (!JeAdmin(korisnik) && turnir.Status != StatusTurnira.Aktivan)
                    return Results.NotFound();
                return Results.Ok(mapiranje.UDto(turnir));
            });

            // Klub šalje zahtev (NaCekanju), Admin kreira direktno (Aktivan)
            app.MapPost("/turniri", async (TurnirDto dto, ClaimsPrincipal korisnik,
                ITurnirRepozitorijum repozitorijum, IMapiranje<Turnir, TurnirDto> mapiranje) =>
            {
                var entitet = mapiranje.UEntitet(dto);

                if (JeAdmin(korisnik))
                {
                    entitet.Status = StatusTurnira.Aktivan;
                }
                else
                {
                    var klubId = DajKlubId(korisnik);
                    if (klubId == null) return Results.Forbid();
                    entitet.Status = StatusTurnira.NaCekanju;
                    entitet.PodnosilacKlubId = klubId;
                }

                await repozitorijum.DodajAsync(entitet);
                await repozitorijum.SnimiPromeneAsync();
                return Results.Created($"/turniri/{entitet.Id}", mapiranje.UDto(entitet));
            }).RequireAuthorization();

            // Klub može menjati samo svoje zahteve koji nisu odobreni; Admin može sve
            app.MapPut("/turniri/{id:int}", async (int id, TurnirDto dto, ClaimsPrincipal korisnik,
                ITurnirRepozitorijum repozitorijum, IMapiranje<Turnir, TurnirDto> mapiranje) =>
            {
                var turnir = await repozitorijum.DajPoIdAsync(id);
                if (turnir == null) return Results.NotFound();

                if (!JeAdmin(korisnik))
                {
                    if (turnir.Status == StatusTurnira.Aktivan)
                        return Results.BadRequest("Odobren turnir ne može biti izmenjen.");
                    if (turnir.PodnosilacKlubId != DajKlubId(korisnik))
                        return Results.Forbid();
                }

                turnir.Naziv = dto.Naziv;
                turnir.Opis = dto.Opis;
                turnir.Grad = dto.Grad;
                turnir.Drzava = dto.Drzava;
                turnir.Adresa = dto.Adresa;
                turnir.MestoOdrzavanja = dto.MestoOdrzavanja;
                turnir.DatumPocetkaPrijave = dto.DatumPocetkaPrijave;
                turnir.DatumZavrsetkaPrijave = dto.DatumZavrsetkaPrijave;
                turnir.DatumOdrzavanja = dto.DatumOdrzavanja;
                turnir.DuzinaTrajanja = dto.DuzinaTrajanja;
                turnir.Organizator = dto.Organizator;
                turnir.OrganizatorKlub = dto.OrganizatorKlub;
                turnir.Email = dto.Email;
                turnir.KontaktTelefon = dto.KontaktTelefon;
                turnir.Kontenzacija = dto.Kontenzacija;
                turnir.TipPrijave = dto.TipPrijave;

                await repozitorijum.AzurirajAsync(turnir);
                await repozitorijum.SnimiPromeneAsync();
                return Results.Ok(mapiranje.UDto(turnir));
            }).RequireAuthorization();

            // Klub može obrisati samo svoje neodobrene zahteve; Admin može sve
            app.MapDelete("/turniri/{id:int}", async (int id, ClaimsPrincipal korisnik,
                ITurnirRepozitorijum repozitorijum) =>
            {
                var turnir = await repozitorijum.DajPoIdAsync(id);
                if (turnir == null) return Results.NotFound();

                if (!JeAdmin(korisnik))
                {
                    if (turnir.Status == StatusTurnira.Aktivan)
                        return Results.BadRequest("Odobren turnir ne može biti obrisan.");
                    if (turnir.PodnosilacKlubId != DajKlubId(korisnik))
                        return Results.Forbid();
                }

                await repozitorijum.ObrisiAsync(id);
                await repozitorijum.SnimiPromeneAsync();
                return Results.NoContent();
            }).RequireAuthorization();

            // Draw endpoints — samo Admin
            app.MapPost("/turniri/{id:int}/zreb", async (int id, ITurnirServisZrebanja zrebServis) =>
            {
                var zreb = await zrebServis.NapraviZrebAsync(id);
                return Results.Ok(zreb);
            }).RequireAuthorization(p => p.RequireRole("Admin"));

            app.MapGet("/turniri/{id:int}/draw", async (int id, IZrebRepozitorijum zrebRepozitorijum) =>
            {
                var zreb = await zrebRepozitorijum.DajPoTurniruAsync(id);
                if (zreb == null) return Results.NotFound();

                var dto = new RezultatiZrebaDto
                {
                    TurnirId = zreb.TurnirId,
                    Napravljeno = zreb.NapravljenoU,
                    Kategorije = zreb.Kategorije?.Select(k => new ZrebKategorijaDto
                    {
                        Naziv = k.Naziv,
                        Prijave = k.Prijave?.OrderBy(p => p.Pozicija).Select(p => new ZrebDto
                        {
                            Pozicija = p.Pozicija,
                            TakmicarId = p.TakmicarId,
                            Ime = p.Takmicar?.Ime,
                            Prezime = p.Takmicar?.Prezime
                        }).ToList() ?? new List<ZrebDto>()
                    }).ToList() ?? new List<ZrebKategorijaDto>()
                };

                return Results.Ok(dto);
            });

            app.MapDelete("/turniri/{id:int}/draw", async (int id, IZrebRepozitorijum zrebRepozitorijum) =>
            {
                var zreb = await zrebRepozitorijum.DajPoTurniruAsync(id);
                if (zreb == null) return Results.NotFound();
                await zrebRepozitorijum.ObrisiAsync(zreb.Id);
                await zrebRepozitorijum.SnimiPromeneAsync();
                return Results.NoContent();
            }).RequireAuthorization(p => p.RequireRole("Admin"));
        }

        private static bool JeAdmin(ClaimsPrincipal korisnik) =>
            korisnik.IsInRole("Admin");

        private static int? DajKlubId(ClaimsPrincipal korisnik)
        {
            var vrednost = korisnik.FindFirst("KlubId")?.Value;
            return int.TryParse(vrednost, out var id) ? id : null;
        }
    }
}
