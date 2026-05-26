using Diplomski.Aplikacija.DTOs;
using Microsoft.AspNetCore.Builder;

namespace Diplomski.Prezentacija.Endpoints
{
    public static class EnrollmentEndpoints
    {
        public static void MapEnrollmentEndpoints(this WebApplication app)
        {
            // Prijava takmicara na turnir
            app.MapPost("/turniri/{turnirId:int}/prijava", async (int turnirId, int takmicarId, Diplomski.Domen.Entiteti.TipPrijave tipPrijave,
                Diplomski.Aplikacija.Interfejsi.ITurnirRepozitorijum turnirRepo,
                Diplomski.Aplikacija.Interfejsi.ITakmicarRepozitorijum takmicarRepo,
                Diplomski.Aplikacija.Interfejsi.ITurnirTakmicarRepozitorijum prijavaRepo,
                Diplomski.Aplikacija.Servisi.ITurnirService turnirService) =>
            {
                var turnir = await turnirRepo.DajPoIdAsync(turnirId);
                if (turnir == null) return Results.NotFound("Turnir ne postoji");

                var takmicar = await takmicarRepo.DajPoIdAsync(takmicarId);
                if (takmicar == null) return Results.NotFound("Takmicar ne postoji");

                var moze = await turnirService.MozeLiTakmicarDaSePrijavi(turnirId, takmicarId);
                if (!moze) return Results.BadRequest("Takmicar ne moze biti prijavljen");

                var prijava = new Diplomski.Domen.Entiteti.TurnirTakmicar { TurnirId = turnirId, TakmicarId = takmicarId, TipPrijave = tipPrijave };
                await prijavaRepo.DodajAsync(prijava);
                await prijavaRepo.SnimiPromeneAsync();
                return Results.Created($"/turniri/{turnirId}/prijava/{prijava.Id}", prijava);
            });

            app.MapGet("/turniri/{turnirId:int}/prijave", async (int turnirId, Diplomski.Aplikacija.Interfejsi.ITurnirTakmicarRepozitorijum prijavaRepo) =>
            {
                var prijave = await prijavaRepo.DajSveAsync();
                var filtrirane = prijave.Where(pt => pt.TurnirId == turnirId);
                return Results.Ok(filtrirane);
            });
        }
    }
}
