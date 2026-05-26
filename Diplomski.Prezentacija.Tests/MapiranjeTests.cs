using Diplomski.Prezentacija.Mapiranje;
using Diplomski.Aplikacija.DTOs;
using Diplomski.Domen.Entiteti;
using Xunit;

namespace Diplomski.Prezentacija.Tests
{
    public class MapiranjeTests
    {
        [Fact]
        public void StudentEntitetUDto_MapiraIspravno()
        {
            var entitet = new Student { Id = 1, Ime = "Marko", Prezime = "Cupara", BrojIndeksa = "2021/001" };
            var dto = Mapiranja.StudentEntitetUDto(entitet);
            Assert.Equal(entitet.Id, dto.Id);
            Assert.Equal(entitet.Ime, dto.Ime);
            Assert.Equal(entitet.Prezime, dto.Prezime);
            Assert.Equal(entitet.BrojIndeksa, dto.BrojIndeksa);
        }

        [Fact]
        public void StudentDtoUEntitet_MapiraIspravno()
        {
            var dto = new StudentDto { Id = 2, Ime = "Ana", Prezime = "Peric", BrojIndeksa = "2022/002" };
            var entitet = Mapiranja.StudentDtoUEntitet(dto);
            Assert.Equal(dto.Id, entitet.Id);
            Assert.Equal(dto.Ime, entitet.Ime);
            Assert.Equal(dto.Prezime, entitet.Prezime);
            Assert.Equal(dto.BrojIndeksa, entitet.BrojIndeksa);
        }
    }
}
