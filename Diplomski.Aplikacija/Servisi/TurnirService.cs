using Diplomski.Aplikacija.Interfejsi;

namespace Diplomski.Aplikacija.Servisi
{
    public class TurnirServis : ITurnirServis
    {
        private readonly ITurnirRepozitorijum _turnirRepozitorijum;
        private readonly ITakmicarRepozitorijum _takmicarRepozitorijum;

        public TurnirServis(ITurnirRepozitorijum turnirRepozitorijum, ITakmicarRepozitorijum takmicarRepozitorijum)
        {
            _turnirRepozitorijum = turnirRepozitorijum;
            _takmicarRepozitorijum = takmicarRepozitorijum;
        }

        public async Task<bool> MozeLiTakmicarDaSePrijavi(int turnirId, int takmicarId)
        {
            var turnir = await _turnirRepozitorijum.DajPoIdAsync(turnirId);
            var takmicar = await _takmicarRepozitorijum.DajPoIdAsync(takmicarId);
            if (turnir == null || takmicar == null) return false;
            if (DateTime.Now < turnir.DatumPocetkaPrijave || DateTime.Now > turnir.DatumZavrsetkaPrijave) return false;
            return true;
        }
    }
}
