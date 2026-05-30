using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Infrastruktura.Repos
{
    public class MecZrebanjaRepozitorijum : IMecZrebanjaRepozitorijum
    {
        private readonly ApplicationDbContext _baza;

        public MecZrebanjaRepozitorijum(ApplicationDbContext baza)
        {
            _baza = baza;
        }

        public async Task DodajViseAsync(IEnumerable<MecZrebanja> mecevi)
        {
            await _baza.MeceviZrebanja.AddRangeAsync(mecevi);
        }

        public async Task<List<MecZrebanja>> DajZaKategorijuAsync(int zrebKategorijaId)
        {
            return await _baza.MeceviZrebanja
                .AsNoTracking()
                .Include(m => m.Takmicar1).ThenInclude(p => p!.Takmicar).ThenInclude(t => t!.Klub)
                .Include(m => m.Takmicar2).ThenInclude(p => p!.Takmicar).ThenInclude(t => t!.Klub)
                .Include(m => m.Pobednik).ThenInclude(p => p!.Takmicar)
                .Where(m => m.ZrebKategorijaId == zrebKategorijaId)
                .OrderBy(m => m.Noga).ThenBy(m => m.Runda).ThenBy(m => m.BrojMecaURundi)
                .ToListAsync();
        }

        public async Task<MecZrebanja?> DajPoIdAsync(int mecId)
        {
            return await _baza.MeceviZrebanja
                .Include(m => m.Takmicar1).ThenInclude(p => p!.Takmicar)
                .Include(m => m.Takmicar2).ThenInclude(p => p!.Takmicar)
                .Include(m => m.Pobednik).ThenInclude(p => p!.Takmicar)
                .FirstOrDefaultAsync(m => m.Id == mecId);
        }

        public async Task ObrisiZaKategorijuAsync(int zrebKategorijaId)
        {
            var mecevi = await _baza.MeceviZrebanja
                .Where(m => m.ZrebKategorijaId == zrebKategorijaId)
                .ToListAsync();
            _baza.MeceviZrebanja.RemoveRange(mecevi);
        }

        public async Task SnimiPromeneAsync()
        {
            await _baza.SaveChangesAsync();
        }
    }
}
