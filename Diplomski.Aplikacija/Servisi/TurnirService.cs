using Diplomski.Aplikacija.Interfejsi;
using System.Threading.Tasks;

namespace Diplomski.Aplikacija.Servisi
{
    public class TurnirService : ITurnirService
    {
        private readonly ITurnirRepozitorijum _turnirRepo;
        private readonly ITakmicarRepozitorijum _takmicarRepo;

        public TurnirService(ITurnirRepozitorijum turnirRepo, ITakmicarRepozitorijum takmicarRepo)
        {
            _turnirRepo = turnirRepo;
            _takmicarRepo = takmicarRepo;
        }

        public async Task<bool> MozeLiTakmicarDaSePrijavi(int turnirId, int takmicarId)
        {
            var turnir = await _turnirRepo.DajPoIdAsync(turnirId);
            var takmicar = await _takmicarRepo.DajPoIdAsync(takmicarId);
            if (turnir == null || takmicar == null) return false;
            // Simple rule: takmicar must belong to some klub (already ensured by FK), additional rules can be added
            return true;
        }
    }
}
