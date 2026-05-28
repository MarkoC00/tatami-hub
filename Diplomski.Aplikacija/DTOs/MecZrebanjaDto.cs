namespace Diplomski.Aplikacija.DTOs
{
    public class MecTakmicarDto
    {
        public int PrijavaId { get; set; }
        public int TakmicarId { get; set; }
        public string Ime { get; set; } = null!;
        public string Prezime { get; set; } = null!;
        public string? Klub { get; set; }
        public string? Grad { get; set; }
        public int Pozicija { get; set; }
    }

    public class MecZrebanjaDto
    {
        public int Id { get; set; }
        public int? Noga { get; set; }
        public int Runda { get; set; }
        public int BrojMecaURundi { get; set; }
        public MecTakmicarDto? Takmicar1 { get; set; }
        public bool Takmicar1JeBye { get; set; }
        public MecTakmicarDto? Takmicar2 { get; set; }
        public bool Takmicar2JeBye { get; set; }
        public MecTakmicarDto? Pobednik { get; set; }
        public bool JeTreceMesto { get; set; }
        public bool JeFinale { get; set; }
    }
}
