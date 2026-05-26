using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.Interfejsi
{
    public interface IZrebRepozitorijum
    {
        Task<bool> PostojiZaTurnirAsync(int turnirId);
        Task DodajAsync(Zreb draw);
        Task ObrisiAsync(int drawId);
        Task<Diplomski.Domen.Entiteti.Zreb?> DajPoTurniruAsync(int turnirId);
        Task SnimiPromeneAsync();
    }
}
