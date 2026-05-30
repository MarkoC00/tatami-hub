using System.Text.Json.Serialization;
using Diplomski.Prezentacija;
using Diplomski.Prezentacija.Extensions;
using Serilog;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((ctx, services, config) => config
        .ReadFrom.Configuration(ctx.Configuration)
        .ReadFrom.Services(services)
        .MinimumLevel.Information()
        .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
        .MinimumLevel.Override("Microsoft.EntityFrameworkCore", Serilog.Events.LogEventLevel.Warning)
        .WriteTo.Console()
        .WriteTo.Async(a => a.File("logs/diplomski-.log", rollingInterval: RollingInterval.Day)));

    builder.WebHost.ConfigureKestrel((context, opcije) =>
    {
        opcije.ListenLocalhost(5000);
        opcije.ListenLocalhost(5001, listenOpcije => listenOpcije.UseHttps());
    });

    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(opcije => opcije.SchemaFilter<EnumiKaoStringFilter>());
    builder.Services.ConfigureHttpJsonOptions(opcije =>
    {
        opcije.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
        opcije.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

    builder.Services.DodajBazuPodataka(builder.Configuration, builder.Environment);
    builder.Services.DodajAutentikaciju(builder.Configuration);
    builder.Services.DodajKors(builder.Configuration);
    builder.Services.DodajRepozitorijume();
    builder.Services.DodajServise();
    builder.Services.DodajMapiranje();
    builder.Services.DodajOgranicavanjeBrzine();
    builder.Services.DodajKompresijuOdgovora();
    builder.Services.DodajRukovanjeGreskama();
    builder.Services.DodajVerzionisanje();
    builder.Services.DodajTelemetriju(builder.Configuration);

    var app = builder.Build();

    await app.SeedujBazuAsync();

    app.UseExceptionHandler();

    app.UseHttpsRedirection();

    app.Use(async (ctx, next) =>
    {
        ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
        ctx.Response.Headers["X-Frame-Options"] = "DENY";
        ctx.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        ctx.Response.Headers["Content-Security-Policy"] = "default-src 'self'; frame-ancestors 'none';";
        if (app.Environment.IsProduction())
            ctx.Response.Headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains";
        await next();
    });

    app.UseResponseCompression();
    app.UseSerilogRequestLogging();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(opcije =>
        {
            opcije.SwaggerEndpoint("/swagger/v1/swagger.json", "Diplomski API v1");
            opcije.RoutePrefix = string.Empty;
        });
    }

    app.UseCors();
    app.UseRateLimiter();
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapZdraveljeEndpoint();
    app.MapSveEndpoints();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Aplikacija se srušila pri pokretanju");
}
finally
{
    Log.CloseAndFlush();
}
