using Diplomski.Aplikacija.DTOs;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.Interfejsi
{
    public interface IEkipaServis
    {
        Task<IEnumerable<EkipaDto>> DajZaTurnirAsync(int turnirId);
        Task<EkipaDto?> DajPoIdAsync(int ekipaId);
        Task<(EkipaDto? ekipa, string? greska)> KreirajAsync(int turnirId, int klubId, TipPrijave tip, EkipaKreiranjeDto dto);
        Task<(EkipaDto? ekipa, string? greska)> AzurirajAsync(int ekipaId, int? ogranicenjeKlubId, EkipaKreiranjeDto dto);
        Task<bool> ObrisiAsync(int ekipaId, int? ogranicenjeKlubId);
    }
}
