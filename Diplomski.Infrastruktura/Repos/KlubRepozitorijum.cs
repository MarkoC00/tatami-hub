using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Infrastruktura.Repos
{
    public class KlubRepozitorijum : IKlubRepozitorijum
    {
        private readonly ApplicationDbContext _baza;

        public KlubRepozitorijum(ApplicationDbContext baza)
        {
            _baza = baza;
        }

        public async Task DodajAsync(Klub klub)
        {
            await _baza.Klubovi.AddAsync(klub);
        }

        public async Task<IEnumerable<Klub>> DajSveAsync()
        {
            return await _baza.Klubovi.AsNoTracking().ToListAsync();
        }

        public async Task<Klub?> DajPoIdAsync(int id)
        {
            return await _baza.Klubovi.FindAsync(id);
        }

        public async Task SnimiPromeneAsync()
        {
            await _baza.SaveChangesAsync();
        }

        public async Task AzurirajAsync(Klub klub)
        {
            _baza.Klubovi.Update(klub);
        }

        public async Task ObrisiAsync(int id)
        {
            var klub = await _baza.Klubovi.FindAsync(id);
            if (klub != null) _baza.Klubovi.Remove(klub);
        }
    }
}
