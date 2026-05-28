using System.Text;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Prezentacija;
using Diplomski.Infrastruktura.Podaci;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Diplomski.Prezentacija.Endpoints;
using Diplomski.Domen.Entiteti;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel((context, opcije) =>
{
    opcije.ListenLocalhost(5000);
    opcije.ListenLocalhost(5001, listenOpcije =>
    {
        listenOpcije.UseHttps();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opcije =>
{
    opcije.SchemaFilter<EnumiKaoStringFilter>();
});

builder.Services.ConfigureHttpJsonOptions(opcije =>
{
    opcije.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    opcije.SerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

var jwtKljuc = builder.Configuration["Jwt:Kljuc"]!;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opcije =>
    {
        opcije.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Izdavac"],
            ValidAudience = builder.Configuration["Jwt:Primalac"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKljuc))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(opcije =>
{
    opcije.AddDefaultPolicy(polisa =>
    {
        polisa.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var putanjaSqlite = Path.Combine(builder.Environment.ContentRootPath, "diplomski.db");
var konekcioniString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(konekcioniString))
    konekcioniString = $"Data Source={putanjaSqlite}";

builder.Services.AddDbContext<ApplicationDbContext>(opcije => opcije.UseSqlite(konekcioniString)
    // Seed turnira koristi relativne datume (DateTime.Today), pa se model "menja" svakog dana.
    // Time se izbegava lazno PendingModelChangesWarning pri Migrate().
    .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning)));
builder.Services.AddValidatorsFromAssembly(typeof(Diplomski.Aplikacija.Validacija.KlubValidator).Assembly);

builder.Services.AddScoped<IKlubRepozitorijum, Diplomski.Infrastruktura.Repos.KlubRepozitorijum>();
builder.Services.AddScoped<ITakmicarRepozitorijum, Diplomski.Infrastruktura.Repos.TakmicarRepozitorijum>();
builder.Services.AddScoped<ITurnirRepozitorijum, Diplomski.Infrastruktura.Repos.TurnirRepozitorijum>();
builder.Services.AddScoped<ITurnirTakmicarRepozitorijum, Diplomski.Infrastruktura.Repos.TurnirTakmicarRepozitorijum>();
builder.Services.AddScoped<IKorisnikRepozitorijum, Diplomski.Infrastruktura.Repos.KorisnikRepozitorijum>();

builder.Services.AddScoped<ITurnirServis, Diplomski.Aplikacija.Servisi.TurnirServis>();
builder.Services.AddScoped<IAuthServis, Diplomski.Aplikacija.Servisi.AuthServis>();

builder.Services.AddSingleton<Diplomski.Prezentacija.Mapiranje.IMapiranje<Klub, Diplomski.Aplikacija.DTOs.KlubDto>, Diplomski.Prezentacija.Mapiranje.KlubMapiranje>();
builder.Services.AddSingleton<Diplomski.Prezentacija.Mapiranje.IMapiranje<Takmicar, Diplomski.Aplikacija.DTOs.TakmicarDto>, Diplomski.Prezentacija.Mapiranje.TakmicarMapiranje>();
builder.Services.AddSingleton<Diplomski.Prezentacija.Mapiranje.IMapiranje<Turnir, Diplomski.Aplikacija.DTOs.TurnirDto>, Diplomski.Prezentacija.Mapiranje.TurnirMapiranje>();

builder.Services.AddScoped<ITurnirServisZrebanja, Diplomski.Aplikacija.Servisi.TurnirServisZrebanja>();
builder.Services.AddScoped<IZrebRepozitorijum, Diplomski.Infrastruktura.Repos.ZrebRepozitorijum>();
builder.Services.AddScoped<IMecZrebanjaRepozitorijum, Diplomski.Infrastruktura.Repos.MecZrebanjaRepozitorijum>();

builder.Services.AddScoped<ISezonaRepozitorijum, Diplomski.Infrastruktura.Repos.SezonaRepozitorijum>();
builder.Services.AddScoped<IUzrasnaKategorijaRepozitorijum, Diplomski.Infrastruktura.Repos.UzrasnaKategorijaRepozitorijum>();
builder.Services.AddScoped<ITezinskaKategorijaRepozitorijum, Diplomski.Infrastruktura.Repos.TezinskaKategorijaRepozitorijum>();
builder.Services.AddScoped<IKataKategorijaRepozitorijum, Diplomski.Infrastruktura.Repos.KataKategorijaRepozitorijum>();

var app = builder.Build();

using (var opseg = app.Services.CreateScope())
{
    var baza = opseg.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    baza.Database.Migrate();

    var korisnikRepo = opseg.ServiceProvider.GetRequiredService<IKorisnikRepozitorijum>();

    // Seed admin korisnik
    var adminIme = app.Configuration["Admin:KorisnikIme"]!;
    var adminLozinka = app.Configuration["Admin:Lozinka"]!;
    if (!await korisnikRepo.PostojiKorisnikImeAsync(adminIme))
    {
        await korisnikRepo.DodajAsync(new Korisnik
        {
            KorisnikIme = adminIme,
            LozinkaHash = BCrypt.Net.BCrypt.HashPassword(adminLozinka),
            Uloga = Uloga.Admin
        });
        await korisnikRepo.SnimiPromeneAsync();
    }

    // Seed Judo Klub Beograda korisnik (KlubId = 1)
    var judoIme = app.Configuration["JudoKlubBeograda:KorisnikIme"]!;
    var judoLozinka = app.Configuration["JudoKlubBeograda:Lozinka"]!;
    if (!await korisnikRepo.PostojiKorisnikImeAsync(judoIme))
    {
        await korisnikRepo.DodajAsync(new Korisnik
        {
            KorisnikIme = judoIme,
            LozinkaHash = BCrypt.Net.BCrypt.HashPassword(judoLozinka),
            Uloga = Uloga.Klub,
            KlubId = 1
        });
        await korisnikRepo.SnimiPromeneAsync();
    }

    // Seed SKS kategorijskog sistema (sezona 2025/2026) ako jos ne postoji
    SksSeed.Seed(baza);
}

// Seed demo Kup turnira sa generisanim zebom (UToku) za testiranje
await DemoZrebSeed.SeedAsync(app.Services);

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

app.UseAuthentication();
app.UseAuthorization();

app.MapTestPodaciEndpoints();

app.MapAuthEndpoints();
app.MapAdminEndpoints();

app.MapStatistikeEndpoints();

app.MapKlubEndpoints();
app.MapTakmicarEndpoints();
app.MapTurnirEndpoints();
app.MapPrijaveEndpoints();
app.MapSksEndpoints();

app.Run();
