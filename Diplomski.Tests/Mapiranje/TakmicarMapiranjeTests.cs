using Xunit;
using Diplomski.Prezentacija.Mapiranje;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Tests.Mapiranje
{
    public class TakmicarMapiranjeTests
    {
        [Fact]
        public void UDto_MapiraIspravno()
        {
            var mapiranje = new TakmicarMapiranje();
            var takmicar = new Takmicar { Id = 1, KlubId = 1, Ime = "Pera", Prezime = "Peric", DatumRodjenja = DateTime.Today.AddYears(-20), Pol = Pol.muski, Tezina = 70, Pojas = Pojas.beli };
            var dto = mapiranje.UDto(takmicar);
            Assert.Equal(takmicar.Ime, dto.Ime);
            Assert.Equal(takmicar.Prezime, dto.Prezime);
        }

        [Fact]
        public void UEntitet_MapiraIspravno()
        {
            var mapiranje = new TakmicarMapiranje();
            var dto = new Diplomski.Aplikacija.DTOs.TakmicarDto { Id = 3, KlubId = 1, Ime = "M", Prezime = "N", DatumRodjenja = DateTime.Today.AddYears(-18), Pol = Pol.zenski, Tezina = 60, Pojas = Pojas.zuti };
            var entitet = mapiranje.UEntitet(dto);
            Assert.Equal(dto.Ime, entitet.Ime);
            Assert.Equal(dto.Pojas, entitet.Pojas);
        }
    }
}
