using Diplomski.Domen.Entiteti;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Diplomski.Aplikacija.Interfejsi
{
    public interface ITurnirTakmicarRepozitorijum
    {
        Task<IEnumerable<TurnirTakmicar>> DajSveAsync();
        Task<TurnirTakmicar?> DajPoIdAsync(int id);
        Task DodajAsync(TurnirTakmicar t);
        Task ObrisiAsync(int id);
        Task SnimiPromeneAsync();
    }
}
