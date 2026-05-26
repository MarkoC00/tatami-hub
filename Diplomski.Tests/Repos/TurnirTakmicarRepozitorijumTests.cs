using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Repos;
using System.Threading.Tasks;

namespace Diplomski.Tests.Repos
{
    public class TurnirTakmicarRepozitorijumTests
    {
        private ApplicationDbContext CreateInMemoryDb()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(databaseName: "TestDbTurnirTakmicar").Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task DodajPrijavu_Radi()
        {
            var db = CreateInMemoryDb();
            var klub = new Klub { Naziv = "K", Grad = "G", Drzava = "D", Adresa = "A", PostanskiBroj = 11000, BrojTelefona = "123" };
            db.Klubovi.Add(klub);
            await db.SaveChangesAsync();
            var takmicar = new Takmicar { KlubId = klub.Id, Ime = "Pera", Prezime = "Peric", DatumRodjenja = System.DateTime.Today.AddYears(-20), Pol = Pol.muski, Tezina = 70, Pojas = Pojas.beli };
            db.Takmicari.Add(takmicar);
            await db.SaveChangesAsync();
            var turnir = new Turnir { Naziv = "T1", Grad = "G", Drzava = "D", MestoOdrzavanja = "M", DatumPocetkaPrijave = System.DateTime.Today, DatumZavrsetkaPrijave = System.DateTime.Today.AddDays(1), DatumOdrzavanja = System.DateTime.Today.AddDays(10), DuzinaTrajanja = 1, Organizator = "Org", Email = "a@a.com", KontaktTelefon = "123", TipPrijave = TipPrijave.PojedinacneBorbe };
            db.Turniri.Add(turnir);
            await db.SaveChangesAsync();

            var repo = new TurnirTakmicarRepozitorijum(db);
            var prijava = new TurnirTakmicar { TurnirId = turnir.Id, TakmicarId = takmicar.Id, TipPrijave = TipPrijave.PojedinacneBorbe };
            await repo.DodajAsync(prijava);
            await repo.SnimiPromeneAsync();

            var sve = await repo.DajSveAsync();
            Assert.Contains(sve, p => p.TurnirId == turnir.Id && p.TakmicarId == takmicar.Id);
        }
    }
}
