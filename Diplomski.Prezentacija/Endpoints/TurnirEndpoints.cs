using System.Security.Claims;
using Diplomski.Aplikacija.DTOs;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Aplikacija.Servisi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Diplomski.Prezentacija.Mapiranje;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Prezentacija.Endpoints
{
    public static class TurnirEndpoints
    {
        public static void MapTurnirEndpoints(this IEndpointRouteBuilder app)
        {
            // Javno — ne-admini vide odobrene turnire: aktivne, u toku i završene
            app.MapGet("/turniri", async (ClaimsPrincipal korisnik, int stranica, int velicinaStranice,
                ITurnirRepozitorijum repozitorijum, IMapiranje<Turnir, TurnirDto> mapiranje) =>
            {
                if (stranica < 1) stranica = 1;
                if (velicinaStranice < 1 || velicinaStranice > 100) velicinaStranice = 20;
                var svi = await repozitorijum.DajSveAsync();
                var filtrirani = (JeAdmin(korisnik)
                    ? svi
                    : svi.Where(t => JeJavnoVidljiv(t.Status))).ToList();
                var stavke = filtrirani.Skip((stranica - 1) * velicinaStranice).Take(velicinaStranice).Select(t => mapiranje.UDto(t));
                return Results.Ok(new PaginiraniOdgovor<TurnirDto> { Stavke = stavke, Ukupno = filtrirani.Count, Stranica = stranica, VelicinaStranice = velicinaStranice });
            });

            app.MapGet("/turniri/{id:int}", async (int id, ClaimsPrincipal korisnik,
                ITurnirRepozitorijum repozitorijum, IMapiranje<Turnir, TurnirDto> mapiranje,
                ApplicationDbContext db) =>
            {
                var turnir = await repozitorijum.DajPoIdAsync(id);
                if (turnir == null) return Results.NotFound();
                if (!JeAdmin(korisnik) && !JeJavnoVidljiv(turnir.Status))
                    return Results.NotFound();
                var dto = mapiranje.UDto(turnir);
                // Samo provera postojanja (bez učitavanja mečeva) — frontend ne prikazuje izvlačenje ako ga nema
                dto.ImaZreb = await db.Zreb.AnyAsync(z => z.TurnirId == id);
                return Results.Ok(dto);
            });

            // Klub šalje zahtev (NaCekanju), Admin kreira direktno (Aktivan)
            app.MapPost("/turniri", async (TurnirDto dto, ClaimsPrincipal korisnik,
                ITurnirRepozitorijum repozitorijum, IMapiranje<Turnir, TurnirDto> mapiranje,
                ISezonaRepozitorijum sezonaRepozitorijum,
                ApplicationDbContext db) =>
            {
                var entitet = mapiranje.UEntitet(dto);

                // Svaki turnir pripada sezoni koju je admin napravio: admin moze izabrati sezonu,
                // inace (i uvek za klub) turnir dobija aktivnu sezonu.
                if (!JeAdmin(korisnik) || entitet.SezonaId == null)
                {
                    var aktivna = await sezonaRepozitorijum.DajAktivnuAsync();
                    if (aktivna == null)
                        return Results.BadRequest("Nema aktivne sezone. Admin mora da napravi i aktivira sezonu pre kreiranja turnira.");
                    entitet.SezonaId = aktivna.Id;
                }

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

                var korisnikId = DajKorisnikId(korisnik);
                if (korisnikId != null)
                {
                    db.TurnirOrganizatori.Add(new TurnirOrganizator { TurnirId = entitet.Id, KorisnikId = korisnikId.Value });
                    await db.SaveChangesAsync();
                }

                return Results.Created($"/turniri/{entitet.Id}", mapiranje.UDto(entitet));
            }).RequireAuthorization().WithValidation<TurnirDto>();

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
                turnir.KotizacijaPojedinacneRsd = dto.KotizacijaPojedinacneRsd;
                turnir.KotizacijaEkipneRsd = dto.KotizacijaEkipneRsd;
                turnir.KotizacijaPojedinacneEur = dto.KotizacijaPojedinacneEur;
                turnir.KotizacijaEkipneEur = dto.KotizacijaEkipneEur;
                turnir.TipTakmicenja = dto.TipTakmicenja;
                // Forma za izmenu ne salje sezonu — null ne sme da obrise postojecu.
                if (JeAdmin(korisnik) && dto.SezonaId != null)
                    turnir.SezonaId = dto.SezonaId;

                await repozitorijum.AzurirajAsync(turnir);
                await repozitorijum.SnimiPromeneAsync();
                return Results.Ok(mapiranje.UDto(turnir));
            }).RequireAuthorization().WithValidation<TurnirDto>();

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

                turnir.Obrisan = true;
                await repozitorijum.AzurirajAsync(turnir);
                await repozitorijum.SnimiPromeneAsync();
                return Results.NoContent();
            }).RequireAuthorization();

            // Turniri koje je ovaj korisnik kreirao i za koje je upisan kao organizator
            app.MapGet("/moj-klub/organizovani-turniri", async (ClaimsPrincipal korisnik,
                ApplicationDbContext db, IMapiranje<Turnir, TurnirDto> mapiranje) =>
            {
                var korisnikId = DajKorisnikId(korisnik);
                if (korisnikId == null) return Results.Forbid();

                var turniri = await db.TurnirOrganizatori
                    .Where(to => to.KorisnikId == korisnikId)
                    .Select(to => to.Turnir!)
                    .ToListAsync();

                return Results.Ok(turniri.Select(t => mapiranje.UDto(t)));
            }).RequireAuthorization();

            // Klub vidi sopstvene zahteve (sve statuse)
            app.MapGet("/moj-klub/turniri", async (ClaimsPrincipal korisnik,
                ITurnirRepozitorijum repozitorijum, IMapiranje<Turnir, TurnirDto> mapiranje) =>
            {
                var klubId = DajKlubId(korisnik);
                if (klubId == null) return Results.Forbid();
                var svi = await repozitorijum.DajSveAsync();
                var moji = svi.Where(t => t.PodnosilacKlubId == klubId);
                return Results.Ok(moji.Select(t => mapiranje.UDto(t)));
            }).RequireAuthorization();

            // Turniri u kojima je klub prijavio bar jednog takmičara — sa listom tih takmičara
            app.MapGet("/moj-klub/prijavljeni-turniri", async (ClaimsPrincipal korisnik,
                ITurnirTakmicarRepozitorijum prijavaRepo,
                ITakmicarRepozitorijum takmicarRepo,
                ITurnirRepozitorijum turnirRepo) =>
            {
                var klubId = DajKlubId(korisnik);
                if (klubId == null) return Results.Forbid();

                var sviTakmicari = await takmicarRepo.DajSveAsync();
                var klubTakmicari = sviTakmicari.Where(t => t.KlubId == klubId).ToList();
                var klubTakmicarIds = klubTakmicari.Select(t => t.Id).ToHashSet();

                if (!klubTakmicarIds.Any()) return Results.Ok(Array.Empty<object>());

                var svePrijave = await prijavaRepo.DajSveAsync();
                var klubPrijave = svePrijave.Where(pt => klubTakmicarIds.Contains(pt.TakmicarId)).ToList();

                var turnirIds = klubPrijave.Select(pt => pt.TurnirId).Distinct().ToHashSet();
                if (!turnirIds.Any()) return Results.Ok(Array.Empty<object>());

                var sviTurniri = await turnirRepo.DajSveAsync();
                var prijavljeniTurniri = sviTurniri
                    .Where(t => turnirIds.Contains(t.Id) && t.Status == StatusTurnira.Aktivan)
                    .ToList();

                var rezultat = prijavljeniTurniri.Select(t => new
                {
                    id = t.Id,
                    naziv = t.Naziv,
                    grad = t.Grad,
                    drzava = t.Drzava,
                    mestoOdrzavanja = t.MestoOdrzavanja,
                    datumOdrzavanja = t.DatumOdrzavanja,
                    datumZavrsetkaPrijave = t.DatumZavrsetkaPrijave,
                    mojiTakmicari = klubPrijave
                        .Where(pt => pt.TurnirId == t.Id)
                        .Select(pt => new
                        {
                            ime = pt.Takmicar?.Ime ?? "",
                            prezime = pt.Takmicar?.Prezime ?? "",
                            tipPrijave = pt.TipPrijave.ToString()
                        })
                        .ToList()
                });

                return Results.Ok(rezultat);
            }).RequireAuthorization();

            // Draw endpoints — async via background queue
            app.MapPost("/turniri/{id:int}/zreb", async (int id, ZrebKanalServis kanal, IZrebRepozitorijum zrebRepo) =>
            {
                if (await zrebRepo.PostojiZaTurnirAsync(id))
                    return Results.BadRequest("Zrebovanje je vec odradjeno za ovaj turnir");

                var zadatak = await kanal.DodajZahtevAsync(id);
                return Results.Accepted($"/zreb-zadaci/{zadatak.Id}", new
                {
                    zadatakId = zadatak.Id,
                    status = zadatak.Status,
                    turnirId = id,
                    pratite = $"/zreb-zadaci/{zadatak.Id}"
                });
            }).RequireAuthorization(p => p.RequireRole("Admin"));

            app.MapGet("/zreb-zadaci/{zadatakId}", (string zadatakId, ZrebKanalServis kanal) =>
            {
                var z = kanal.DajZadatak(zadatakId);
                return z == null ? Results.NotFound() : Results.Ok(z);
            }).RequireAuthorization(p => p.RequireRole("Admin"));

            app.MapGet("/turniri/{id:int}/draw", async (int id, ITurnirServisZrebanja zrebServis) =>
            {
                var zreb = await zrebServis.DajZrebAsync(id);
                return Results.Ok(zreb);
            });

            app.MapDelete("/turniri/{id:int}/draw", async (int id, IZrebRepozitorijum zrebRepozitorijum) =>
            {
                var zreb = await zrebRepozitorijum.DajPoTurniruAsync(id);
                if (zreb == null) return Results.NotFound();
                await zrebRepozitorijum.ObrisiAsync(zreb.Id);
                await zrebRepozitorijum.SnimiPromeneAsync();
                return Results.NoContent();
            }).RequireAuthorization(p => p.RequireRole("Admin"));

            // Set match winner — Admin only
            app.MapPut("/turniri/mecevi/{mecId:int}/pobednik",
                async (int mecId, PobednikDto dto, ITurnirServisZrebanja zrebServis) =>
            {
                try
                {
                    var mecevi = await zrebServis.PostaviPobednikaAsync(mecId, dto.PobednikId);
                    return Results.Ok(mecevi);
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            }).RequireAuthorization(p => p.RequireRole("Admin"));

            // Set tournament status — Admin only
            app.MapPut("/turniri/{id:int}/status",
                async (int id, StatusDto dto, ITurnirRepozitorijum repozitorijum) =>
            {
                var turnir = await repozitorijum.DajPoIdAsync(id);
                if (turnir == null) return Results.NotFound();
                turnir.Status = dto.Status;
                await repozitorijum.AzurirajAsync(turnir);
                await repozitorijum.SnimiPromeneAsync();
                return Results.Ok(new { turnir.Id, turnir.Status });
            }).RequireAuthorization(p => p.RequireRole("Admin"));
        }

        private static bool JeAdmin(ClaimsPrincipal korisnik) =>
            korisnik.IsInRole("Admin");

        /// <summary>Turniri koje vide i posetioci koji nisu admin (odobreni: aktivni, u toku, završeni).</summary>
        private static bool JeJavnoVidljiv(StatusTurnira status) =>
            status is StatusTurnira.Aktivan or StatusTurnira.UToku or StatusTurnira.Zavrsen;

        private static int? DajKlubId(ClaimsPrincipal korisnik)
        {
            var vrednost = korisnik.FindFirst("KlubId")?.Value;
            return int.TryParse(vrednost, out var id) ? id : null;
        }

        private static int? DajKorisnikId(ClaimsPrincipal korisnik)
        {
            var vrednost = korisnik.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(vrednost, out var id) ? id : null;
        }
    }

    public record PobednikDto(int PobednikId);
    public record StatusDto(StatusTurnira Status);
}
