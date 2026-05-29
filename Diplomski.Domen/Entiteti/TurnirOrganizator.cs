namespace Diplomski.Domen.Entiteti
{
    // Dodela organizatorskog naloga konkretnom turniru.
    // Organizator vidi privatne podatke prijava samo za turnire koji su mu dodeljeni.
    public class TurnirOrganizator
    {
        public int Id { get; set; }
        public int TurnirId { get; set; }
        public Turnir? Turnir { get; set; }
        public int KorisnikId { get; set; }
        public Korisnik? Korisnik { get; set; }
    }
}
