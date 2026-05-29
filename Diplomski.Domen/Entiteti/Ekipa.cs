namespace Diplomski.Domen.Entiteti
{
    // Ekipa: tim od 3 takmicara registrovan na turnir za EkipnoKate ili EkipnoBorbe.
    // Kata ekipa: dozvoljena vecinska polna kombinacija (3M, 3Z, 2M1Z, 2Z1M); Pol = vecinski pol.
    // Kumite ekipa: svi clanovi moraju biti istog pola; Pol = pol clanova.
    public class Ekipa
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = null!;
        public int KlubId { get; set; }
        public Klub? Klub { get; set; }
        public int TurnirId { get; set; }
        public Turnir? Turnir { get; set; }
        public TipPrijave TipPrijave { get; set; } // EkipnoKate ili EkipnoBorbe
        public Pol Pol { get; set; }
        public int UzrasnaKategorijaId { get; set; }
        public UzrasnaKategorija? UzrasnaKategorija { get; set; }
        public ICollection<EkipaTakmicar>? Clanovi { get; set; }
    }
}
