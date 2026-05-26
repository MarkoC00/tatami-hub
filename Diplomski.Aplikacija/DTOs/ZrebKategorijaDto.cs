namespace Diplomski.Aplikacija.DTOs
{
    public class ZrebKategorijaDto
    {
        public string Naziv { get; set; } = null!;
        public List<ZrebDto> Prijave { get; set; } = new List<ZrebDto>();
    }
}
