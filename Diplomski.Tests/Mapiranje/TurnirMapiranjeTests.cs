using Xunit;
using Diplomski.Prezentacija.Mapiranje;
using Diplomski.Domen.Entiteti;
using System;

namespace Diplomski.Tests.Mapiranje
{
    public class TurnirMapiranjeTests
    {
        [Fact]
        public void ToDto_MapsCorrectly()
        {
            var mapper = new TurnirMapiranje();
            var t = new Turnir { Id = 1, Naziv = "T", Grad = "G", Drzava = "D", MestoOdrzavanja = "M", DatumPocetkaPrijave = DateTime.Today, DatumZavrsetkaPrijave = DateTime.Today.AddDays(1), DatumOdrzavanja = DateTime.Today.AddDays(10), DuzinaTrajanja = 1, Organizator = "O", Email = "a@a.com", KontaktTelefon = "123", TipPrijave = TipPrijave.PojedinacneBorbe };
            var dto = mapper.ToDto(t);
            Assert.Equal(t.Naziv, dto.Naziv);
            Assert.Equal(t.TipPrijave, dto.TipPrijave);
        }

        [Fact]
        public void ToEntity_MapsCorrectly()
        {
            var mapper = new TurnirMapiranje();
            var dto = new Diplomski.Aplikacija.DTOs.TurnirDto { Id = 2, Naziv = "TT", Grad = "G2", Drzava = "D2", MestoOdrzavanja = "M2", DatumPocetkaPrijave = DateTime.Today, DatumZavrsetkaPrijave = DateTime.Today.AddDays(2), DatumOdrzavanja = DateTime.Today.AddDays(12), DuzinaTrajanja = 2, Organizator = "Org", Email = "x@x.com", KontaktTelefon = "321", TipPrijave = TipPrijave.EkipnoBorbe };
            var ent = mapper.ToEntity(dto);
            Assert.Equal(dto.Naziv, ent.Naziv);
            Assert.Equal(dto.TipPrijave, ent.TipPrijave);
        }
    }
}
