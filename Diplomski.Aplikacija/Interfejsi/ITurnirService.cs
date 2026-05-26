namespace Diplomski.Aplikacija.Interfejsi
{
    public interface ITurnirService
    {
        Task<bool> MozeLiTakmicarDaSePrijavi(int turnirId, int takmicarId);
    }
}
