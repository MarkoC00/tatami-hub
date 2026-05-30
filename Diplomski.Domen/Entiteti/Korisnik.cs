using Diplomski.Domen.Interfejsi;

namespace Diplomski.Domen.Entiteti
{
    public class Korisnik : IRevizija
    {
        public int Id { get; set; }
        public string KorisnikIme { get; set; } = null!;
        public string LozinkaHash { get; set; } = null!;
        public Uloga Uloga { get; set; }
        public int? KlubId { get; set; }
        public Klub? Klub { get; set; }

        public DateTime KreiranoU { get; set; }
        public DateTime? AzuriranjeU { get; set; }
    }
}
