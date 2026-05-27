using System.Security.Claims;
using Diplomski.Aplikacija.DTOs;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Prezentacija.Mapiranje;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Prezentacija.Endpoints
{
    public static class TakmicarEndpoints
    {
        public static void MapTakmicarEndpoints(this WebApplication app)
        {
            app.MapGet("/takmicari", async (int? klubId, ITakmicarRepozitorijum repozitorijum, IMapiranje<Takmicar, TakmicarDto> mapiranje) =>
            {
                var takmicari = await repozitorijum.DajSveAsync();
                if (klubId.HasValue)
                    takmicari = takmicari.Where(t => t.KlubId == klubId.Value).ToList();
                return Results.Ok(takmicari.Select(t => mapiranje.UDto(t)));
            });

            app.MapGet("/takmicari/{id:int}", async (int id, ITakmicarRepozitorijum repozitorijum, IMapiranje<Takmicar, TakmicarDto> mapiranje) =>
            {
                var takmicar = await repozitorijum.DajPoIdAsync(id);
                if (takmicar == null) return Results.NotFound();
                return Results.Ok(mapiranje.UDto(takmicar));
            });

            // Klub može dodati samo svog takmičara; Admin može dodati bilo koga
            app.MapPost("/takmicari", async (TakmicarDto dto, ClaimsPrincipal korisnik,
                ITakmicarRepozitorijum repozitorijum, IKlubRepozitorijum klubRepozitorijum,
                IMapiranje<Takmicar, TakmicarDto> mapiranje) =>
            {
                if (!JeAdmin(korisnik) && DajKlubId(korisnik) != dto.KlubId)
                    return Results.Forbid();

                var klub = await klubRepozitorijum.DajPoIdAsync(dto.KlubId);
                if (klub == null) return Results.BadRequest("Klub ne postoji.");

                var entitet = mapiranje.UEntitet(dto);
                await repozitorijum.DodajAsync(entitet);
                await repozitorijum.SnimiPromeneAsync();
                return Results.Created($"/takmicari/{entitet.Id}", mapiranje.UDto(entitet));
            }).RequireAuthorization();

            // Admin ili vlasnik kluba kome takmicar pripada
            app.MapPut("/takmicari/{id:int}", async (int id, TakmicarDto dto, ClaimsPrincipal korisnik,
                ITakmicarRepozitorijum repozitorijum, IMapiranje<Takmicar, TakmicarDto> mapiranje) =>
            {
                var takmicar = await repozitorijum.DajPoIdAsync(id);
                if (takmicar == null) return Results.NotFound();

                if (!JeAdmin(korisnik) && DajKlubId(korisnik) != takmicar.KlubId)
                    return Results.Forbid();

                takmicar.Ime = dto.Ime;
                takmicar.Prezime = dto.Prezime;
                takmicar.DatumRodjenja = dto.DatumRodjenja;
                takmicar.Pol = dto.Pol;
                takmicar.Tezina = dto.Tezina;
                takmicar.Pojas = dto.Pojas;

                await repozitorijum.AzurirajAsync(takmicar);
                await repozitorijum.SnimiPromeneAsync();
                return Results.Ok(mapiranje.UDto(takmicar));
            }).RequireAuthorization();

            app.MapDelete("/takmicari/{id:int}", async (int id, ClaimsPrincipal korisnik,
                ITakmicarRepozitorijum repozitorijum) =>
            {
                var takmicar = await repozitorijum.DajPoIdAsync(id);
                if (takmicar == null) return Results.NotFound();

                if (!JeAdmin(korisnik) && DajKlubId(korisnik) != takmicar.KlubId)
                    return Results.Forbid();

                await repozitorijum.ObrisiAsync(id);
                await repozitorijum.SnimiPromeneAsync();
                return Results.NoContent();
            }).RequireAuthorization();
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
