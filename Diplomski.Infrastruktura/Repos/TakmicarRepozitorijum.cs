using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Infrastruktura.Repos
{
    public class TakmicarRepozitorijum : ITakmicarRepozitorijum
    {
        private readonly ApplicationDbContext _baza;

        public TakmicarRepozitorijum(ApplicationDbContext baza)
        {
            _baza = baza;
        }

        public async Task DodajAsync(Takmicar takmicar)
        {
            await _baza.Takmicari.AddAsync(takmicar);
        }

        public async Task<IEnumerable<Takmicar>> DajSveAsync()
        {
            return await _baza.Takmicari.AsNoTracking().Include(t => t.Klub).ToListAsync();
        }

        public async Task<Takmicar?> DajPoIdAsync(int id)
        {
            return await _baza.Takmicari.Include(t => t.Klub).FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task SnimiPromeneAsync()
        {
            await _baza.SaveChangesAsync();
        }

        public async Task AzurirajAsync(Takmicar takmicar)
        {
            _baza.Takmicari.Update(takmicar);
        }

        public async Task ObrisiAsync(int id)
        {
            var takmicar = await _baza.Takmicari.FindAsync(id);
            if (takmicar != null) _baza.Takmicari.Remove(takmicar);
        }
    }
}
