using Xunit;
using Diplomski.Prezentacija.Mapiranje;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Tests.Mapiranje
{
    public class KlubMapiranjeTests
    {
        [Fact]
        public void UDto_MapiraIspravno()
        {
            var mapiranje = new KlubMapiranje();
            var klub = new Klub { Id = 1, Naziv = "K", Grad = "G", Drzava = "D", Adresa = "A", PostanskiBroj = 11000, BrojTelefona = "123", Email = "a@b.com", Trener = "T" };
            var dto = mapiranje.UDto(klub);
            Assert.Equal(klub.Id, dto.Id);
            Assert.Equal(klub.Naziv, dto.Naziv);
        }

        [Fact]
        public void UEntitet_MapiraIspravno()
        {
            var mapiranje = new KlubMapiranje();
            var dto = new Diplomski.Aplikacija.DTOs.KlubDto { Id = 2, Naziv = "K2", Grad = "G2", Drzava = "D2", Adresa = "A2", PostanskiBroj = 12000, BrojTelefona = "321", Email = "b@b.com", Trener = "T2" };
            var entitet = mapiranje.UEntitet(dto);
            Assert.Equal(dto.Id, entitet.Id);
            Assert.Equal(dto.Naziv, entitet.Naziv);
        }
    }
}
