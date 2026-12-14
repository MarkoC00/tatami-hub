using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
using Diplomski.Infrastruktura.Podaci;
using Diplomski.Domen.Entiteti;
using Diplomski.Aplikacija.Servisi;
using Diplomski.Infrastruktura.Repos;

namespace Diplomski.Tests.Services
{
    // Izbor konkretne kata / tezinske kategorije pri prijavi:
    //   kate  — sve pojedinacne kategorije koje obuhvataju klasu pojasa (i APS), vise izbora;
    //   borbe — "-" kategorije cija je granica >= tezine, "+" samo kad nijedna "-" ne odgovara.
    public class DostupneKategorijeTests
    {
        private sealed class Okruzenje
        {
            public ApplicationDbContext Db = null!;
            public Turnir Turnir = null!;
            public Klub Klub = null!;
            public KataKategorija KataC = null!, KataB = null!, KataAps = null!, KataEkipno = null!;
            public TezinskaKategorija M30 = null!, M34 = null!, M38 = null!, Plus38 = null!;
            public TurnirServisZrebanja Servis = null!;
            public TurnirTakmicarRepozitorijum PrijavaRepo = null!;
        }

        private static Okruzenje Napravi()
        {
            var opcije = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            var db = new ApplicationDbContext(opcije);
            var o = new Okruzenje { Db = db };

            o.Klub = new Klub { Naziv = "K1", Grad = "G", Drzava = "D", Adresa = "A", PostanskiBroj = 1, BrojTelefona = "1", Email = "k@t.rs" };
            db.Klubovi.Add(o.Klub);

            var sezona = new Sezona { Naziv = "Test", Aktivna = true };
            db.Sezone.Add(sezona);
            var uzrastKate = new UzrasnaKategorija { Sezona = sezona, Naziv = "Deca", Disciplina = Disciplina.Kate, Redosled = 0 };
            var uzrastBorbe = new UzrasnaKategorija { Sezona = sezona, Naziv = "Deca", Disciplina = Disciplina.Borbe, Redosled = 1 };
            db.UzrasneKategorije.AddRange(uzrastKate, uzrastBorbe);

            KataKategorija Kata(string oznaka, bool aps, bool ekipno, int red, params Klasa[] klase) => new()
            {
                Sezona = sezona, UzrasnaKategorija = uzrastKate, TipTakmicenja = TipTakmicenja.Prvenstvo,
                Oznaka = oznaka, Apsolutno = aps, Ekipno = ekipno, Redosled = red,
                Klase = klase.Select(k => new KataKategorijaKlasa { Klasa = k }).ToList()
            };
            o.KataB = Kata("B", false, false, 0, Klasa.B);
            o.KataC = Kata("C", false, false, 1, Klasa.C);
            o.KataAps = Kata("APS", true, false, 2, Klasa.A, Klasa.B, Klasa.C, Klasa.D, Klasa.E);
            o.KataEkipno = Kata("EK", false, true, 3, Klasa.A, Klasa.B, Klasa.C, Klasa.D, Klasa.E);
            db.KataKategorije.AddRange(o.KataB, o.KataC, o.KataAps, o.KataEkipno);

            TezinskaKategorija Tez(string oznaka, decimal? granica, int red) => new()
            {
                Sezona = sezona, UzrasnaKategorija = uzrastBorbe, Pol = Pol.muski,
                TipTakmicenja = TipTakmicenja.Prvenstvo, Oznaka = oznaka, GranicaDo = granica, Redosled = red
            };
            o.M30 = Tez("-30", 30, 0);
            o.M34 = Tez("-34", 34, 1);
            o.M38 = Tez("-38", 38, 2);
            o.Plus38 = Tez("+38", null, 3);
            db.TezinskeKategorije.AddRange(o.M30, o.M34, o.M38, o.Plus38);

            o.Turnir = new Turnir
            {
                Naziv = "T", Grad = "G", Drzava = "D", MestoOdrzavanja = "M",
                DatumPocetkaPrijave = DateTime.UtcNow.AddDays(-1), DatumZavrsetkaPrijave = DateTime.UtcNow.AddDays(1),
                DatumOdrzavanja = DateTime.UtcNow, DuzinaTrajanja = 1, Organizator = "O", Email = "e@e",
                KontaktTelefon = "123", Sezona = sezona, TipTakmicenja = TipTakmicenja.Prvenstvo
            };
            db.Turniri.Add(o.Turnir);
            db.SaveChanges();

            o.PrijavaRepo = new TurnirTakmicarRepozitorijum(db);
            o.Servis = new TurnirServisZrebanja(o.PrijavaRepo, new TakmicarRepozitorijum(db), new TurnirRepozitorijum(db),
                new ZrebRepozitorijum(db), new SezonaRepozitorijum(db), new MecZrebanjaRepozitorijum(db),
                new EkipaRepozitorijum(db), new Diplomski.Infrastruktura.UniteDeRada(db), NullLogger<TurnirServisZrebanja>.Instance);
            return o;
        }

