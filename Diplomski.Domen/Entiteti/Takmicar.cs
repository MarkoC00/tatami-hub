using Diplomski.Domen.Interfejsi;

namespace Diplomski.Domen.Entiteti
{
    public class Takmicar : IRevizija
    {
        public int Id { get; set; }
        public int KlubId { get; set; }
        public Klub? Klub { get; set; }
        public string Ime { get; set; } = null!;
        public string Prezime { get; set; } = null!;
        public DateTime DatumRodjenja { get; set; }
        public Pol Pol { get; set; }
        public decimal? Tezina { get; set; }
        public Pojas Pojas { get; set; }

        public bool Obrisan { get; set; } = false;
        public DateTime KreiranoU { get; set; }
        public DateTime? AzuriranjeU { get; set; }
    }
}
