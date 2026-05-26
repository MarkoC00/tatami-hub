using Xunit;
using Diplomski.Prezentacija.Mapiranje;
using Diplomski.Domen.Entiteti;
using System;

namespace Diplomski.Tests.Mapiranje
{
    public class TakmicarMapiranjeTests
    {
        [Fact]
        public void ToDto_MapsCorrectly()
        {
            var mapper = new TakmicarMapiranje();
            var t = new Takmicar { Id = 1, KlubId = 1, Ime = "Pera", Prezime = "Peric", DatumRodjenja = DateTime.Today.AddYears(-20), Pol = Pol.muski, Tezina = 70, Pojas = Pojas.beli };
            var dto = mapper.ToDto(t);
            Assert.Equal(t.Ime, dto.Ime);
            Assert.Equal(t.Prezime, dto.Prezime);
        }

        [Fact]
        public void ToEntity_MapsCorrectly()
        {
            var mapper = new TakmicarMapiranje();
            var dto = new Diplomski.Aplikacija.DTOs.TakmicarDto { Id = 3, KlubId = 1, Ime = "M", Prezime = "N", DatumRodjenja = DateTime.Today.AddYears(-18), Pol = Pol.zenski, Tezina = 60, Pojas = Pojas.zuti };
            var ent = mapper.ToEntity(dto);
            Assert.Equal(dto.Ime, ent.Ime);
            Assert.Equal(dto.Pojas, ent.Pojas);
        }
    }
}
