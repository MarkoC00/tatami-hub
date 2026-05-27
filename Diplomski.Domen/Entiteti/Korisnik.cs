namespace Diplomski.Domen.Entiteti
{
    public class Korisnik
    {
        public int Id { get; set; }
        public string KorisnikIme { get; set; } = null!;
        public string LozinkaHash { get; set; } = null!;
        public Uloga Uloga { get; set; }
        public int? KlubId { get; set; }
        public Klub? Klub { get; set; }
    }
}
