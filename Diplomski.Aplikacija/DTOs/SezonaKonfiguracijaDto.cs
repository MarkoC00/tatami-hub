namespace Diplomski.Aplikacija.DTOs
{
    // Puna konfiguracija sezone sa svim kategorijama (za admin prikaz/izmenu).
    public class SezonaKonfiguracijaDto
    {
        public SezonaDto Sezona { get; set; } = null!;
        public List<UzrasnaKategorijaDto> UzrasneKategorije { get; set; } = new();
        public List<TezinskaKategorijaDto> TezinskeKategorije { get; set; } = new();
        public List<KataKategorijaDto> KataKategorije { get; set; } = new();
    }
}
