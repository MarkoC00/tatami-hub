using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.DTOs
{
    public class TezinskaKategorijaDto
    {
        public int Id { get; set; }
        public int SezonaId { get; set; }
        public int UzrasnaKategorijaId { get; set; }
        public Pol Pol { get; set; }
        public TipTakmicenja TipTakmicenja { get; set; }
        public TezinskaKlasa? Klasa { get; set; }
        public string Oznaka { get; set; } = null!;
        public decimal? GranicaDo { get; set; }
        public int Redosled { get; set; }
    }
}
