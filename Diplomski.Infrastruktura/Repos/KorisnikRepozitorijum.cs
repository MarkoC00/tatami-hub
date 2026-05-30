using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Infrastruktura.Repos
{
    public class KorisnikRepozitorijum : IKorisnikRepozitorijum
    {
        private readonly ApplicationDbContext _baza;

        public KorisnikRepozitorijum(ApplicationDbContext baza)
        {
            _baza = baza;
        }

        public async Task<Korisnik?> DajPoKorisnikImenuAsync(string korisnikIme)
        {
            return await _baza.Korisnici.AsNoTracking().Include(k => k.Klub).FirstOrDefaultAsync(k => k.KorisnikIme == korisnikIme);
        }

        public async Task<bool> PostojiKorisnikImeAsync(string korisnikIme)
        {
            return await _baza.Korisnici.AnyAsync(k => k.KorisnikIme == korisnikIme);
        }

        public async Task DodajAsync(Korisnik korisnik)
        {
            await _baza.Korisnici.AddAsync(korisnik);
        }

        public async Task SnimiPromeneAsync()
        {
            await _baza.SaveChangesAsync();
        }
    }
}
