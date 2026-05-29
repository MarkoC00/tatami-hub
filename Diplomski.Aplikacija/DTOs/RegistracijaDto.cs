namespace Diplomski.Aplikacija.DTOs
{
    public class RegistracijaDto
    {
        public string KorisnikIme { get; set; } = null!;
        public string Lozinka { get; set; } = null!;

        // Podaci o klubu
        public string KlubNaziv { get; set; } = null!;
        public string Grad { get; set; } = null!;
        public string Drzava { get; set; } = null!;
        public string Adresa { get; set; } = null!;
        public int PostanskiBroj { get; set; }
        public string BrojTelefona { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Trener { get; set; }
    }
}
