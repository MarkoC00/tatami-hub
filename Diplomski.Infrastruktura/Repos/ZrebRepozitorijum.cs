using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Infrastruktura.Repos
{
    public class ZrebRepozitorijum : IZrebRepozitorijum
    {
        private readonly ApplicationDbContext _db;

        public ZrebRepozitorijum(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task DodajAsync(Zreb draw)
        {
            await _db.Zreb.AddAsync(draw);
        }

        public async Task<Diplomski.Domen.Entiteti.Zreb?> DajPoTurniruAsync(int turnirId)
        {
            return await _db.Zreb.Include(d => d.Kategorije!).ThenInclude(c => c.Prijave!).FirstOrDefaultAsync(d => d.TurnirId == turnirId);
        }

        public async Task ObrisiAsync(int drawId)
        {
            var d = await _db.Zreb.FindAsync(drawId);
            if (d != null) _db.Zreb.Remove(d);
        }

        public async Task<bool> PostojiZaTurnirAsync(int turnirId)
        {
            return await _db.Zreb.AnyAsync(d => d.TurnirId == turnirId);
        }

        public async Task SnimiPromeneAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}
