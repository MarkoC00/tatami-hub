using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Infrastruktura.Repos
{
    public class TezinskaKategorijaRepozitorijum : ITezinskaKategorijaRepozitorijum
    {
        private readonly ApplicationDbContext _baza;

        public TezinskaKategorijaRepozitorijum(ApplicationDbContext baza)
        {
            _baza = baza;
        }

        public async Task<IEnumerable<TezinskaKategorija>> DajPoSezoniAsync(int sezonaId)
        {
            return await _baza.TezinskeKategorije
                .AsNoTracking()
                .Where(t => t.SezonaId == sezonaId)
                .OrderBy(t => t.Redosled)
                .ToListAsync();
        }

        public async Task<TezinskaKategorija?> DajPoIdAsync(int id)
        {
            return await _baza.TezinskeKategorije.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task DodajAsync(TezinskaKategorija kategorija)
        {
            await _baza.TezinskeKategorije.AddAsync(kategorija);
        }

        public Task AzurirajAsync(TezinskaKategorija kategorija)
        {
            _baza.TezinskeKategorije.Update(kategorija);
            return Task.CompletedTask;
        }

        public async Task ObrisiAsync(int id)
        {
            var kategorija = await _baza.TezinskeKategorije.FindAsync(id);
            if (kategorija != null) _baza.TezinskeKategorije.Remove(kategorija);
        }

        public async Task SnimiPromeneAsync()
        {
            await _baza.SaveChangesAsync();
        }
    }
}
