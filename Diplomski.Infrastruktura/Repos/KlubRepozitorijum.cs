using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Diplomski.Infrastruktura.Repos
{
    public class KlubRepozitorijum : IKlubRepozitorijum
    {
        private readonly ApplicationDbContext _db;

        public KlubRepozitorijum(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task DodajAsync(Klub klub)
        {
            await _db.Klubovi.AddAsync(klub);
        }

        public async Task<IEnumerable<Klub>> DajSveAsync()
        {
            return await _db.Klubovi.ToListAsync();
        }

        public async Task<Klub?> DajPoIdAsync(int id)
        {
            return await _db.Klubovi.FindAsync(id);
        }

        public async Task SnimiPromeneAsync()
        {
            await _db.SaveChangesAsync();
        }

        public async Task AzurirajAsync(Klub klub)
        {
            _db.Klubovi.Update(klub);
        }

        public async Task ObrisiAsync(int id)
        {
            var k = await _db.Klubovi.FindAsync(id);
            if (k != null) _db.Klubovi.Remove(k);
        }
    }
}
