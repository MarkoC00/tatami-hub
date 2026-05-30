using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Infrastruktura.Repos
{
    public class ZrebRepozitorijum : IZrebRepozitorijum
    {
        private readonly ApplicationDbContext _baza;

        public ZrebRepozitorijum(ApplicationDbContext baza)
        {
            _baza = baza;
        }

        public async Task DodajAsync(Zreb zreb)
        {
            await _baza.Zreb.AddAsync(zreb);
        }

        public async Task<Diplomski.Domen.Entiteti.Zreb?> DajPoTurniruAsync(int turnirId)
        {
            return await _baza.Zreb
                .AsNoTracking()
                .Include(z => z.Kategorije!)
                    .ThenInclude(k => k.Prijave!)
                        .ThenInclude(p => p.Takmicar!)
                            .ThenInclude(t => t.Klub)
                .FirstOrDefaultAsync(z => z.TurnirId == turnirId);
        }

        public async Task ObrisiAsync(int zrebId)
        {
            var zreb = await _baza.Zreb.FindAsync(zrebId);
            if (zreb != null) _baza.Zreb.Remove(zreb);
        }

        public async Task<bool> PostojiZaTurnirAsync(int turnirId)
        {
            return await _baza.Zreb.AnyAsync(z => z.TurnirId == turnirId);
        }

        public async Task SnimiPromeneAsync()
        {
            await _baza.SaveChangesAsync();
        }
    }
}
