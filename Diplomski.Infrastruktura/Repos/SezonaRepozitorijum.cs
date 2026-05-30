using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Infrastruktura.Repos
{
    public class SezonaRepozitorijum : ISezonaRepozitorijum
    {
        private readonly ApplicationDbContext _baza;

        public SezonaRepozitorijum(ApplicationDbContext baza)
        {
            _baza = baza;
        }

        public async Task<IEnumerable<Sezona>> DajSveAsync()
        {
            return await _baza.Sezone.AsNoTracking().OrderByDescending(s => s.Id).ToListAsync();
        }

        public async Task<Sezona?> DajPoIdAsync(int id)
        {
            return await _baza.Sezone.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Sezona?> DajSaKonfiguracijomAsync(int id)
        {
            return await _baza.Sezone
                .AsNoTracking()
                .Include(s => s.UzrasneKategorije!).ThenInclude(u => u.Template)
                .Include(s => s.TezinskeKategorije)
                .Include(s => s.KataKategorije!).ThenInclude(k => k.Klase)
                .AsSplitQuery()
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Sezona?> DajAktivnuAsync()
        {
            return await _baza.Sezone.AsNoTracking().FirstOrDefaultAsync(s => s.Aktivna);
        }

        public async Task DodajAsync(Sezona sezona)
        {
            await _baza.Sezone.AddAsync(sezona);
        }

        public Task AzurirajAsync(Sezona sezona)
        {
            _baza.Sezone.Update(sezona);
            return Task.CompletedTask;
        }

        public async Task ObrisiAsync(int id)
        {
            var sezona = await _baza.Sezone.FindAsync(id);
            if (sezona != null) _baza.Sezone.Remove(sezona);
        }

        public async Task SnimiPromeneAsync()
        {
            await _baza.SaveChangesAsync();
        }
    }
}
