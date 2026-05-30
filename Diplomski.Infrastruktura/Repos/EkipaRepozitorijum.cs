using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Infrastruktura.Repos
{
    public class EkipaRepozitorijum : IEkipaRepozitorijum
    {
        private readonly ApplicationDbContext _db;
        public EkipaRepozitorijum(ApplicationDbContext db) { _db = db; }

        public async Task<IEnumerable<Ekipa>> DajZaTurnirAsync(int turnirId)
        {
            return await _db.Ekipe
                .AsNoTracking()
                .Where(e => e.TurnirId == turnirId)
                .Include(e => e.Klub)
                .Include(e => e.UzrasnaKategorija)
                .Include(e => e.Clanovi!).ThenInclude(c => c.Takmicar)
                .ToListAsync();
        }

        public async Task<Ekipa?> DajPoIdAsync(int ekipaId)
        {
            return await _db.Ekipe
                .Include(e => e.Klub)
                .Include(e => e.UzrasnaKategorija)
                .Include(e => e.Clanovi!).ThenInclude(c => c.Takmicar)
                .FirstOrDefaultAsync(e => e.Id == ekipaId);
        }

        public async Task DodajAsync(Ekipa ekipa)
        {
            await _db.Ekipe.AddAsync(ekipa);
        }

        public async Task ZameniClanoveAsync(int ekipaId, IEnumerable<int> takmicarIds)
        {
            var postojeci = await _db.EkipaTakmicari.Where(e => e.EkipaId == ekipaId).ToListAsync();
            _db.EkipaTakmicari.RemoveRange(postojeci);
            foreach (var tid in takmicarIds)
                await _db.EkipaTakmicari.AddAsync(new EkipaTakmicar { EkipaId = ekipaId, TakmicarId = tid });
        }

        public async Task ObrisiAsync(int ekipaId)
        {
            var e = await _db.Ekipe.FindAsync(ekipaId);
            if (e != null) _db.Ekipe.Remove(e);
        }

        public async Task<List<Takmicar>> DajTakmicarePoIdsAsync(IEnumerable<int> ids)
        {
            var lista = ids.ToList();
            return await _db.Takmicari.AsNoTracking().Where(t => lista.Contains(t.Id)).ToListAsync();
        }

        public async Task<bool> PostojiKonfliktAsync(int turnirId, TipPrijave tip, IEnumerable<int> takmicarIds, int? ignoriraniEkipaId)
        {
            var idsHash = takmicarIds.ToHashSet();
            return await _db.EkipaTakmicari
                .Where(et => et.Ekipa!.TurnirId == turnirId
                          && et.Ekipa.TipPrijave == tip
                          && (ignoriraniEkipaId == null || et.EkipaId != ignoriraniEkipaId)
                          && idsHash.Contains(et.TakmicarId))
                .AnyAsync();
        }

        public async Task SnimiPromeneAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}
