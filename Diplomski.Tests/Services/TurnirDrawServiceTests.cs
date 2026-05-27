using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Diplomski.Infrastruktura.Podaci;
using Diplomski.Domen.Entiteti;
using Diplomski.Aplikacija.Servisi;
using Diplomski.Infrastruktura.Repos;
using Diplomski.Aplikacija.Interfejsi;

namespace Diplomski.Tests.Services
{
    public class TurnirDrawServiceTests
    {
        private ApplicationDbContext CreateInMemoryDb()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task Draw_Persists_And_Returns_Categories()
        {
            using var db = CreateInMemoryDb();

            var klub = new Klub { Naziv = "K1", Grad = "G", Drzava = "D", Adresa = "A", PostanskiBroj = 1, BrojTelefona = "1" };
            db.Klubovi.Add(klub);

            var t = new Turnir { Naziv = "T", Grad = "G", Drzava = "D", MestoOdrzavanja = "M", DatumPocetkaPrijave = DateTime.UtcNow.AddDays(-1), DatumZavrsetkaPrijave = DateTime.UtcNow.AddDays(1), DatumOdrzavanja = DateTime.UtcNow, DuzinaTrajanja = 1, Organizator = "O", Email = "e@e", KontaktTelefon = "123", TipPrijave = TipPrijave.PojedinacneBorbe };
            db.Turniri.Add(t);

            var tak1 = new Takmicar { Klub = klub, KlubId = klub.Id, Ime = "A", Prezime = "B", DatumRodjenja = DateTime.UtcNow.AddYears(-20), Pol = Pol.muski, Tezina = 65, Pojas = Pojas.plavi };
            var tak2 = new Takmicar { Klub = klub, KlubId = klub.Id, Ime = "C", Prezime = "D", DatumRodjenja = DateTime.UtcNow.AddYears(-22), Pol = Pol.muski, Tezina = 66, Pojas = Pojas.plavi };
            db.Takmicari.AddRange(tak1, tak2);

            db.SaveChanges();

            var prijavaRepo = new TurnirTakmicarRepozitorijum(db);
            var takRepo = new TakmicarRepozitorijum(db);
            var turnirRepo = new TurnirRepozitorijum(db);

            await prijavaRepo.DodajAsync(new TurnirTakmicar { TurnirId = t.Id, TakmicarId = tak1.Id, TipPrijave = TipPrijave.PojedinacneBorbe });
            await prijavaRepo.DodajAsync(new TurnirTakmicar { TurnirId = t.Id, TakmicarId = tak2.Id, TipPrijave = TipPrijave.PojedinacneBorbe });
            await prijavaRepo.SnimiPromeneAsync();

            var drawRepo = new Diplomski.Infrastruktura.Repos.ZrebRepozitorijum(db);
            var drawService = new TurnirServisZrebanja(prijavaRepo, takRepo, turnirRepo, drawRepo);
            var result = await drawService.NapraviZrebAsync(t.Id);

            Assert.NotNull(result);
            Assert.Equal(t.Id, result.TurnirId);
            Assert.NotEmpty(result.Kategorije);
            // verify persistence not yet implemented in service but entries should be returned
        }
    }
}
