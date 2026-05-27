using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Diplomski.Infrastruktura.Podaci;
using Diplomski.Infrastruktura.Repos;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Tests.Repos
{
    public class KataKategorijaRepozitorijumTests
    {
        private ApplicationDbContext CreateDb()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task ObrisiKlase_Pre_Zamene_Ne_Ostavlja_Siroce()
        {
            using var db = CreateDb();
            var sezona = new Sezona { Naziv = "S", Aktivna = true };
            var uzrast = new UzrasnaKategorija { Sezona = sezona, Naziv = "Kadeti", Disciplina = Disciplina.Kate, Redosled = 0 };
            db.Sezone.Add(sezona);
            db.UzrasneKategorije.Add(uzrast);
            db.SaveChanges();

            var repo = new KataKategorijaRepozitorijum(db);
            var kata = new KataKategorija
            {
                SezonaId = sezona.Id,
                UzrasnaKategorijaId = uzrast.Id,
                TipTakmicenja = TipTakmicenja.Prvenstvo,
                Oznaka = "APS",
                Apsolutno = true,
                Klase = new[] { Klasa.A, Klasa.B, Klasa.C }.Select(k => new KataKategorijaKlasa { Klasa = k }).ToList()
            };
            await repo.DodajAsync(kata);
            await repo.SnimiPromeneAsync();

            Assert.Equal(3, db.KataKategorijaKlase.Count());

            // Izmena: zameni 3 klase sa 2 (simulira PUT /kata/{id} logiku)
            var tracked = await repo.DajPoIdAsync(kata.Id);
            await repo.ObrisiKlaseAsync(kata.Id);
            tracked!.Klase = new[] { Klasa.D, Klasa.E }.Select(k => new KataKategorijaKlasa { Klasa = k }).ToList();
            await repo.AzurirajAsync(tracked);
            await repo.SnimiPromeneAsync();

            // Ne sme biti siroce: tacno 2 reda, i to D i E.
            Assert.Equal(2, db.KataKategorijaKlase.Count());
            var klase = db.KataKategorijaKlase.Select(x => x.Klasa).OrderBy(x => x).ToList();
            Assert.Equal(new[] { Klasa.D, Klasa.E }, klase);
        }
    }
}
