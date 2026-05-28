using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.Interfejsi
{
    public interface ITezinskaKategorijaRepozitorijum
    {
        Task<IEnumerable<TezinskaKategorija>> DajPoSezoniAsync(int sezonaId);
        Task<TezinskaKategorija?> DajPoIdAsync(int id);
        Task DodajAsync(TezinskaKategorija kategorija);
        Task AzurirajAsync(TezinskaKategorija kategorija);
        Task ObrisiAsync(int id);
        Task SnimiPromeneAsync();
    }
}
