namespace Diplomski.Aplikacija.DTOs
{
    // DTO za Klub - koristi se u prezentaciji i aplikacionom sloju
    public class KlubDto
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = null!;
        public string Grad { get; set; } = null!;
        public string Drzava { get; set; } = null!;
        public string Adresa { get; set; } = null!;
        public int PostanskiBroj { get; set; }
        public string Email { get; set; } = null!;
        public string BrojTelefona { get; set; } = null!;
        public string? Trener { get; set; }
    }
}