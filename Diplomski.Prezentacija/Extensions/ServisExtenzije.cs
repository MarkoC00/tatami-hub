using System.Text;
using System.Threading.RateLimiting;
using Diplomski.Aplikacija.DTOs;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Aplikacija.Servisi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Diplomski.Infrastruktura.Repos;
using Diplomski.Prezentacija.Mapiranje;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;

namespace Diplomski.Prezentacija.Extensions;

internal static class ServisExtenzije
{
    internal static IServiceCollection DodajBazuPodataka(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        var putanjaSqlite = Path.Combine(environment.ContentRootPath, "diplomski.db");
        var konekcioniString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(konekcioniString))
            konekcioniString = $"Data Source={putanjaSqlite}";

        services.AddDbContext<ApplicationDbContext>(opcije => opcije.UseSqlite(konekcioniString)
            // Seed turnira koristi relativne datume (DateTime.Today), pa se model "menja" svakog dana.
            // Time se izbegava lazno PendingModelChangesWarning pri Migrate().
            .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning)));
        services.AddValidatorsFromAssembly(typeof(Diplomski.Aplikacija.Validacija.KlubValidator).Assembly);

        return services;
    }

    internal static IServiceCollection DodajAutentikaciju(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtKljuc = configuration["Jwt:Kljuc"]!;
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opcije =>
            {
                opcije.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Izdavac"],
                    ValidAudience = configuration["Jwt:Primalac"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKljuc))
                };
            });
        services.AddAuthorization();

        return services;
    }

    internal static IServiceCollection DodajKors(this IServiceCollection services)
    {
        services.AddCors(opcije =>
        {
            opcije.AddDefaultPolicy(polisa =>
            {
                polisa.WithOrigins("http://localhost:4200")
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
        });

        return services;
    }

    internal static IServiceCollection DodajRepozitorijume(this IServiceCollection services)
    {
        services.AddScoped<IKlubRepozitorijum, KlubRepozitorijum>();
        services.AddScoped<ITakmicarRepozitorijum, TakmicarRepozitorijum>();
        services.AddScoped<ITurnirRepozitorijum, TurnirRepozitorijum>();
        services.AddScoped<ITurnirTakmicarRepozitorijum, TurnirTakmicarRepozitorijum>();
        services.AddScoped<IKorisnikRepozitorijum, KorisnikRepozitorijum>();
        services.AddScoped<IZrebRepozitorijum, ZrebRepozitorijum>();
        services.AddScoped<IMecZrebanjaRepozitorijum, MecZrebanjaRepozitorijum>();
        services.AddScoped<ISezonaRepozitorijum, SezonaRepozitorijum>();
        services.AddScoped<IUzrasnaKategorijaRepozitorijum, UzrasnaKategorijaRepozitorijum>();
        services.AddScoped<ITezinskaKategorijaRepozitorijum, TezinskaKategorijaRepozitorijum>();
        services.AddScoped<IKataKategorijaRepozitorijum, KataKategorijaRepozitorijum>();
        services.AddScoped<IEkipaRepozitorijum, EkipaRepozitorijum>();

        return services;
    }

    internal static IServiceCollection DodajServise(this IServiceCollection services)
    {
        services.AddScoped<ITurnirServis, TurnirServis>();
        services.AddScoped<IAuthServis, AuthServis>();
        services.AddScoped<ITurnirServisZrebanja, TurnirServisZrebanja>();
        services.AddScoped<IEkipaServis, EkipaServis>();

        return services;
    }

    internal static IServiceCollection DodajMapiranje(this IServiceCollection services)
    {
        services.AddSingleton<IMapiranje<Klub, KlubDto>, KlubMapiranje>();
        services.AddSingleton<IMapiranje<Takmicar, TakmicarDto>, TakmicarMapiranje>();
        services.AddSingleton<IMapiranje<Turnir, TurnirDto>, TurnirMapiranje>();

        return services;
    }

    internal static IServiceCollection DodajOgranicavanjeBrzine(this IServiceCollection services)
    {
        services.AddRateLimiter(opcije =>
        {
            opcije.AddFixedWindowLimiter("auth", config =>
            {
                config.PermitLimit = 10;
                config.Window = TimeSpan.FromMinutes(1);
                config.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                config.QueueLimit = 0;
            });
            opcije.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        });

        return services;
    }

    internal static IServiceCollection DodajKompresijuOdgovora(this IServiceCollection services)
    {
        services.AddResponseCompression(opcije =>
        {
            opcije.EnableForHttps = true;
            opcije.Providers.Add<BrotliCompressionProvider>();
            opcije.Providers.Add<GzipCompressionProvider>();
        });

        return services;
    }

    internal static IServiceCollection DodajRukovanjeGreskama(this IServiceCollection services)
    {
        services.AddProblemDetails();

        return services;
    }
}
