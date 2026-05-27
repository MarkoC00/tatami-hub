using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.Interfejsi
{
    public interface IKorisnikRepozitorijum
    {
        Task<Korisnik?> DajPoKorisnikImenuAsync(string korisnikIme);
        Task<bool> PostojiKorisnikImeAsync(string korisnikIme);
        Task DodajAsync(Korisnik korisnik);
        Task SnimiPromeneAsync();
    }
}
