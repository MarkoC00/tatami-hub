using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.DTOs
{
    public class KataKategorijaDto
    {
        public int Id { get; set; }
        public int SezonaId { get; set; }
        public int UzrasnaKategorijaId { get; set; }
        public TipTakmicenja TipTakmicenja { get; set; }
        public bool Apsolutno { get; set; }
        public bool Ekipno { get; set; }
        public string Oznaka { get; set; } = null!;
        public int Redosled { get; set; }
        public List<Klasa> Klase { get; set; } = new List<Klasa>();
    }
}
