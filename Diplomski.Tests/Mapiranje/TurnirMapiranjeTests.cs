using Xunit;
using Diplomski.Prezentacija.Mapiranje;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Tests.Mapiranje
{
    public class TurnirMapiranjeTests
    {
        [Fact]
        public void UDto_MapiraIspravno()
        {
            var mapiranje = new TurnirMapiranje();
            var turnir = new Turnir { Id = 1, Naziv = "T", Grad = "G", Drzava = "D", MestoOdrzavanja = "M", DatumPocetkaPrijave = DateTime.Today, DatumZavrsetkaPrijave = DateTime.Today.AddDays(1), DatumOdrzavanja = DateTime.Today.AddDays(10), DuzinaTrajanja = 1, Organizator = "O", Email = "a@a.com", KontaktTelefon = "123", TipPrijave = TipPrijave.PojedinacneBorbe };
            var dto = mapiranje.UDto(turnir);
            Assert.Equal(turnir.Naziv, dto.Naziv);
            Assert.Equal(turnir.TipPrijave, dto.TipPrijave);
        }

        [Fact]
        public void UEntitet_MapiraIspravno()
        {
            var mapiranje = new TurnirMapiranje();
            var dto = new Diplomski.Aplikacija.DTOs.TurnirDto { Id = 2, Naziv = "TT", Grad = "G2", Drzava = "D2", MestoOdrzavanja = "M2", DatumPocetkaPrijave = DateTime.Today, DatumZavrsetkaPrijave = DateTime.Today.AddDays(2), DatumOdrzavanja = DateTime.Today.AddDays(12), DuzinaTrajanja = 2, Organizator = "Org", Email = "x@x.com", KontaktTelefon = "321", TipPrijave = TipPrijave.EkipnoBorbe };
            var entitet = mapiranje.UEntitet(dto);
            Assert.Equal(dto.Naziv, entitet.Naziv);
            Assert.Equal(dto.TipPrijave, entitet.TipPrijave);
        }
    }
}
