namespace Diplomski.Aplikacija.DTOs
{
    public class TokenOdgovorDto
    {
        public string Token { get; set; } = null!;
        public string KorisnikIme { get; set; } = null!;
        public string Uloga { get; set; } = null!;
        public int? KlubId { get; set; }
    }
}
