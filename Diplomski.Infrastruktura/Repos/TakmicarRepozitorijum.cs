using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Diplomski.Infrastruktura.Repos
{
    public class TakmicarRepozitorijum : ITakmicarRepozitorijum
    {
        private readonly ApplicationDbContext _db;

        public TakmicarRepozitorijum(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task DodajAsync(Takmicar t)
        {
            await _db.Takmicari.AddAsync(t);
        }

        public async Task<IEnumerable<Takmicar>> DajSveAsync()
        {
            return await _db.Takmicari.ToListAsync();
        }

        public async Task<Takmicar?> DajPoIdAsync(int id)
        {
            return await _db.Takmicari.FindAsync(id);
        }

        public async Task SnimiPromeneAsync()
        {
            await _db.SaveChangesAsync();
        }

        public async Task AzurirajAsync(Takmicar t)
        {
            _db.Takmicari.Update(t);
        }

        public async Task ObrisiAsync(int id)
        {
            var t = await _db.Takmicari.FindAsync(id);
            if (t != null) _db.Takmicari.Remove(t);
        }
    }
}
