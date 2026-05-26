using Diplomski.Aplikacija.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Prezentacija.Endpoints
{
    public static class TakmicarEndpoints
    {
        public static void MapTakmicarEndpoints(this WebApplication app)
        {
            app.MapGet("/takmicari", async (Diplomski.Aplikacija.Interfejsi.ITakmicarRepozitorijum repo, Diplomski.Prezentacija.Mapiranje.IMapper<Diplomski.Domen.Entiteti.Takmicar, TakmicarDto> mapper) =>
            {
                var takmicari = await repo.DajSveAsync();
                var dto = takmicari.Select(t => mapper.ToDto(t));
                return Results.Ok(dto);
            });

            app.MapGet("/takmicari/{id:int}", async (int id, Diplomski.Aplikacija.Interfejsi.ITakmicarRepozitorijum repo, Diplomski.Prezentacija.Mapiranje.IMapper<Diplomski.Domen.Entiteti.Takmicar, TakmicarDto> mapper) =>
            {
                var t = await repo.DajPoIdAsync(id);
                if (t == null) return Results.NotFound();
                return Results.Ok(mapper.ToDto(t));
            });

            app.MapPost("/takmicari", async (TakmicarDto dto, Diplomski.Aplikacija.Interfejsi.ITakmicarRepozitorijum repo, Diplomski.Aplikacija.Interfejsi.IKlubRepozitorijum klubRepo, Diplomski.Prezentacija.Mapiranje.IMapper<Diplomski.Domen.Entiteti.Takmicar, TakmicarDto> mapper) =>
            {
                var klub = await klubRepo.DajPoIdAsync(dto.KlubId);
                if (klub == null) return Results.BadRequest("Klub ne postoji");

                var entitet = mapper.ToEntity(dto);
                await repo.DodajAsync(entitet);
                await repo.SnimiPromeneAsync();
                return Results.Created($"/takmicari/{entitet.Id}", mapper.ToDto(entitet));
            });
        }
    }
}
