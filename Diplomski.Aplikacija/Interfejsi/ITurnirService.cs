namespace Diplomski.Aplikacija.Interfejsi
{
    public interface ITurnirServis
    {
        Task<bool> MozeLiTakmicarDaSePrijavi(int turnirId, int takmicarId);
    }
}
