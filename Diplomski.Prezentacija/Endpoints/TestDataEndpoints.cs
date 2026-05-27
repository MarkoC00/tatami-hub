using Diplomski.Infrastruktura.Podaci;
using Diplomski.Aplikacija.Interfejsi;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Prezentacija.Endpoints;

public static class TestDataEndpoints
{
    public static void MapTestDataEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/test-data")
            .WithName("Test Data")
            .WithOpenApi();

        group.MapGet("/klubovi", GetAllKlubovi)
            .WithName("Get All Klubovi")
            .WithDescription("Retrieve all klubovi from database")
            .Produces<IEnumerable<object>>();

        group.MapGet("/takmicari", GetAllTakmicari)
            .WithName("Get All Takmicari")
            .WithDescription("Retrieve all takmicari from database")
            .Produces<IEnumerable<object>>();

        group.MapGet("/turniri", GetAllTurniri)
            .WithName("Get All Turniri")
            .WithDescription("Retrieve all turniri from database")
            .Produces<IEnumerable<object>>();

        group.MapGet("/seed-status", GetSeedStatus)
            .WithName("Get Seed Status")
            .WithDescription("Check if database has been seeded with test data")
            .Produces<SeedStatusResponse>();
    }

    private static async Task<IResult> GetAllKlubovi(IKlubRepozitorijum klubRepo)
    {
        try
        {
            var klubovi = await klubRepo.GetAllAsync();
            return Results.Ok(klubovi);
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new { message = ex.Message, details = ex.InnerException?.Message });
        }
    }

    private static async Task<IResult> GetAllTakmicari(ITakmicarRepozitorijum takmicarRepo)
    {
        try
        {
            var takmicari = await takmicarRepo.GetAllAsync();
            return Results.Ok(takmicari);
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new { message = ex.Message, details = ex.InnerException?.Message });
        }
    }

    private static async Task<IResult> GetAllTurniri(ITurnirRepozitorijum turnirRepo)
    {
        try
        {
            var turniri = await turnirRepo.GetAllAsync();
            return Results.Ok(turniri);
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new { message = ex.Message, details = ex.InnerException?.Message });
        }
    }

    private static async Task<IResult> GetSeedStatus(
        IKlubRepozitorijum klubRepo,
        ITakmicarRepozitorijum takmicarRepo,
        ITurnirRepozitorijum turnirRepo)
    {
        try
        {
            var kluboviCount = (await klubRepo.GetAllAsync()).Count();
            var takmicarCount = (await takmicarRepo.GetAllAsync()).Count();
            var turniriCount = (await turnirRepo.GetAllAsync()).Count();

            var response = new SeedStatusResponse
            {
                IsSeeded = kluboviCount > 0 || takmicarCount > 0 || turniriCount > 0,
                KluboviCount = kluboviCount,
                TakmicarCount = takmicarCount,
                TurniriCount = turniriCount,
                Timestamp = DateTime.UtcNow
            };

            return Results.Ok(response);
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new { message = ex.Message, details = ex.InnerException?.Message });
        }
    }
}

public class SeedStatusResponse
{
    public bool IsSeeded { get; set; }
    public int KluboviCount { get; set; }
    public int TakmicarCount { get; set; }
    public int TurniriCount { get; set; }
    public DateTime Timestamp { get; set; }
}
