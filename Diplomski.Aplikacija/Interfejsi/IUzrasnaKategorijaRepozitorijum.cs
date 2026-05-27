using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.Interfejsi
{
    public interface IUzrasnaKategorijaRepozitorijum
    {
        Task<IEnumerable<UzrasnaKategorija>> DajPoSezoniAsync(int sezonaId);
        Task<UzrasnaKategorija?> DajPoIdAsync(int id);
        Task DodajAsync(UzrasnaKategorija kategorija);
        Task AzurirajAsync(UzrasnaKategorija kategorija);
        Task ObrisiAsync(int id);
        Task SnimiPromeneAsync();
    }
}
