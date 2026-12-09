using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Microsoft.Extensions.DependencyInjection;

namespace Diplomski.Infrastruktura.Podaci
{
    // Runtime seed: creates a Kup tournament in UToku status with a fully generated draw
    // so the bracket UI can be tested immediately after startup.
    // Idempotent — skipped if the tournament already exists.
    public static class DemoZrebSeed
    {
        private const string DemoNaziv = "Kup Srbije 2026 – Demo";

        public static async Task SeedAsync(IServiceProvider services)
        {
            using var opseg = services.CreateScope();
            var db = opseg.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            if (db.Turniri.Any(t => t.Naziv == DemoNaziv)) return;

            var today = DateTime.Today;
            var turnir = new Turnir
            {
                Naziv = DemoNaziv,
                Opis = "Demo turnir za testiranje zrebovanja — Borbe i Kate, pojedinačno i ekipno",
                Grad = "Beograd",
                Drzava = "Srbija",
                Adresa = "Trg Republike 1",
                MestoOdrzavanja = "Beogradska Arena",
                DatumPocetkaPrijave = today.AddDays(-60),
                DatumZavrsetkaPrijave = today.AddDays(-1),
                DatumOdrzavanja = today.AddDays(5),
                DuzinaTrajanja = 1,
                Organizator = "Karate Savez Srbije",
                OrganizatorKlub = "Karate Klub Vojin",
                Email = "demo@karate.rs",
                KontaktTelefon = "+381 11 000-0000",
                KotizacijaPojedinacneRsd = 1500,
                KotizacijaEkipneRsd = 3000,
                KotizacijaPojedinacneEur = 13,
                KotizacijaEkipneEur = 26,
                Status = StatusTurnira.Aktivan,
                TipTakmicenja = TipTakmicenja.Kup
            };
            db.Turniri.Add(turnir);
            db.SaveChanges();

            var takmicari = db.Takmicari.ToList();
            var registracije = new List<TurnirTakmicar>();

            // Individual Borbe: all clubs (weight categories cap natural size)
            foreach (var t in takmicari)
                registracije.Add(new TurnirTakmicar
                    { TurnirId = turnir.Id, TakmicarId = t.Id, TipPrijave = TipPrijave.PojedinacneBorbe });

            // Team Borbe: clubs 1-3 → ~100 competitors, age+sex categories around 20-30
            foreach (var t in takmicari.Where(t => t.KlubId <= 3))
                registracije.Add(new TurnirTakmicar
                    { TurnirId = turnir.Id, TakmicarId = t.Id, TipPrijave = TipPrijave.EkipnoBorbe });

            // Individual Kate: club 1 only → Seniori bracket ~30-35, smaller for younger groups
            foreach (var t in takmicari.Where(t => t.KlubId == 1))
                registracije.Add(new TurnirTakmicar
                    { TurnirId = turnir.Id, TakmicarId = t.Id, TipPrijave = TipPrijave.PojedinacneKate });

            // Team Kate: clubs 1-2 → Seniori two-leg bracket ~60+
            foreach (var t in takmicari.Where(t => t.KlubId <= 2))
                registracije.Add(new TurnirTakmicar
                    { TurnirId = turnir.Id, TakmicarId = t.Id, TipPrijave = TipPrijave.EkipnoKate });

            db.TurnirTakmicari.AddRange(registracije);
            db.SaveChanges();

            var zrebServis = opseg.ServiceProvider.GetRequiredService<ITurnirServisZrebanja>();
            await zrebServis.NapraviZrebAsync(turnir.Id);

            turnir.Status = StatusTurnira.UToku;
            db.SaveChanges();
        }
    }
}
