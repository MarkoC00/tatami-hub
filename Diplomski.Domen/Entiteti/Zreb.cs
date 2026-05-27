using System;
using System.Collections.Generic;

namespace Diplomski.Domen.Entiteti
{
    public class Zreb
    {
        public int Id { get; set; }
        public int TurnirId { get; set; }
        public Turnir? Turnir { get; set; }
        public DateTime NapravljenoU { get; set; }
        public ICollection<ZrebKategorija>? Kategorije { get; set; }
    }
}
