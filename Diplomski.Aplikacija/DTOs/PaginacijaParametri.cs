namespace Diplomski.Aplikacija.DTOs
{
    public record PaginacijaParametri(int Stranica = 1, int VelicinaStranice = 20)
    {
        public int Stranica { get; init; } = Math.Max(1, Stranica);
        public int VelicinaStranice { get; init; } = Math.Clamp(VelicinaStranice, 1, 100);
    }
}
