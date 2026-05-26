using Diplomski.Domen.Entiteti;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Diplomski.Aplikacija.Interfejsi
{
    public interface ITakmicarRepozitorijum
    {
        Task<IEnumerable<Takmicar>> DajSveAsync();
        Task<Takmicar?> DajPoIdAsync(int id);
        Task DodajAsync(Takmicar t);
        Task AzurirajAsync(Takmicar t);
        Task ObrisiAsync(int id);
        Task SnimiPromeneAsync();
    }
}
