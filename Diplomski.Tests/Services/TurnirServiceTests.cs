using Xunit;
using Moq;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Aplikacija.Servisi;
using System.Threading.Tasks;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Tests.Services
{
    public class TurnirServiceTests
    {
        [Fact]
        public async Task MozeLiTakmicarDaSePrijavi_ReturnsFalse_IfMissing()
        {
            var mockTurnirRepo = new Mock<ITurnirRepozitorijum>();
            var mockTakmicarRepo = new Mock<ITakmicarRepozitorijum>();
            mockTurnirRepo.Setup(r => r.DajPoIdAsync(It.IsAny<int>())).ReturnsAsync((Turnir?)null);
            mockTakmicarRepo.Setup(r => r.DajPoIdAsync(It.IsAny<int>())).ReturnsAsync((Takmicar?)null);

            var service = new TurnirService(mockTurnirRepo.Object, mockTakmicarRepo.Object);
            var result = await service.MozeLiTakmicarDaSePrijavi(1, 1);
            Assert.False(result);
        }

        [Fact]
        public async Task MozeLiTakmicarDaSePrijavi_ReturnsTrue_WhenExists()
        {
            var mockTurnirRepo = new Mock<ITurnirRepozitorijum>();
            var mockTakmicarRepo = new Mock<ITakmicarRepozitorijum>();
            mockTurnirRepo.Setup(r => r.DajPoIdAsync(It.IsAny<int>())).ReturnsAsync(new Turnir { Id = 1, Naziv = "T" });
            mockTakmicarRepo.Setup(r => r.DajPoIdAsync(It.IsAny<int>())).ReturnsAsync(new Takmicar { Id = 1, Ime = "Pera", Prezime = "Peric" });

            var service = new TurnirService(mockTurnirRepo.Object, mockTakmicarRepo.Object);
            var result = await service.MozeLiTakmicarDaSePrijavi(1, 1);
            Assert.True(result);
        }
    }
}
