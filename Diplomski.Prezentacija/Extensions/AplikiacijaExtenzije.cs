using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Diplomski.Prezentacija.Endpoints;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Diplomski.Prezentacija.Extensions;

internal static class AplikiacijaExtenzije
{
    internal static async Task SeedujBazuAsync(this WebApplication app)
    {
        var log = app.Services.GetRequiredService<ILogger<Program>>();

        using (var opseg = app.Services.CreateScope())
        {
            var baza = opseg.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            if (baza.Database.IsRelational())
            {
                log.LogInformation("Primenjivanje migracija baze podataka...");
                baza.Database.Migrate();
                log.LogInformation("Migracije primenjene");
            }
            else
            {
                baza.Database.EnsureCreated();
            }

            var korisnikRepo = opseg.ServiceProvider.GetRequiredService<IKorisnikRepozitorijum>();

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
                log.LogInformation("Admin korisnik '{AdminIme}' kreiran", adminIme);
            }
            else
            {
                log.LogInformation("Admin korisnik '{AdminIme}' već postoji", adminIme);
            }

            var judoIme = app.Configuration["JudoKlubBeograda:KorisnikIme"];
            var judoLozinka = app.Configuration["JudoKlubBeograda:Lozinka"];
            if (!string.IsNullOrWhiteSpace(judoIme) && !await korisnikRepo.PostojiKorisnikImeAsync(judoIme))
            {
                await korisnikRepo.DodajAsync(new Korisnik
                {
                    KorisnikIme = judoIme,
                    LozinkaHash = BCrypt.Net.BCrypt.HashPassword(judoLozinka),
                    Uloga = Uloga.Klub,
                    KlubId = 1
                });
                await korisnikRepo.SnimiPromeneAsync();
                log.LogInformation("Korisnik '{JudoIme}' kreiran", judoIme);
            }
            else
            {
                log.LogInformation("Korisnik '{JudoIme}' već postoji", judoIme);
            }

            if (baza.Database.IsRelational())
            {
                SksSeed.Seed(baza);
                log.LogInformation("SKS kategorijski sistem seedovan");
            }
        }

        using (var proveraOpseg = app.Services.CreateScope())
        {
            var proveraBaza = proveraOpseg.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            if (proveraBaza.Database.IsRelational())
            {
                await DemoZrebSeed.SeedAsync(app.Services);
                log.LogInformation("Demo žreb seedovan");

                // Turniri kreirani pre uvodjenja obavezne sezone dobijaju aktivnu sezonu.
                var aktivna = await proveraBaza.Sezone.FirstOrDefaultAsync(s => s.Aktivna);
                if (aktivna != null)
                {
                    var dodeljeno = await proveraBaza.Turniri
                        .Where(t => t.SezonaId == null)
                        .ExecuteUpdateAsync(s => s.SetProperty(t => t.SezonaId, aktivna.Id));
                    if (dodeljeno > 0)
                        log.LogInformation("Aktivna sezona dodeljena turnirima bez sezone: {Broj}", dodeljeno);
                }
            }
        }
    }

    internal static void MapZdraveljeEndpoint(this WebApplication app)
    {
        app.MapGet("/zdravlje", async (ApplicationDbContext baza) =>
        {
            var mozeKoristiti = await baza.Database.CanConnectAsync();
            return mozeKoristiti
                ? Results.Ok(new { status = "ok", db = "connected" })
                : Results.Json(new { status = "degraded", db = "error" }, statusCode: 503);
        }).AllowAnonymous();
    }

    internal static void MapSveEndpoints(this WebApplication app)
    {
        app.MapTestPodaciEndpoints();

        // Auth stays at root (rate limiting bound to /auth group)
        app.MapAuthEndpoints();
        app.MapAdminEndpoints();
        app.MapStatistikeEndpoints();

        // Business endpoints — root (backward-compatible) + /api/v1 (versioned)
        void MapPoslovneEndpoints(IEndpointRouteBuilder ruter)
        {
            ruter.MapKlubEndpoints();
            ruter.MapTakmicarEndpoints();
            ruter.MapTurnirEndpoints();
            ruter.MapPrijaveEndpoints();
            ruter.MapSksEndpoints();
            ruter.MapEkipaEndpoints();
            ruter.MapGdprEndpoints();
        }

        MapPoslovneEndpoints(app);

        var v1 = app.MapGroup("/api/v1");
        MapPoslovneEndpoints(v1);
    }
}
