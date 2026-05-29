using System.Text.Json.Serialization;
using Diplomski.Prezentacija;
using Diplomski.Prezentacija.Extensions;
using Serilog;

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
        .WriteTo.File("logs/diplomski-.log", rollingInterval: RollingInterval.Day));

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
    builder.Services.DodajKors();
    builder.Services.DodajRepozitorijume();
    builder.Services.DodajServise();
    builder.Services.DodajMapiranje();
    builder.Services.DodajOgranicavanjeBrzine();
    builder.Services.DodajKompresijuOdgovora();
    builder.Services.DodajRukovanjeGreskama();

    var app = builder.Build();

    await app.SeedujBazuAsync();

    app.UseExceptionHandler();

    if (!app.Environment.IsDevelopment())
        app.UseHttpsRedirection();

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
