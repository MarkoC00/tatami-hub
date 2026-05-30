using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Infrastruktura.Repos
{
    public class TurnirRepozitorijum : ITurnirRepozitorijum
    {
        private readonly ApplicationDbContext _baza;

        public TurnirRepozitorijum(ApplicationDbContext baza)
        {
            _baza = baza;
        }

        public async Task DodajAsync(Turnir turnir)
        {
            await _baza.Turniri.AddAsync(turnir);
        }

        public async Task<IEnumerable<Turnir>> DajSveAsync()
        {
            return await _baza.Turniri.AsNoTracking().Include(t => t.PrijavljeniTakmicari).ToListAsync();
        }

        public async Task<Turnir?> DajPoIdAsync(int id)
        {
            return await _baza.Turniri.Include(t => t.PrijavljeniTakmicari).FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task SnimiPromeneAsync()
        {
            await _baza.SaveChangesAsync();
        }

        public async Task AzurirajAsync(Turnir turnir)
        {
            _baza.Turniri.Update(turnir);
        }

        public async Task ObrisiAsync(int id)
        {
            var turnir = await _baza.Turniri.FindAsync(id);
            if (turnir != null) _baza.Turniri.Remove(turnir);
        }
    }
}