        private static Takmicar DodajTakmicara(Okruzenje o, decimal? tezina, Pojas pojas = Pojas.zeleni, string ime = "A")
        {
            var t = new Takmicar
            {
                Klub = o.Klub, KlubId = o.Klub.Id, Ime = ime, Prezime = "B",
                DatumRodjenja = DateTime.UtcNow.AddYears(-10), Pol = Pol.muski, Tezina = tezina, Pojas = pojas
            };
            o.Db.Takmicari.Add(t);
            o.Db.SaveChanges();
            return t;
        }

        [Fact]
        public async Task Kate_SadrzeKlasuPojasaIApsBezEkipnih()
        {
            var o = Napravi();
            var tak = DodajTakmicara(o, 29); // zeleni → C klasa

            var dto = await o.Servis.DostupneKategorijeAsync(o.Turnir.Id, tak.Id);

            Assert.Equal(new[] { "C", "APS" }, dto.Kate.Select(k => k.Oznaka));
            Assert.True(dto.Kate.Single(k => k.Oznaka == "APS").Apsolutno);
            Assert.Equal("Kate • Deca • C", dto.Kate[0].Naziv);
        }

        [Fact]
        public async Task Borbe_SveMinusKategorijeIznadTezineBezPlus()
        {
            var o = Napravi();
            var tak = DodajTakmicara(o, 29);

            var dto = await o.Servis.DostupneKategorijeAsync(o.Turnir.Id, tak.Id);

            Assert.Equal(new[] { "-30", "-34", "-38" }, dto.Borbe.Select(b => b.Oznaka));
            Assert.Equal("-30", dto.Borbe.Single(b => b.Podrazumevana).Oznaka);
        }

        [Fact]
        public async Task Borbe_PlusSamoKadaNijednaMinusNeOdgovara()
        {
            var o = Napravi();
            var tak = DodajTakmicara(o, 40);

            var dto = await o.Servis.DostupneKategorijeAsync(o.Turnir.Id, tak.Id);

            var jedina = Assert.Single(dto.Borbe);
            Assert.Equal("+38", jedina.Oznaka);
            Assert.True(jedina.Podrazumevana);
        }

        [Fact]
        public async Task Borbe_GranicaJednakaTeziniJeDozvoljena()
        {
            var o = Napravi();
            var tak = DodajTakmicara(o, 34);

            var dto = await o.Servis.DostupneKategorijeAsync(o.Turnir.Id, tak.Id);

            Assert.Equal(new[] { "-34", "-38" }, dto.Borbe.Select(b => b.Oznaka));
        }

        [Fact]
        public async Task Borbe_BezTezineNudeSveKategorije()
        {
            var o = Napravi();
            var tak = DodajTakmicara(o, null);

            var dto = await o.Servis.DostupneKategorijeAsync(o.Turnir.Id, tak.Id);

            Assert.Equal(4, dto.Borbe.Count);
        }

