using Diplomski.Aplikacija.DTOs;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Microsoft.AspNetCore.Authorization;

namespace Diplomski.Prezentacija.Endpoints
{
    public static class AdminEndpoints
    {
        public static void MapAdminEndpoints(this WebApplication app)
        {
            var grupa = app.MapGroup("/admin").RequireAuthorization(p => p.RequireRole("Admin"));

            grupa.MapGet("/turniri/zahtevi", async (
                ITurnirRepozitorijum repozitorijum,
                Mapiranje.IMapiranje<Turnir, TurnirDto> mapiranje) =>
            {
                var svi = await repozitorijum.DajSveAsync();
                var zahtevi = svi
                    .Where(t => t.Status == StatusTurnira.NaCekanju || t.Status == StatusTurnira.Odbijen)
                    .Select(t => mapiranje.UDto(t));
                return Results.Ok(zahtevi);
            });

            grupa.MapPost("/turniri/{id:int}/odobri", async (int id, ITurnirRepozitorijum repozitorijum) =>
            {
                var turnir = await repozitorijum.DajPoIdAsync(id);
                if (turnir == null) return Results.NotFound();
                if (turnir.Status == StatusTurnira.Aktivan)
                    return Results.BadRequest("Turnir je već odobren.");

                turnir.Status = StatusTurnira.Aktivan;
                await repozitorijum.AzurirajAsync(turnir);
                await repozitorijum.SnimiPromeneAsync();
                return Results.NoContent();
            });

            grupa.MapPost("/turniri/{id:int}/odbij", async (int id, ITurnirRepozitorijum repozitorijum) =>
            {
                var turnir = await repozitorijum.DajPoIdAsync(id);
                if (turnir == null) return Results.NotFound();
                if (turnir.Status == StatusTurnira.Aktivan)
                    return Results.BadRequest("Odobren turnir ne može biti odbijen.");

                turnir.Status = StatusTurnira.Odbijen;
                await repozitorijum.AzurirajAsync(turnir);
                await repozitorijum.SnimiPromeneAsync();
                return Results.NoContent();
            });
        }
    }
}
