using Diplomski.Aplikacija.DTOs;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Diplomski.Prezentacija.Endpoints
{
    public static class KlubEndpoints
    {
        public static void MapKlubEndpoints(this WebApplication app)
        {
            app.MapGet("/klubovi", async (Diplomski.Aplikacija.Interfejsi.IKlubRepozitorijum repo, Diplomski.Prezentacija.Mapiranje.IMapper<Diplomski.Domen.Entiteti.Klub, KlubDto> mapper) =>
            {
                var klubovi = await repo.DajSveAsync();
                var dto = klubovi.Select(k => mapper.ToDto(k));
                return Results.Ok(dto);
            });

            app.MapGet("/klubovi/{id:int}", async (int id, Diplomski.Aplikacija.Interfejsi.IKlubRepozitorijum repo, Diplomski.Prezentacija.Mapiranje.IMapper<Diplomski.Domen.Entiteti.Klub, KlubDto> mapper) =>
            {
                var klub = await repo.DajPoIdAsync(id);
                if (klub == null) return Results.NotFound();
                return Results.Ok(mapper.ToDto(klub));
            });

            app.MapPost("/klubovi", async (KlubDto dto, Diplomski.Aplikacija.Interfejsi.IKlubRepozitorijum repo, Diplomski.Prezentacija.Mapiranje.IMapper<Diplomski.Domen.Entiteti.Klub, KlubDto> mapper) =>
            {
                var entitet = mapper.ToEntity(dto);
                await repo.DodajAsync(entitet);
                await repo.SnimiPromeneAsync();
                return Results.Created($"/klubovi/{entitet.Id}", mapper.ToDto(entitet));
            });
        }
    }
}
