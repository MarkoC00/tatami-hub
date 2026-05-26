namespace Diplomski.Domen.Entiteti
{
    public class PrijavaZrebanja
    {
        public int Id { get; set; }
        public int ZrebKategorijaId { get; set; }
        public ZrebKategorija? ZrebKategorija { get; set; }
        public int TakmicarId { get; set; }
        public Takmicar? Takmicar { get; set; }
        public int Pozicija { get; set; } // position in the draw order
    }
}
