using System.Security.Claims;
using Diplomski.Aplikacija.DTOs;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Prezentacija.Mapiranje;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Prezentacija.Endpoints
{
    public static class KlubEndpoints
    {
        public static void MapKlubEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/klubovi", async (int stranica, int velicinaStranice, IKlubRepozitorijum repozitorijum, IMapiranje<Klub, KlubDto> mapiranje) =>
            {
                if (stranica < 1) stranica = 1;
                if (velicinaStranice < 1 || velicinaStranice > 100) velicinaStranice = 20;
                var svi = await repozitorijum.DajSveAsync();
                var lista = svi.ToList();
                var stavke = lista.Skip((stranica - 1) * velicinaStranice).Take(velicinaStranice).Select(k => mapiranje.UDto(k));
                return Results.Ok(new PaginiraniOdgovor<KlubDto> { Stavke = stavke, Ukupno = lista.Count, Stranica = stranica, VelicinaStranice = velicinaStranice });
            }).RequireAuthorization();

            app.MapGet("/klubovi/{id:int}", async (int id, IKlubRepozitorijum repozitorijum, IMapiranje<Klub, KlubDto> mapiranje) =>
            {
                var klub = await repozitorijum.DajPoIdAsync(id);
                if (klub == null) return Results.NotFound();
                return Results.Ok(mapiranje.UDto(klub));
            }).RequireAuthorization();

            // Samo admin — registracija kreira Klub automatski
            app.MapPost("/klubovi", async (KlubDto dto, IKlubRepozitorijum repozitorijum, IMapiranje<Klub, KlubDto> mapiranje) =>
            {
                var entitet = mapiranje.UEntitet(dto);
                await repozitorijum.DodajAsync(entitet);
                await repozitorijum.SnimiPromeneAsync();
                return Results.Created($"/klubovi/{entitet.Id}", mapiranje.UDto(entitet));
            }).RequireAuthorization(p => p.RequireRole("Admin")).WithValidation<KlubDto>();

            // Admin ili vlasnik kluba
            app.MapPut("/klubovi/{id:int}", async (int id, KlubDto dto, ClaimsPrincipal korisnik,
                IKlubRepozitorijum repozitorijum, IMapiranje<Klub, KlubDto> mapiranje) =>
            {
                var klub = await repozitorijum.DajPoIdAsync(id);
                if (klub == null) return Results.NotFound();

                if (!JeAdmin(korisnik) && DajKlubId(korisnik) != id)
                    return Results.Forbid();

                klub.Naziv = dto.Naziv;
                klub.Grad = dto.Grad;
                klub.Drzava = dto.Drzava;
                klub.Adresa = dto.Adresa;
                klub.PostanskiBroj = dto.PostanskiBroj;
                klub.BrojTelefona = dto.BrojTelefona;
                klub.Email = dto.Email;
                klub.Trener = dto.Trener;

                await repozitorijum.AzurirajAsync(klub);
                await repozitorijum.SnimiPromeneAsync();
                return Results.Ok(mapiranje.UDto(klub));
            }).RequireAuthorization().WithValidation<KlubDto>();

            app.MapDelete("/klubovi/{id:int}", async (int id, ClaimsPrincipal korisnik, IKlubRepozitorijum repozitorijum) =>
            {
                if (!JeAdmin(korisnik))
                    return Results.Forbid();

                var klub = await repozitorijum.DajPoIdAsync(id);
                if (klub == null) return Results.NotFound();

                await repozitorijum.ObrisiAsync(id);
                await repozitorijum.SnimiPromeneAsync();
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
