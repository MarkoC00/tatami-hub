using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Infrastruktura.Repos
{
    public class TurnirTakmicarRepozitorijum : ITurnirTakmicarRepozitorijum
    {
        private readonly ApplicationDbContext _baza;

        public TurnirTakmicarRepozitorijum(ApplicationDbContext baza)
        {
            _baza = baza;
        }

        public async Task DodajAsync(TurnirTakmicar turnirTakmicar)
        {
            await _baza.TurnirTakmicari.AddAsync(turnirTakmicar);
        }

        public async Task<IEnumerable<TurnirTakmicar>> DajSveAsync()
        {
            return await _baza.TurnirTakmicari
                .AsNoTracking()
                .Include(tt => tt.Takmicar)
                    .ThenInclude(t => t!.Klub)
                .Include(tt => tt.KataKategorija)
                .Include(tt => tt.TezinskaKategorija)
                .ToListAsync();
        }

        public async Task<TurnirTakmicar?> DajPoIdAsync(int id)
        {
            return await _baza.TurnirTakmicari.FindAsync(id);
        }

        public async Task SnimiPromeneAsync()
        {
            await _baza.SaveChangesAsync();
        }

        public async Task ObrisiAsync(int id)
        {
            var turnirTakmicar = await _baza.TurnirTakmicari.FindAsync(id);
            if (turnirTakmicar != null) _baza.TurnirTakmicari.Remove(turnirTakmicar);
        }
    }
}
