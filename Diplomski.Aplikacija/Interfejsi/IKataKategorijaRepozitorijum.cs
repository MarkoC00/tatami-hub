using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.Interfejsi
{
    public interface IKataKategorijaRepozitorijum
    {
        Task<IEnumerable<KataKategorija>> DajPoSezoniAsync(int sezonaId);
        Task<KataKategorija?> DajPoIdAsync(int id);
        Task DodajAsync(KataKategorija kategorija);
        Task AzurirajAsync(KataKategorija kategorija);
        // Brise sve postojece veze sa klasama za datu kata kategoriju (pre zamene novim).
        Task ObrisiKlaseAsync(int kataKategorijaId);
        Task ObrisiAsync(int id);
        Task SnimiPromeneAsync();
    }
}
