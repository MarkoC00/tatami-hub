namespace Diplomski.Domen.Entiteti
{
    // Tezinska kategorija za borbe, vezana za uzrasnu kategoriju, pol i tip takmicenja.
    // Klasa je popunjena samo kod kadeta (A/B podela), inace null.
    public class TezinskaKategorija
    {
        public int Id { get; set; }
        public int SezonaId { get; set; }
        public Sezona? Sezona { get; set; }
        public int UzrasnaKategorijaId { get; set; }
        public UzrasnaKategorija? UzrasnaKategorija { get; set; }

        public Pol Pol { get; set; }
        public TipTakmicenja TipTakmicenja { get; set; }
        public TezinskaKlasa? Klasa { get; set; }

        // Oznaka za prikaz, npr. "-52", "+84".
        public string Oznaka { get; set; } = null!;
        // Gornja granica tezine u kg (ukljucivo). null = otvorena ("+") kategorija.
        public decimal? GranicaDo { get; set; }

        public int Redosled { get; set; }
    }
}
