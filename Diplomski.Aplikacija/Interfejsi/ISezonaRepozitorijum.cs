using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.Interfejsi
{
    public interface ISezonaRepozitorijum
    {
        Task<IEnumerable<Sezona>> DajSveAsync();
        Task<Sezona?> DajPoIdAsync(int id);
        // Ucitava sezonu sa svim kategorijama (uzrasne, tezinske, kata + klase).
        Task<Sezona?> DajSaKonfiguracijomAsync(int id);
        Task<Sezona?> DajAktivnuAsync();
        Task DodajAsync(Sezona sezona);
        Task AzurirajAsync(Sezona sezona);
        Task ObrisiAsync(int id);
        Task SnimiPromeneAsync();
    }
}
