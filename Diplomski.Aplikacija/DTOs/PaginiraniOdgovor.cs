namespace Diplomski.Aplikacija.DTOs
{
    public class PaginiraniOdgovor<T>
    {
        public IEnumerable<T> Stavke { get; init; } = [];
        public int Ukupno { get; init; }
        public int Stranica { get; init; }
        public int VelicinaStranice { get; init; }
        public int UkupnoStranica => VelicinaStranice > 0 ? (int)Math.Ceiling((double)Ukupno / VelicinaStranice) : 0;
    }
}
