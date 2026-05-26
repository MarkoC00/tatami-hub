using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Diplomski.Infrastruktura.Repos
{
    public class TurnirTakmicarRepozitorijum : ITurnirTakmicarRepozitorijum
    {
        private readonly ApplicationDbContext _db;

        public TurnirTakmicarRepozitorijum(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task DodajAsync(TurnirTakmicar t)
        {
            await _db.TurnirTakmicari.AddAsync(t);
        }

        public async Task<IEnumerable<TurnirTakmicar>> DajSveAsync()
        {
            return await _db.TurnirTakmicari.ToListAsync();
        }

        public async Task<TurnirTakmicar?> DajPoIdAsync(int id)
        {
            return await _db.TurnirTakmicari.FindAsync(id);
        }

        public async Task SnimiPromeneAsync()
        {
            await _db.SaveChangesAsync();
        }

        public async Task ObrisiAsync(int id)
        {
            var t = await _db.TurnirTakmicari.FindAsync(id);
            if (t != null) _db.TurnirTakmicari.Remove(t);
        }
    }
}
