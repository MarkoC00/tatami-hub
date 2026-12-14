namespace Diplomski.Domen.Entiteti
{
    // Entitet za prijavu takmicara na turnir
    public class TurnirTakmicar
    {
        public int Id { get; set; }
        public int TurnirId { get; set; }
        public Turnir? Turnir { get; set; }
        public int TakmicarId { get; set; }
        public Takmicar? Takmicar { get; set; }
        public TipPrijave TipPrijave { get; set; }

        // Izabrana kata kategorija (samo za PojedinacneKate). Jedan takmicar moze imati vise
        // kata prijava na istom turniru — po jednu za svaku izabranu kategoriju (npr. C klasa i APS).
        // null = stara prijava bez izbora; zreb tada sam odredjuje kategoriju.
        public int? KataKategorijaId { get; set; }
        public KataKategorija? KataKategorija { get; set; }

        // Izabrana tezinska kategorija (samo za PojedinacneBorbe; tacno jedna po takmicaru).
        // null = stara prijava bez izbora; zreb tada odredjuje kategoriju po tezini.
        public int? TezinskaKategorijaId { get; set; }
        public TezinskaKategorija? TezinskaKategorija { get; set; }
    }
}