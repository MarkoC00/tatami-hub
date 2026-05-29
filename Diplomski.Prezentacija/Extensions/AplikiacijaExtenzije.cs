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
            log.LogInformation("Primenjivanje migracija baze podataka...");
            baza.Database.Migrate();
            log.LogInformation("Migracije primenjene");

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
                log.LogInformation("Korisnik '{JudoIme}' kreiran", judoIme);
            }
            else
            {
                log.LogInformation("Korisnik '{JudoIme}' već postoji", judoIme);
            }

            SksSeed.Seed(baza);
            log.LogInformation("SKS kategorijski sistem seedovan");
        }

        await DemoZrebSeed.SeedAsync(app.Services);
        log.LogInformation("Demo žreb seedovan");
    }

    internal static void MapSveEndpoints(this WebApplication app)
    {
        app.MapTestPodaciEndpoints();

        app.MapAuthEndpoints();
        app.MapAdminEndpoints();

        app.MapStatistikeEndpoints();

        app.MapKlubEndpoints();
        app.MapTakmicarEndpoints();
        app.MapTurnirEndpoints();
        app.MapPrijaveEndpoints();
        app.MapSksEndpoints();
        app.MapEkipaEndpoints();
    }
}
