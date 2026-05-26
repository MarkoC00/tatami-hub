using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Repos;
using System.Threading.Tasks;

namespace Diplomski.Tests.Repos
{
    public class KlubRepozitorijumTests
    {
        private ApplicationDbContext CreateInMemoryDb()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(databaseName: "TestDb").Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task DodajIKasnijeDajSve_Radi()
        {
            var db = CreateInMemoryDb();
            var repo = new KlubRepozitorijum(db);
            var klub = new Klub { Naziv = "Test", Grad = "Grad", Drzava = "Drzava", Adresa = "Adresa", PostanskiBroj = 11000, BrojTelefona = "123" };
            await repo.DodajAsync(klub);
            await repo.SnimiPromeneAsync();

            var svi = await repo.DajSveAsync();
            Assert.Contains(svi, k => k.Naziv == "Test");
        }
    }
}
