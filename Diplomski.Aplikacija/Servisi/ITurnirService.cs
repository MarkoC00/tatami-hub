namespace Diplomski.Aplikacija.Servisi
{
    public interface ITurnirService
    {
        Task<bool> MozeLiTakmicarDaSePrijavi(int turnirId, int takmicarId);
    }
}
