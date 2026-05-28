using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.Interfejsi
{
    public interface IMecZrebanjaRepozitorijum
    {
        Task DodajViseAsync(IEnumerable<MecZrebanja> mecevi);
        Task<List<MecZrebanja>> DajZaKategorijuAsync(int zrebKategorijaId);
        Task<MecZrebanja?> DajPoIdAsync(int mecId);
        Task ObrisiZaKategorijuAsync(int zrebKategorijaId);
        Task SnimiPromeneAsync();
    }
}
