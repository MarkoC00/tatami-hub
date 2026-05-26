using Diplomski.Domen.Entiteti;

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
