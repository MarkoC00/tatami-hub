using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.Interfejsi
{
    public interface IEkipaRepozitorijum
    {
        Task<IEnumerable<Ekipa>> DajZaTurnirAsync(int turnirId);
        Task<Ekipa?> DajPoIdAsync(int ekipaId);
        Task DodajAsync(Ekipa ekipa);
        Task ZameniClanoveAsync(int ekipaId, IEnumerable<int> takmicarIds);
        Task ObrisiAsync(int ekipaId);
        Task<List<Takmicar>> DajTakmicarePoIdsAsync(IEnumerable<int> ids);
        Task<bool> PostojiKonfliktAsync(int turnirId, TipPrijave tip, IEnumerable<int> takmicarIds, int? ignoriraniEkipaId);
        Task SnimiPromeneAsync();
    }
}
