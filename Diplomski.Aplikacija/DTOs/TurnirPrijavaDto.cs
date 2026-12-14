using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.DTOs
{
    public class TurnirPrijavaDto
    {
        public int TakmicarId { get; set; }
        public List<TipPrijave> TipoviPrijave { get; set; } = new();

        // Izabrane kata kategorije za PojedinacneKate (jedna ili vise). null = bez izbora (zreb odredjuje).
        public List<int>? KataKategorijeIds { get; set; }

        // Izabrana tezinska kategorija za PojedinacneBorbe. null = bez izbora (zreb odredjuje po tezini).
        public int? TezinskaKategorijaId { get; set; }

        // Izabrana ekipna kata kategorija za EkipnoKate. null = bez izbora (zreb odredjuje po uzrastu).
        public int? EkipnaKataKategorijaId { get; set; }
    }
}
