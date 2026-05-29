namespace Diplomski.Domen.Entiteti
{
    // Uzrasna kategorija (Poletarci, Pioniri, Nade, Kadeti, Juniori, Mladi seniori, Seniori)
    // definisana opsegom godista rodjenja. Kate i borbe imaju razlicite granice za seniore,
    // pa se cuvaju kao zasebni redovi po disciplini.
    public class UzrasnaKategorija
    {
        public int Id { get; set; }
        public int SezonaId { get; set; }
        public Sezona? Sezona { get; set; }
        public string Naziv { get; set; } = null!;
        public Disciplina Disciplina { get; set; }

        // Najstarije dozvoljeno godiste (manji broj). null = bez donje granice ("i stariji").
        public int? GodisteMin { get; set; }
        // Najmladje dozvoljeno godiste (veci broj). null = bez gornje granice ("i mladji").
        public int? GodisteMax { get; set; }

        public int Redosled { get; set; }

        // Veza ka trajnom sablonu. null = legacy red koji jos nije pripojen sablonu.
        public int? TemplateId { get; set; }
        public UzrasnaKategorijaTemplate? Template { get; set; }
    }
}
