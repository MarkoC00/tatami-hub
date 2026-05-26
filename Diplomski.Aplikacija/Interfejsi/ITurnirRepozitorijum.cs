using Diplomski.Domen.Entiteti;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Diplomski.Aplikacija.Interfejsi
{
    public interface ITurnirRepozitorijum
    {
        Task<IEnumerable<Turnir>> DajSveAsync();
        Task<Turnir?> DajPoIdAsync(int id);
        Task DodajAsync(Turnir t);
        Task AzurirajAsync(Turnir t);
        Task ObrisiAsync(int id);
        Task SnimiPromeneAsync();
    }
}
