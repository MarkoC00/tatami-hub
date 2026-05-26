using Diplomski.Aplikacija.DTOs;
using Diplomski.Aplikacija.Interfejsi;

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

            // Delete/clear persisted draw
            app.MapDelete("/turniri/{id:int}/draw", async (int id, Diplomski.Aplikacija.Interfejsi.IZrebRepozitorijum zrebRepo) =>
            {
                var draw = await zrebRepo.DajPoTurniruAsync(id);
                if (draw == null) return Results.NotFound();
                await zrebRepo.ObrisiAsync(draw.Id);
                await zrebRepo.SnimiPromeneAsync();
                return Results.NoContent();
            });

            app.MapGet("/turniri/{id:int}", async (int id, Diplomski.Aplikacija.Interfejsi.ITurnirRepozitorijum repo, Diplomski.Prezentacija.Mapiranje.IMapper<Diplomski.Domen.Entiteti.Turnir, TurnirDto> mapper) =>
            {
                var turnir = await repo.DajPoIdAsync(id);
                if (turnir == null) return Results.NotFound();
                return Results.Ok(mapper.ToDto(turnir));
            });

            // Draw endpoint
            app.MapPost("/turniri/{id:int}/zreb", async (int id, ITurnirServisZrebanja zrebService) =>
            {
                var draw = await zrebService.NapraviZrebAsync(id);
                return Results.Ok(draw);
            });

            // Retrieve persisted draw
            app.MapGet("/turniri/{id:int}/draw", async (int id, Diplomski.Aplikacija.Interfejsi.IZrebRepozitorijum zrebRepo) =>
            {
                var zreb = await zrebRepo.DajPoTurniruAsync(id);
                if (zreb == null) return Results.NotFound();

                var dto = new Diplomski.Aplikacija.DTOs.RezultatiZrebaDto
                {
                    TurnirId = zreb.TurnirId,
                    Napravljeno = zreb.CreatedAt,
                    Kategorije = zreb.Kategorije?.Select(c => new Diplomski.Aplikacija.DTOs.ZrebKategorijaDto
                    {
                        Naziv = c.Naziv,
                        Prijave = c.Prijave?.OrderBy(e => e.Pozicija).Select(e => new Diplomski.Aplikacija.DTOs.ZrebDto { Pozicija = e.Pozicija, TakmicarId = e.TakmicarId, Ime = e.Takmicar?.Ime, Prezime = e.Takmicar?.Prezime }).ToList() ?? new List<Diplomski.Aplikacija.DTOs.ZrebDto>()
                    }).ToList() ?? new List<Diplomski.Aplikacija.DTOs.ZrebKategorijaDto>()
                };

                return Results.Ok(dto);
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
