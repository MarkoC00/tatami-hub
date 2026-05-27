using System.Collections.Generic;

namespace Diplomski.Domen.Entiteti
{
    // Takmicarska sezona (npr. "2025/2026") koja grupise sve kategorije
    public class Sezona
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = null!;
        public bool Aktivna { get; set; }

        public ICollection<UzrasnaKategorija>? UzrasneKategorije { get; set; }
        public ICollection<TezinskaKategorija>? TezinskeKategorije { get; set; }
        public ICollection<KataKategorija>? KataKategorije { get; set; }
    }
}
