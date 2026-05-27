using Diplomski.Infrastruktura.Podaci;
using Diplomski.Aplikacija.Interfejsi;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Prezentacija.Endpoints;

public static class TestPodaciEndpoints
{
    public static void MapTestPodaciEndpoints(this WebApplication app)
    {
        var grupa = app.MapGroup("/api/test-data")
            .WithName("Test Podaci");

        grupa.MapGet("/klubovi", DajSveKlubove)
            .WithName("Daj Sve Klubove")
            .WithDescription("Preuzmi sve klubove iz baze")
            .Produces<IEnumerable<object>>();

        grupa.MapGet("/takmicari", DajSveTakmicara)
            .WithName("Daj Sve Takmicara")
            .WithDescription("Preuzmi sve takmicara iz baze")
            .Produces<IEnumerable<object>>();

        grupa.MapGet("/turniri", DajSveTurnire)
            .WithName("Daj Sve Turnire")
            .WithDescription("Preuzmi sve turnire iz baze")
            .Produces<IEnumerable<object>>();

        grupa.MapGet("/seed-status", DajStatusSemenja)
            .WithName("Daj Status Semenja")
            .WithDescription("Proveri da li je baza popunjena test podacima")
            .Produces<OdgovorStatusaSemenja>();
    }

    private static async Task<IResult> DajSveKlubove(IKlubRepozitorijum klubRepozitorijum)
    {
        try
        {
            var klubovi = await klubRepozitorijum.DajSveAsync();
            return Results.Ok(klubovi);
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new { poruka = ex.Message, detalji = ex.InnerException?.Message });
        }
    }

    private static async Task<IResult> DajSveTakmicara(ITakmicarRepozitorijum takmicarRepozitorijum)
    {
        try
        {
            var takmicari = await takmicarRepozitorijum.DajSveAsync();
            return Results.Ok(takmicari);
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new { poruka = ex.Message, detalji = ex.InnerException?.Message });
        }
    }

    private static async Task<IResult> DajSveTurnire(ITurnirRepozitorijum turnirRepozitorijum)
    {
        try
        {
            var turniri = await turnirRepozitorijum.DajSveAsync();
            return Results.Ok(turniri);
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new { poruka = ex.Message, detalji = ex.InnerException?.Message });
        }
    }

    private static async Task<IResult> DajStatusSemenja(
        IKlubRepozitorijum klubRepozitorijum,
        ITakmicarRepozitorijum takmicarRepozitorijum,
        ITurnirRepozitorijum turnirRepozitorijum)
    {
        try
        {
            var brojKlubova = (await klubRepozitorijum.DajSveAsync()).Count();
            var brojTakmicara = (await takmicarRepozitorijum.DajSveAsync()).Count();
            var brojTurnira = (await turnirRepozitorijum.DajSveAsync()).Count();

            var odgovor = new OdgovorStatusaSemenja
            {
                JeSemeno = brojKlubova > 0 || brojTakmicara > 0 || brojTurnira > 0,
                BrojKlubova = brojKlubova,
                BrojTakmicara = brojTakmicara,
                BrojTurnira = brojTurnira,
                VremeZapisa = DateTime.UtcNow
            };

            return Results.Ok(odgovor);
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new { poruka = ex.Message, detalji = ex.InnerException?.Message });
        }
    }
}

public class OdgovorStatusaSemenja
{
    public bool JeSemeno { get; set; }
    public int BrojKlubova { get; set; }
    public int BrojTakmicara { get; set; }
    public int BrojTurnira { get; set; }
    public DateTime VremeZapisa { get; set; }
}
