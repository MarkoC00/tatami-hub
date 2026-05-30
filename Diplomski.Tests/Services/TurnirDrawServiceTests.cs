using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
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

            var klub = new Klub { Naziv = "K1", Grad = "G", Drzava = "D", Adresa = "A", PostanskiBroj = 1, BrojTelefona = "1", Email = "k@t.rs" };
            db.Klubovi.Add(klub);

            // Sezona sa jednom (otvorenom) seniorskom uzrasnom kategorijom i tezinama za muskarce
            var sezona = new Sezona { Naziv = "Test 2025/2026", Aktivna = true };
            db.Sezone.Add(sezona);
            var uzrast = new UzrasnaKategorija { Sezona = sezona, Naziv = "Seniori", Disciplina = Disciplina.Borbe, GodisteMin = null, GodisteMax = null, Redosled = 0 };
            db.UzrasneKategorije.Add(uzrast);
            db.TezinskeKategorije.AddRange(
                new TezinskaKategorija { Sezona = sezona, UzrasnaKategorija = uzrast, Pol = Pol.muski, TipTakmicenja = TipTakmicenja.Prvenstvo, Oznaka = "-60", GranicaDo = 60, Redosled = 0 },
                new TezinskaKategorija { Sezona = sezona, UzrasnaKategorija = uzrast, Pol = Pol.muski, TipTakmicenja = TipTakmicenja.Prvenstvo, Oznaka = "-67", GranicaDo = 67, Redosled = 1 },
                new TezinskaKategorija { Sezona = sezona, UzrasnaKategorija = uzrast, Pol = Pol.muski, TipTakmicenja = TipTakmicenja.Prvenstvo, Oznaka = "+67", GranicaDo = null, Redosled = 2 }
            );

            var t = new Turnir { Naziv = "T", Grad = "G", Drzava = "D", MestoOdrzavanja = "M", DatumPocetkaPrijave = DateTime.UtcNow.AddDays(-1), DatumZavrsetkaPrijave = DateTime.UtcNow.AddDays(1), DatumOdrzavanja = DateTime.UtcNow, DuzinaTrajanja = 1, Organizator = "O", Email = "e@e", KontaktTelefon = "123", Sezona = sezona, TipTakmicenja = TipTakmicenja.Prvenstvo };
            db.Turniri.Add(t);

            var tak1 = new Takmicar { Klub = klub, KlubId = klub.Id, Ime = "A", Prezime = "B", DatumRodjenja = DateTime.UtcNow.AddYears(-20), Pol = Pol.muski, Tezina = 65, Pojas = Pojas.plavi };
            var tak2 = new Takmicar { Klub = klub, KlubId = klub.Id, Ime = "C", Prezime = "D", DatumRodjenja = DateTime.UtcNow.AddYears(-22), Pol = Pol.muski, Tezina = 66, Pojas = Pojas.plavi };
            db.Takmicari.AddRange(tak1, tak2);

            db.SaveChanges();

            var prijavaRepo = new TurnirTakmicarRepozitorijum(db);
            var takRepo = new TakmicarRepozitorijum(db);
            var turnirRepo = new TurnirRepozitorijum(db);
            var sezonaRepo = new SezonaRepozitorijum(db);

            await prijavaRepo.DodajAsync(new TurnirTakmicar { TurnirId = t.Id, TakmicarId = tak1.Id, TipPrijave = TipPrijave.PojedinacneBorbe });
            await prijavaRepo.DodajAsync(new TurnirTakmicar { TurnirId = t.Id, TakmicarId = tak2.Id, TipPrijave = TipPrijave.PojedinacneBorbe });
            await prijavaRepo.SnimiPromeneAsync();

            var drawRepo = new Diplomski.Infrastruktura.Repos.ZrebRepozitorijum(db);
            var mecRepo = new Diplomski.Infrastruktura.Repos.MecZrebanjaRepozitorijum(db);
            var ekipaRepo = new Diplomski.Infrastruktura.Repos.EkipaRepozitorijum(db);
            var uniteDeRada = new Diplomski.Infrastruktura.UniteDeRada(db);
            var drawService = new TurnirServisZrebanja(prijavaRepo, takRepo, turnirRepo, drawRepo, sezonaRepo, mecRepo, ekipaRepo, uniteDeRada, NullLogger<TurnirServisZrebanja>.Instance);
            var result = await drawService.NapraviZrebAsync(t.Id);

            Assert.NotNull(result);
            Assert.Equal(t.Id, result.TurnirId);
            Assert.NotEmpty(result.Kategorije);
            // Oba takmicara (65, 66 kg) padaju u kategoriju -67
            var kat = Assert.Single(result.Kategorije);
            Assert.Equal(2, kat.Prijave.Count);
            Assert.Contains("-67", kat.Naziv);
        }
    }
}
