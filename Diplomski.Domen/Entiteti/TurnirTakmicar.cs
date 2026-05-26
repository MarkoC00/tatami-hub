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
    }
}