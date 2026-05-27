using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;
using System.IO;
using Diplomski.Prezentacija.Endpoints;
using FluentValidation;
using Diplomski.Aplikacija.Interfejsi;


var builder = WebApplication.CreateBuilder(args);

// Konfiguracija Kestrel servera za dozvolavanje ponovnog korišćenja adrese (razvoj)
builder.WebHost.ConfigureKestrel((context, options) =>
{
    options.ListenLocalhost(5000); // HTTP
    options.ListenLocalhost(5001, listenOptions =>
    {
        listenOptions.UseHttps();
    });
});

// Dodavanje Swagger/OpenAPI za testiranje minimalnog API-ja
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Konfiguracija konekcije: koristimo lokalnu SQLite bazu (datoteka u korenu aplikacije)
var defaultSqlitePath = Path.Combine(builder.Environment.ContentRootPath, "diplomski.db");
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? $"Data Source={defaultSqlitePath}";

// Dodavanje servisa: DbContext i FluentValidation
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connectionString));
// Register validators from aplikacija assembly
builder.Services.AddValidatorsFromAssembly(typeof(Diplomski.Aplikacija.Validacija.KlubValidator).Assembly);
// Register repository implementations
builder.Services.AddScoped<Diplomski.Aplikacija.Interfejsi.IKlubRepozitorijum, Diplomski.Infrastruktura.Repos.KlubRepozitorijum>();
builder.Services.AddScoped<Diplomski.Aplikacija.Interfejsi.ITakmicarRepozitorijum, Diplomski.Infrastruktura.Repos.TakmicarRepozitorijum>();
builder.Services.AddScoped<Diplomski.Aplikacija.Interfejsi.ITurnirRepozitorijum, Diplomski.Infrastruktura.Repos.TurnirRepozitorijum>();
builder.Services.AddScoped<Diplomski.Aplikacija.Interfejsi.ITurnirTakmicarRepozitorijum, Diplomski.Infrastruktura.Repos.TurnirTakmicarRepozitorijum>();
// Application services
builder.Services.AddScoped<ITurnirService, Diplomski.Aplikacija.Servisi.TurnirService>();
// Register mappers
builder.Services.AddSingleton<Diplomski.Prezentacija.Mapiranje.IMapper<Diplomski.Domen.Entiteti.Klub, Diplomski.Aplikacija.DTOs.KlubDto>, Diplomski.Prezentacija.Mapiranje.KlubMapiranje>();
builder.Services.AddSingleton<Diplomski.Prezentacija.Mapiranje.IMapper<Diplomski.Domen.Entiteti.Takmicar, Diplomski.Aplikacija.DTOs.TakmicarDto>, Diplomski.Prezentacija.Mapiranje.TakmicarMapiranje>();
builder.Services.AddSingleton<Diplomski.Prezentacija.Mapiranje.IMapper<Diplomski.Domen.Entiteti.Turnir, Diplomski.Aplikacija.DTOs.TurnirDto>, Diplomski.Prezentacija.Mapiranje.TurnirMapiranje>();
// Register draw service
builder.Services.AddScoped<ITurnirServisZrebanja, Diplomski.Aplikacija.Servisi.TurnirServisZrebanja>();
// Register draw repository
builder.Services.AddScoped<Diplomski.Aplikacija.Interfejsi.IZrebRepozitorijum, Diplomski.Infrastruktura.Repos.ZrebRepozitorijum>();



var app = builder.Build();

// Omoguci Swagger UI u development i za testiranje lokalno
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Diplomski API v1");
        options.RoutePrefix = string.Empty; // Swagger na root-u aplikacije
    });
}

// Minimalni API endpointi za entitete: Klub, Takmicar, Turnir

// Register diagnostics endpoints for testing
app.MapDiagnosticsEndpoints();
app.MapTestDataEndpoints();

// Register endpoints from modules
app.MapKlubEndpoints();
app.MapTakmicarEndpoints();
app.MapTurnirEndpoints();
app.MapEnrollmentEndpoints();

// Takmicar endpointss
// Takmicar endpoints are registered via MapTakmicarEndpoints()

// Turnir endpoints
// Turnir endpoints are registered via MapTurnirEndpoints()

app.Run();
