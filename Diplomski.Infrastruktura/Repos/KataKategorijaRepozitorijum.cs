using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Infrastruktura.Repos
{
    public class KataKategorijaRepozitorijum : IKataKategorijaRepozitorijum
    {
        private readonly ApplicationDbContext _baza;

        public KataKategorijaRepozitorijum(ApplicationDbContext baza)
        {
            _baza = baza;
        }

        public async Task<IEnumerable<KataKategorija>> DajPoSezoniAsync(int sezonaId)
        {
            return await _baza.KataKategorije
                .AsNoTracking()
                .Include(k => k.Klase)
                .Where(k => k.SezonaId == sezonaId)
                .OrderBy(k => k.Redosled)
                .ToListAsync();
        }

        public async Task<KataKategorija?> DajPoIdAsync(int id)
        {
            return await _baza.KataKategorije
                .Include(k => k.Klase)
                .FirstOrDefaultAsync(k => k.Id == id);
        }

        public async Task DodajAsync(KataKategorija kategorija)
        {
            await _baza.KataKategorije.AddAsync(kategorija);
        }

        public Task AzurirajAsync(KataKategorija kategorija)
        {
            _baza.KataKategorije.Update(kategorija);
            return Task.CompletedTask;
        }

        public async Task ObrisiKlaseAsync(int kataKategorijaId)
        {
            var stare = await _baza.KataKategorijaKlase
                .Where(x => x.KataKategorijaId == kataKategorijaId)
                .ToListAsync();
            _baza.KataKategorijaKlase.RemoveRange(stare);
        }

        public async Task ObrisiAsync(int id)
        {
            var kategorija = await _baza.KataKategorije.FindAsync(id);
            if (kategorija != null) _baza.KataKategorije.Remove(kategorija);
        }

        public async Task SnimiPromeneAsync()
        {
            await _baza.SaveChangesAsync();
        }
    }
}
