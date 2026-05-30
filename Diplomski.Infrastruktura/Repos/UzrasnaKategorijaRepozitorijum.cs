using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Infrastruktura.Repos
{
    public class UzrasnaKategorijaRepozitorijum : IUzrasnaKategorijaRepozitorijum
    {
        private readonly ApplicationDbContext _baza;

        public UzrasnaKategorijaRepozitorijum(ApplicationDbContext baza)
        {
            _baza = baza;
        }

        public async Task<IEnumerable<UzrasnaKategorija>> DajPoSezoniAsync(int sezonaId)
        {
            return await _baza.UzrasneKategorije
                .AsNoTracking()
                .Where(u => u.SezonaId == sezonaId)
                .OrderBy(u => u.Disciplina).ThenBy(u => u.Redosled)
                .ToListAsync();
        }

        public async Task<UzrasnaKategorija?> DajPoIdAsync(int id)
        {
            return await _baza.UzrasneKategorije.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task DodajAsync(UzrasnaKategorija kategorija)
        {
            await _baza.UzrasneKategorije.AddAsync(kategorija);
        }

        public Task AzurirajAsync(UzrasnaKategorija kategorija)
        {
            _baza.UzrasneKategorije.Update(kategorija);
            return Task.CompletedTask;
        }

        public async Task ObrisiAsync(int id)
        {
            var kategorija = await _baza.UzrasneKategorije.FindAsync(id);
            if (kategorija != null) _baza.UzrasneKategorije.Remove(kategorija);
        }

        public async Task SnimiPromeneAsync()
        {
            await _baza.SaveChangesAsync();
        }
    }
}
