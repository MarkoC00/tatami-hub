namespace Diplomski.Domen.Entiteti
{
    // Bitmaska dozvoljenih klasa pojasa za uzrasnu kategoriju (APS pravila iz SKS).
    // Mapiranje:
    //   Poletarci (Little Pioneers) → C, D, E
    //   Pioniri                     → B, C, D, E
    //   Nade (Hopes)                → A, B, C, D, E
    //   Kadeti, Juniori, Mladi seniori, Seniori → svi pojasevi
    [System.Flags]
    public enum DozvoljeneKlase
    {
        Nista = 0,
        A = 1,
        B = 2,
        C = 4,
        D = 8,
        E = 16,
        Sve = A | B | C | D | E
    }
}
