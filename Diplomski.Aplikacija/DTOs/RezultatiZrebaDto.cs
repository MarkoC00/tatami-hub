namespace Diplomski.Aplikacija.DTOs
{
    public class RezultatiZrebaDto
    {
        public int TurnirId { get; set; }
        public DateTime Napravljeno { get; set; }
        public List<ZrebKategorijaDto> Kategorije { get; set; } = new List<ZrebKategorijaDto>();
    }
}
