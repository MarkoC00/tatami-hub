using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.DTOs
{
    public class UzrasnaKategorijaDto
    {
        public int Id { get; set; }
        public int SezonaId { get; set; }
        public string Naziv { get; set; } = null!;
        public Disciplina Disciplina { get; set; }
        public int? GodisteMin { get; set; }
        public int? GodisteMax { get; set; }
        public int Redosled { get; set; }
        public int? TemplateId { get; set; }
        public DozvoljeneKlase DozvoljeneKlase { get; set; } = DozvoljeneKlase.Sve;
    }

    public class UzrasnaKategorijaTemplateDto
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = null!;
        public Disciplina Disciplina { get; set; }
        public int Redosled { get; set; }
        public DozvoljeneKlase DozvoljeneKlase { get; set; }
    }
}
