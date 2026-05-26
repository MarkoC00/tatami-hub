namespace Diplomski.Aplikacija.DTOs
{
    // DTO objekat koji se koristi u aplikacionom sloju i prezentaciji
    public class StudentDto
    {
        public int Id { get; set; }
        public string Ime { get; set; } = null!;
        public string Prezime { get; set; } = null!;
        public string BrojIndeksa { get; set; } = null!;
    }
}