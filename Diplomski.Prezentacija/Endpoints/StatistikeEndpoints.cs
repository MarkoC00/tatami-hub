using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Prezentacija.Endpoints
{
    public static class StatistikeEndpoints
    {
        public static void MapStatistikeEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/statistike", async (
                ITurnirRepozitorijum turnirRepo,
                IKlubRepozitorijum klubRepo,
                ITakmicarRepozitorijum takmicarRepo) =>
            {
                var turniri    = await turnirRepo.DajSveAsync();
                var klubovi    = await klubRepo.DajSveAsync();
                var takmicari  = await takmicarRepo.DajSveAsync();

                return Results.Ok(new
                {
                    aktivniTurniri   = turniri.Count(t => t.Status == StatusTurnira.Aktivan),
                    ukupnoKlubova    = klubovi.Count(),
                    ukupnoTakmicara  = takmicari.Count()
                });
            });
        }
    }
}
