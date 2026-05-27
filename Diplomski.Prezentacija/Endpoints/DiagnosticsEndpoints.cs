using Diplomski.Infrastruktura.Podaci;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Diplomski.Prezentacija.Endpoints;

public static class DiagnosticsEndpoints
{
    public static void MapDiagnosticsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/diagnostics")
            .WithName("Diagnostics")
            .WithOpenApi();

        group.MapGet("/database-status", GetDatabaseStatus)
            .WithName("Get Database Status")
            .WithDescription("Check database connectivity and seed data")
            .Produces<DatabaseStatusResponse>();

        group.MapGet("/klubovi-count", GetKluboviCount)
            .WithName("Get Klubovi Count")
            .WithDescription("Count of Klubovi in database")
            .Produces<CountResponse>();

        group.MapGet("/takmicari-count", GetTakmicarCount)
            .WithName("Get Takmicari Count")
            .WithDescription("Count of Takmicari in database")
            .Produces<CountResponse>();

        group.MapGet("/turniri-count", GetTurniriCount)
            .WithName("Get Turniri Count")
            .WithDescription("Count of Turniri in database")
            .Produces<CountResponse>();
    }

    private static async Task<IResult> GetDatabaseStatus(ApplicationDbContext context)
    {
        try
        {
            var canConnect = await context.Database.CanConnectAsync();
            if (!canConnect)
                return Results.BadRequest(new { message = "Cannot connect to database" });

            var response = new DatabaseStatusResponse
            {
                IsConnected = true,
                KluboviCount = context.Klubovi.Count(),
                TakmicarCount = context.Takmicari.Count(),
                TurniriCount = context.Turniri.Count(),
                Timestamp = DateTime.UtcNow
            };

            return Results.Ok(response);
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new { message = ex.Message });
        }
    }

    private static async Task<IResult> GetKluboviCount(ApplicationDbContext context)
    {
        try
        {
            var count = await context.Klubovi.CountAsync();
            return Results.Ok(new CountResponse { Count = count, EntityType = "Klubovi" });
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new { message = ex.Message });
        }
    }

    private static async Task<IResult> GetTakmicarCount(ApplicationDbContext context)
    {
        try
        {
            var count = await context.Takmicari.CountAsync();
            return Results.Ok(new CountResponse { Count = count, EntityType = "Takmicari" });
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new { message = ex.Message });
        }
    }

    private static async Task<IResult> GetTurniriCount(ApplicationDbContext context)
    {
        try
        {
            var count = await context.Turniri.CountAsync();
            return Results.Ok(new CountResponse { Count = count, EntityType = "Turniri" });
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new { message = ex.Message });
        }
    }
}

public class DatabaseStatusResponse
{
    public bool IsConnected { get; set; }
    public int KluboviCount { get; set; }
    public int TakmicarCount { get; set; }
    public int TurniriCount { get; set; }
    public DateTime Timestamp { get; set; }
}

public class CountResponse
{
    public int Count { get; set; }
    public string EntityType { get; set; } = string.Empty;
}
