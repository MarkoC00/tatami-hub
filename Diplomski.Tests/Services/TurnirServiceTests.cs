using Xunit;
using Moq;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Aplikacija.Servisi;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Tests.Services
{
    public class TurnirServisTests
    {
        [Fact]
        public async Task MozeLiTakmicarDaSePrijavi_VracaFalse_AkoNedostaje()
        {
            var mockTurnirRepo = new Mock<ITurnirRepozitorijum>();
            var mockTakmicarRepo = new Mock<ITakmicarRepozitorijum>();
            mockTurnirRepo.Setup(r => r.DajPoIdAsync(It.IsAny<int>())).ReturnsAsync((Turnir?)null);
            mockTakmicarRepo.Setup(r => r.DajPoIdAsync(It.IsAny<int>())).ReturnsAsync((Takmicar?)null);

            var servis = new TurnirServis(mockTurnirRepo.Object, mockTakmicarRepo.Object);
            var rezultat = await servis.MozeLiTakmicarDaSePrijavi(1, 1);
            Assert.False(rezultat);
        }

        [Fact]
        public async Task MozeLiTakmicarDaSePrijavi_VracaTrue_KadPostoji()
        {
            var mockTurnirRepo = new Mock<ITurnirRepozitorijum>();
            var mockTakmicarRepo = new Mock<ITakmicarRepozitorijum>();
            mockTurnirRepo.Setup(r => r.DajPoIdAsync(It.IsAny<int>())).ReturnsAsync(new Turnir { Id = 1, Naziv = "T", DatumPocetkaPrijave = DateTime.Now.AddDays(-1), DatumZavrsetkaPrijave = DateTime.Now.AddDays(1) });
            mockTakmicarRepo.Setup(r => r.DajPoIdAsync(It.IsAny<int>())).ReturnsAsync(new Takmicar { Id = 1, Ime = "Pera", Prezime = "Peric" });

            var servis = new TurnirServis(mockTurnirRepo.Object, mockTakmicarRepo.Object);
            var rezultat = await servis.MozeLiTakmicarDaSePrijavi(1, 1);
            Assert.True(rezultat);
        }
    }
}
