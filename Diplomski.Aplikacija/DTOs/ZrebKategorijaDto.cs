namespace Diplomski.Aplikacija.DTOs
{
    public class ZrebKategorijaDto
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = null!;
        // Kate categories: flat draw order; Borbe categories: also populated for reference
        public List<ZrebDto> Prijave { get; set; } = new List<ZrebDto>();
        // null for Kate categories; populated for Borbe categories
        public List<MecZrebanjaDto>? Mecevi { get; set; }
    }
}
