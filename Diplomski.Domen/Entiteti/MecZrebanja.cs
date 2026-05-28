namespace Diplomski.Domen.Entiteti
{
    public class MecZrebanja
    {
        public int Id { get; set; }
        public int ZrebKategorijaId { get; set; }
        public ZrebKategorija? ZrebKategorija { get; set; }

        // null = grand final or grand 3rd place (crosses both legs)
        public int? Noga { get; set; }
        public int Runda { get; set; }
        public int BrojMecaURundi { get; set; }

        public int? Takmicar1Id { get; set; }
        public PrijavaZrebanja? Takmicar1 { get; set; }
        public bool Takmicar1JeBye { get; set; }

        public int? Takmicar2Id { get; set; }
        public PrijavaZrebanja? Takmicar2 { get; set; }
        public bool Takmicar2JeBye { get; set; }

        public int? PobednikId { get; set; }
        public PrijavaZrebanja? Pobednik { get; set; }

        public bool JeTreceMesto { get; set; }
        public bool JeFinale { get; set; }
    }
}
