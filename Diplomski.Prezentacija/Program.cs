using Diplomski.Aplikacija.DTOs;
// AutoMapper uklonjen - koristi se manualno mapiranje
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;
using Diplomski.Prezentacija.Endpoints;
using Diplomski.Aplikacija.Validacija;
using FluentValidation;
using System.Linq;
using System.Net.Mail;


var builder = WebApplication.CreateBuilder(args);

// Dodavanje Swagger/OpenAPI za testiranje minimalnog API-ja
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Konfiguracija konekcije za LocalDB - promeniti po potrebi
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Server=(localdb)\\mssqllocaldb;Database=DiplomskiDemoDb;Trusted_Connection=True;MultipleActiveResultSets=true";

// Dodavanje servisa: DbContext i FluentValidation
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
// Register validators from aplikacija assembly
builder.Services.AddValidatorsFromAssembly(typeof(Diplomski.Aplikacija.Validacija.KlubValidator).Assembly);
// Register repository implementations
builder.Services.AddScoped<Diplomski.Aplikacija.Interfejsi.IKlubRepozitorijum, Diplomski.Infrastruktura.Repos.KlubRepozitorijum>();
builder.Services.AddScoped<Diplomski.Aplikacija.Interfejsi.ITakmicarRepozitorijum, Diplomski.Infrastruktura.Repos.TakmicarRepozitorijum>();
builder.Services.AddScoped<Diplomski.Aplikacija.Interfejsi.ITurnirRepozitorijum, Diplomski.Infrastruktura.Repos.TurnirRepozitorijum>();
builder.Services.AddScoped<Diplomski.Aplikacija.Interfejsi.ITurnirTakmicarRepozitorijum, Diplomski.Infrastruktura.Repos.TurnirTakmicarRepozitorijum>();
// Application services
builder.Services.AddScoped<Diplomski.Aplikacija.Servisi.ITurnirService, Diplomski.Aplikacija.Servisi.TurnirService>();
// Register mappers
builder.Services.AddSingleton<Diplomski.Prezentacija.Mapiranje.IMapper<Diplomski.Domen.Entiteti.Klub, Diplomski.Aplikacija.DTOs.KlubDto>, Diplomski.Prezentacija.Mapiranje.KlubMapiranje>();
builder.Services.AddSingleton<Diplomski.Prezentacija.Mapiranje.IMapper<Diplomski.Domen.Entiteti.Takmicar, Diplomski.Aplikacija.DTOs.TakmicarDto>, Diplomski.Prezentacija.Mapiranje.TakmicarMapiranje>();
builder.Services.AddSingleton<Diplomski.Prezentacija.Mapiranje.IMapper<Diplomski.Domen.Entiteti.Turnir, Diplomski.Aplikacija.DTOs.TurnirDto>, Diplomski.Prezentacija.Mapiranje.TurnirMapiranje>();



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

// Register endpoints from modules
app.MapKlubEndpoints();
app.MapTakmicarEndpoints();
app.MapTurnirEndpoints();
app.MapEnrollmentEndpoints();

// Takmicar endpoints
// Takmicar endpoints are registered via MapTakmicarEndpoints()

// Turnir endpoints
// Turnir endpoints are registered via MapTurnirEndpoints()

app.Run();
