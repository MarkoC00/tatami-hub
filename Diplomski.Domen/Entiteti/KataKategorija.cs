using System.Collections.Generic;

namespace Diplomski.Domen.Entiteti
{
    // Kata kategorija vezana za uzrasnu kategoriju i tip takmicenja.
    // Obuhvata jednu ili vise klasa pojasa (preko KataKategorijaKlasa).
    // Apsolutno = APS nivo (spaja sve klase u jednu kategoriju).
    public class KataKategorija
    {
        public int Id { get; set; }
        public int SezonaId { get; set; }
        public Sezona? Sezona { get; set; }
        public int UzrasnaKategorijaId { get; set; }
        public UzrasnaKategorija? UzrasnaKategorija { get; set; }

        public TipTakmicenja TipTakmicenja { get; set; }
        public bool Apsolutno { get; set; }
        public bool Ekipno { get; set; }

        public string Oznaka { get; set; } = null!;
        public int Redosled { get; set; }

        public ICollection<KataKategorijaKlasa>? Klase { get; set; }
    }
}
