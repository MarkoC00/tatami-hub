namespace Diplomski.Domen.Entiteti
{
    // Join entitet: jedan red po clanu ekipe (ocekivano 3 reda po Ekipi).
    public class EkipaTakmicar
    {
        public int Id { get; set; }
        public int EkipaId { get; set; }
        public Ekipa? Ekipa { get; set; }
        public int TakmicarId { get; set; }
        public Takmicar? Takmicar { get; set; }
    }
}
