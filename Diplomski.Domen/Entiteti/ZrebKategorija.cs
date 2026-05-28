using System.Collections.Generic;

namespace Diplomski.Domen.Entiteti
{
    public class ZrebKategorija
    {
        public int Id { get; set; }
        public int ZrebId { get; set; }
        public Zreb? Zreb { get; set; }
        public string Naziv { get; set; } = null!;
        public ICollection<PrijavaZrebanja>? Prijave { get; set; }
        public ICollection<MecZrebanja>? Mecevi { get; set; }
    }
}
