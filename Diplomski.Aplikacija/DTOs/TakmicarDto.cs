using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.DTOs
{
    public class TakmicarDto
    {
        public int Id { get; set; }
        public int KlubId { get; set; }
        public string Ime { get; set; } = null!;
        public string Prezime { get; set; } = null!;
        public DateTime DatumRodjenja { get; set; }
        public Pol Pol { get; set; }
        public decimal? Tezina { get; set; }
        public Pojas Pojas { get; set; }
        public string? KlubNaziv { get; set; }
    }
}