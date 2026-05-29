namespace Diplomski.Domen.Entiteti
{
    // Trajna sablonska uzrasna kategorija — postojana izmedju sezona.
    // Admin pri kreiranju nove sezone unosi samo godiste opsega (UzrasnaKategorija per-sezona),
    // a sve ostalo (naziv, disciplina, dozvoljene klase APS pravila) dolazi sa sablona.
    public class UzrasnaKategorijaTemplate
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = null!;
        public Disciplina Disciplina { get; set; }
        public int Redosled { get; set; }
        public DozvoljeneKlase DozvoljeneKlase { get; set; } = DozvoljeneKlase.Sve;
    }
}
