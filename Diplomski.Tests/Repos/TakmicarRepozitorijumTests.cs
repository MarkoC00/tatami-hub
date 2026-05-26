using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Repos;
using System.Threading.Tasks;

namespace Diplomski.Tests.Repos
{
    public class TakmicarRepozitorijumTests
    {
        private ApplicationDbContext CreateInMemoryDb()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(databaseName: "TestDbTakmicar").Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task DodajTakmicara_Radni()
        {
            var db = CreateInMemoryDb();
            var repo = new TakmicarRepozitorijum(db);
            var klub = new Klub { Naziv = "K", Grad = "G", Drzava = "D", Adresa = "A", PostanskiBroj = 11000, BrojTelefona = "123" };
            db.Klubovi.Add(klub);
            await db.SaveChangesAsync();

            var t = new Takmicar { KlubId = klub.Id, Ime = "Pera", Prezime = "Peric", DatumRodjenja = System.DateTime.Today.AddYears(-20), Pol = Pol.muski, Tezina = 70, Pojas = Pojas.beli };
            await repo.DodajAsync(t);
            await repo.SnimiPromeneAsync();

            var svi = await repo.DajSveAsync();
            Assert.Contains(svi, x => x.Ime == "Pera");
        }
    }
}
