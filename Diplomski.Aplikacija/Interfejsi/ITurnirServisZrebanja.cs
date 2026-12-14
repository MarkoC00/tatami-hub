namespace Diplomski.Aplikacija.Interfejsi
{
    public interface ITurnirServisZrebanja
    {
        Task<DTOs.RezultatiZrebaDto> NapraviZrebAsync(int turnirId);
        Task<DTOs.RezultatiZrebaDto?> DajZrebAsync(int turnirId);
        // Sets the winner of a match, cascades to next round, returns updated match list for the category.
        Task<List<DTOs.MecZrebanjaDto>> PostaviPobednikaAsync(int mecId, int pobednikId);
        Task<List<Domen.Entiteti.TipPrijave>> EligibilneKategorijeAsync(int turnirId, int takmicarId);
        // Konkretne kata i tezinske kategorije koje takmicar moze da izabere pri prijavi.
        Task<DTOs.DostupneKategorijeDto> DostupneKategorijeAsync(int turnirId, int takmicarId);
        Task<DTOs.EkipniZrebDto> NapraviEkipniZrebAsync(int turnirId);
    }
}
