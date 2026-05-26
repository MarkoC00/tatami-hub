using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Repos;
using System.Threading.Tasks;

namespace Diplomski.Tests.Repos
{
    public class TurnirRepozitorijumTests
    {
        private ApplicationDbContext CreateInMemoryDb()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(databaseName: "TestDbTurnir").Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task DodajTurnir_Radi()
        {
            var db = CreateInMemoryDb();
            var repo = new TurnirRepozitorijum(db);
            var turnir = new Turnir { Naziv = "T1", Grad = "G", Drzava = "D", MestoOdrzavanja = "M", DatumPocetkaPrijave = System.DateTime.Today, DatumZavrsetkaPrijave = System.DateTime.Today.AddDays(1), DatumOdrzavanja = System.DateTime.Today.AddDays(10), DuzinaTrajanja = 1, Organizator = "Org", Email = "a@a.com", KontaktTelefon = "123", TipPrijave = TipPrijave.PojedinacneBorbe };
            await repo.DodajAsync(turnir);
            await repo.SnimiPromeneAsync();

            var svi = await repo.DajSveAsync();
            Assert.Contains(svi, x => x.Naziv == "T1");
        }
    }
}
