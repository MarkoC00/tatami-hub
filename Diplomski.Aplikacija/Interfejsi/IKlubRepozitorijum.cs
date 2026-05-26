using Diplomski.Domen.Entiteti;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Diplomski.Aplikacija.Interfejsi
{
    // Interfejs repozitorijuma za entitet Klub - CRUD operacije
    public interface IKlubRepozitorijum
    {
        Task<IEnumerable<Klub>> DajSveAsync();
        Task<Klub?> DajPoIdAsync(int id);
        Task DodajAsync(Klub klub);
        Task AzurirajAsync(Klub klub);
        Task ObrisiAsync(int id);
        Task SnimiPromeneAsync();
    }
}
