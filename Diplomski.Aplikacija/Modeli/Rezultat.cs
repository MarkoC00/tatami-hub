namespace Diplomski.Aplikacija.Modeli
{
    public class Rezultat<T>
    {
        public T? Vrednost { get; init; }
        public string? Greska { get; init; }
        public bool Uspesno => Greska is null;

        public static Rezultat<T> Ok(T vrednost) => new() { Vrednost = vrednost };
        public static Rezultat<T> Neuspesno(string poruka) => new() { Greska = poruka };
    }

    public class Rezultat
    {
        public string? Greska { get; init; }
        public bool Uspesno => Greska is null;

        public static Rezultat Ok() => new();
        public static Rezultat Neuspesno(string poruka) => new() { Greska = poruka };
    }
}
