using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Diplomski.Infrastruktura.Repos
{
    public class TurnirRepozitorijum : ITurnirRepozitorijum
    {
        private readonly ApplicationDbContext _db;

        public TurnirRepozitorijum(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task DodajAsync(Turnir t)
        {
            await _db.Turniri.AddAsync(t);
        }

        public async Task<IEnumerable<Turnir>> DajSveAsync()
        {
            return await _db.Turniri.ToListAsync();
        }

        public async Task<Turnir?> DajPoIdAsync(int id)
        {
            return await _db.Turniri.FindAsync(id);
        }

        public async Task SnimiPromeneAsync()
        {
            await _db.SaveChangesAsync();
        }

        public async Task AzurirajAsync(Turnir t)
        {
            _db.Turniri.Update(t);
        }

        public async Task ObrisiAsync(int id)
        {
            var t = await _db.Turniri.FindAsync(id);
            if (t != null) _db.Turniri.Remove(t);
        }
    }
}
