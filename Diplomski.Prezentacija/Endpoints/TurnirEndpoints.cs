using Diplomski.Aplikacija.DTOs;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Prezentacija.Endpoints
{
    public static class TurnirEndpoints
    {
        public static void MapTurnirEndpoints(this WebApplication app)
        {
            app.MapGet("/turniri", async (Diplomski.Aplikacija.Interfejsi.ITurnirRepozitorijum repo, Diplomski.Prezentacija.Mapiranje.IMapper<Diplomski.Domen.Entiteti.Turnir, TurnirDto> mapper) =>
            {
                var turniri = await repo.DajSveAsync();
                var dto = turniri.Select(t => mapper.ToDto(t));
                return Results.Ok(dto);
            });

            app.MapGet("/turniri/{id:int}", async (int id, Diplomski.Aplikacija.Interfejsi.ITurnirRepozitorijum repo, Diplomski.Prezentacija.Mapiranje.IMapper<Diplomski.Domen.Entiteti.Turnir, TurnirDto> mapper) =>
            {
                var turnir = await repo.DajPoIdAsync(id);
                if (turnir == null) return Results.NotFound();
                return Results.Ok(mapper.ToDto(turnir));
            });

            app.MapPost("/turniri", async (TurnirDto dto, Diplomski.Aplikacija.Interfejsi.ITurnirRepozitorijum repo, Diplomski.Prezentacija.Mapiranje.IMapper<Diplomski.Domen.Entiteti.Turnir, TurnirDto> mapper) =>
            {
                var entitet = mapper.ToEntity(dto);
                await repo.DodajAsync(entitet);
                await repo.SnimiPromeneAsync();
                return Results.Created($"/turniri/{entitet.Id}", mapper.ToDto(entitet));
            });
        }
    }
}