        [Fact]
        public async Task Ekipno_KateIzUzrastaIBorbePoUzrastuIPolu()
        {
            var o = Napravi();
            var tak = DodajTakmicara(o, 29);

            var dto = await o.Servis.DostupneKategorijeAsync(o.Turnir.Id, tak.Id);

            var ekipnaKata = Assert.Single(dto.EkipnoKate);
            Assert.Equal(o.KataEkipno.Id, ekipnaKata.Id);
            Assert.Equal("Ekipno kate • Deca", ekipnaKata.Naziv);
            var ekipneBorbe = Assert.Single(dto.EkipnoBorbe);
            Assert.Equal("Ekipno borbe • Deca • M", ekipneBorbe.Naziv);
            // Ekipna kata se ne nudi medju pojedinacnim.
            Assert.DoesNotContain(dto.Kate, k => k.Id == o.KataEkipno.Id);
        }

        [Fact]
        public async Task Zreb_KoristiIzabranuEkipnuKatu()
        {
            var o = Napravi();
            var tak = DodajTakmicara(o, 29);
            await o.PrijavaRepo.DodajAsync(new TurnirTakmicar { TurnirId = o.Turnir.Id, TakmicarId = tak.Id, TipPrijave = TipPrijave.EkipnoKate, KataKategorijaId = o.KataEkipno.Id });
            await o.PrijavaRepo.SnimiPromeneAsync();

            var zreb = await o.Servis.NapraviZrebAsync(o.Turnir.Id);

            Assert.Equal("Ekipno kate • Deca", Assert.Single(zreb.Kategorije).Naziv);
        }

        [Fact]
        public async Task Zreb_KoristiIzabraneKategorije()
        {
            var o = Napravi();
            var tak = DodajTakmicara(o, 29);
            await o.PrijavaRepo.DodajAsync(new TurnirTakmicar { TurnirId = o.Turnir.Id, TakmicarId = tak.Id, TipPrijave = TipPrijave.PojedinacneKate, KataKategorijaId = o.KataC.Id });
            await o.PrijavaRepo.DodajAsync(new TurnirTakmicar { TurnirId = o.Turnir.Id, TakmicarId = tak.Id, TipPrijave = TipPrijave.PojedinacneKate, KataKategorijaId = o.KataAps.Id });
            await o.PrijavaRepo.DodajAsync(new TurnirTakmicar { TurnirId = o.Turnir.Id, TakmicarId = tak.Id, TipPrijave = TipPrijave.PojedinacneBorbe, TezinskaKategorijaId = o.M34.Id });
            await o.PrijavaRepo.SnimiPromeneAsync();

            var zreb = await o.Servis.NapraviZrebAsync(o.Turnir.Id);

            var nazivi = zreb.Kategorije.Select(k => k.Naziv).ToList();
            Assert.Contains("Kate • Deca • C", nazivi);
            Assert.Contains("Kate • Deca • APS", nazivi);
            Assert.Contains(nazivi, n => n.StartsWith("Borbe") && n.EndsWith("-34"));
            Assert.DoesNotContain(nazivi, n => n.EndsWith("-30"));
        }

        [Fact]
        public async Task Zreb_BezIzboraKoristiAutomatskuKategoriju()
        {
            var o = Napravi();
            var tak = DodajTakmicara(o, 29);
            await o.PrijavaRepo.DodajAsync(new TurnirTakmicar { TurnirId = o.Turnir.Id, TakmicarId = tak.Id, TipPrijave = TipPrijave.PojedinacneBorbe });
            await o.PrijavaRepo.SnimiPromeneAsync();

            var zreb = await o.Servis.NapraviZrebAsync(o.Turnir.Id);

            var kat = Assert.Single(zreb.Kategorije);
            Assert.EndsWith("-30", kat.Naziv);
        }
    }
}
