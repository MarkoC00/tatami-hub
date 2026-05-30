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
using Diplomski.Infrastruktura;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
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
        var koristiPostgres = !string.IsNullOrWhiteSpace(konekcioniString)
            && !konekcioniString.TrimStart().StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase);

        if (koristiPostgres)
            services.AddDbContext<ApplicationDbContext>(o => o.UseNpgsql(konekcioniString));
        else
            services.AddDbContext<ApplicationDbContext>(o => o.UseSqlite(
                string.IsNullOrWhiteSpace(konekcioniString) ? $"Data Source={putanjaSqlite}" : konekcioniString));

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
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKljuc)),
                    ClockSkew = TimeSpan.Zero
                };
            });
        services.AddAuthorization();

        return services;
    }

    internal static IServiceCollection DodajKors(this IServiceCollection services, IConfiguration configuration)
    {
        var dozvoljenaPorekla = configuration.GetSection("Cors:DozvoljenoPoreklo").Get<string[]>()
            ?? ["http://localhost:4200"];

        services.AddCors(opcije =>
        {
            opcije.AddDefaultPolicy(polisa =>
            {
                polisa.WithOrigins(dozvoljenaPorekla)
                      .WithHeaders("Authorization", "Content-Type", "Accept")
                      .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS");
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
        services.AddScoped<IUniteDeRada, UniteDeRada>();
        services.AddSingleton<ZrebKanalServis>();
        services.AddHostedService<ZrebRadnikServis>();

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
                config.PermitLimit = 5;
                config.Window = TimeSpan.FromMinutes(15);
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

    internal static IServiceCollection DodajVerzionisanje(this IServiceCollection services)
    {
        services.AddApiVersioning(opcije =>
        {
            opcije.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
            opcije.AssumeDefaultVersionWhenUnspecified = true;
            opcije.ReportApiVersions = true;
        });

        return services;
    }

    internal static IServiceCollection DodajTelemetriju(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOpenTelemetry()
            .ConfigureResource(r => r.AddService("DiplomskiApi", serviceVersion: "1.0.0"))
            .WithTracing(t => t
                .AddAspNetCoreInstrumentation()
                .AddConsoleExporter());

        return services;
    }
}
