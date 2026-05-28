using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.Servisi
{
    public class TurnirServisZrebanja : ITurnirServisZrebanja
    {
        private readonly ITurnirTakmicarRepozitorijum _prijaveRepozitorijum;
        private readonly ITakmicarRepozitorijum _takmicarRepozitorijum;
        private readonly ITurnirRepozitorijum _turnirRepozitorijum;
        private readonly IZrebRepozitorijum _zrebRepozitorijum;
        private readonly ISezonaRepozitorijum _sezonaRepozitorijum;

        public TurnirServisZrebanja(
            ITurnirTakmicarRepozitorijum prijaveRepozitorijum,
            ITakmicarRepozitorijum takmicarRepozitorijum,
            ITurnirRepozitorijum turnirRepozitorijum,
            IZrebRepozitorijum zrebRepozitorijum,
            ISezonaRepozitorijum sezonaRepozitorijum)
        {
            _prijaveRepozitorijum = prijaveRepozitorijum;
            _takmicarRepozitorijum = takmicarRepozitorijum;
            _turnirRepozitorijum = turnirRepozitorijum;
            _zrebRepozitorijum = zrebRepozitorijum;
            _sezonaRepozitorijum = sezonaRepozitorijum;
        }

        public async Task<Diplomski.Aplikacija.DTOs.RezultatiZrebaDto> NapraviZrebAsync(int turnirId)
        {
            var turnir = await _turnirRepozitorijum.DajPoIdAsync(turnirId);
            if (turnir == null) return new Diplomski.Aplikacija.DTOs.RezultatiZrebaDto();

            if (await _zrebRepozitorijum.PostojiZaTurnirAsync(turnirId))
                throw new System.InvalidOperationException("Zrebovanje je vec odradjeno za ovaj turnir");

            // Koristi dodeljenu sezonu turnira; ako nije dodeljena, koristi aktivnu sezonu.
            Sezona? sezona;
            if (turnir.SezonaId != null)
                sezona = await _sezonaRepozitorijum.DajSaKonfiguracijomAsync(turnir.SezonaId.Value);
            else
            {
                var aktivna = await _sezonaRepozitorijum.DajAktivnuAsync();
                sezona = aktivna == null ? null : await _sezonaRepozitorijum.DajSaKonfiguracijomAsync(aktivna.Id);
            }
            if (sezona == null)
                throw new System.InvalidOperationException("Nije pronadjena sezona za turnir. Dodelite sezonu ili aktivirajte jednu sezonu.");

            var tip = turnir.TipTakmicenja;
            var uzrasne = sezona.UzrasneKategorije?.ToList() ?? new List<UzrasnaKategorija>();
            var tezinske = (sezona.TezinskeKategorije?.Where(t => t.TipTakmicenja == tip) ?? Enumerable.Empty<TezinskaKategorija>()).ToList();
            var kataKategorije = (sezona.KataKategorije?.Where(k => k.TipTakmicenja == tip) ?? Enumerable.Empty<KataKategorija>()).ToList();

            var prijave = await _prijaveRepozitorijum.DajSveAsync();
            var takmicari = await _takmicarRepozitorijum.DajSveAsync();

            var prijavljeni = prijave.Where(p => p.TurnirId == turnirId).ToList();
            var ucesnici = (from p in prijavljeni
                            join t in takmicari on p.TakmicarId equals t.Id
                            select new { Prijava = p, Takmicar = t }).ToList();

            // Naziv kategorije -> lista takmicara
            var rezultat = new Dictionary<string, List<Takmicar>>();
            void Dodaj(string naziv, Takmicar takmicar)
            {
                if (!rezultat.TryGetValue(naziv, out var lista))
                {
                    lista = new List<Takmicar>();
                    rezultat[naziv] = lista;
                }
                lista.Add(takmicar);
            }

            const string neraspodeljeni = "Neraspoređeni";

            foreach (var u in ucesnici)
            {
                var takmicar = u.Takmicar;
                var tipPrijave = u.Prijava.TipPrijave;
                var disciplina = (tipPrijave == TipPrijave.PojedinacneKate || tipPrijave == TipPrijave.EkipnoKate)
                    ? Disciplina.Kate : Disciplina.Borbe;

                var godiste = takmicar.DatumRodjenja.Year;
                var uzrast = NadjiUzrast(uzrasne, disciplina, godiste);
                if (uzrast == null)
                {
                    Dodaj(neraspodeljeni, takmicar);
                    continue;
                }

                string? naziv = tipPrijave switch
                {
                    TipPrijave.PojedinacneKate => NazivKataPojedinacno(kataKategorije, uzrast, takmicar),
                    TipPrijave.EkipnoKate => NazivKataEkipno(kataKategorije, uzrast),
                    TipPrijave.PojedinacneBorbe => NazivBorbePojedinacno(tezinske, uzrast, takmicar),
                    TipPrijave.EkipnoBorbe => NazivBorbeEkipno(uzrast, takmicar.Pol),
                    _ => null
                };

                Dodaj(naziv ?? neraspodeljeni, takmicar);
            }

            var slucajan = new Random();
            var zreb = new Zreb { TurnirId = turnirId, NapravljenoU = DateTime.UtcNow };
            var kategorije = new List<ZrebKategorija>();
            var dtoKategorije = new List<Diplomski.Aplikacija.DTOs.ZrebKategorijaDto>();

            foreach (var par in rezultat)
            {
                var izmesano = par.Value.OrderBy(_ => slucajan.Next()).ToList();
                var kategorija = new ZrebKategorija { Naziv = par.Key, Prijave = new List<PrijavaZrebanja>() };
                var dtoPrijave = new List<Diplomski.Aplikacija.DTOs.ZrebDto>();
                int pozicija = 1;
                foreach (var takmicar in izmesano)
                {
                    kategorija.Prijave.Add(new PrijavaZrebanja { TakmicarId = takmicar.Id, Pozicija = pozicija });
                    dtoPrijave.Add(new Diplomski.Aplikacija.DTOs.ZrebDto { Pozicija = pozicija, TakmicarId = takmicar.Id, Ime = takmicar.Ime, Prezime = takmicar.Prezime });
                    pozicija++;
                }
                kategorije.Add(kategorija);
                dtoKategorije.Add(new Diplomski.Aplikacija.DTOs.ZrebKategorijaDto { Naziv = par.Key, Prijave = dtoPrijave });
            }
            zreb.Kategorije = kategorije;

            await _zrebRepozitorijum.DodajAsync(zreb);
            await _zrebRepozitorijum.SnimiPromeneAsync();

            return new Diplomski.Aplikacija.DTOs.RezultatiZrebaDto
            {
                TurnirId = turnirId,
                Napravljeno = zreb.NapravljenoU,
                Kategorije = dtoKategorije
            };
        }

        // Bira uzrasnu kategoriju za dato godiste: medju kategorijama koje obuhvataju godiste
        // bira onu sa najvecim GodisteMin (najmladja/najspecificnija kohorta).
        private static UzrasnaKategorija? NadjiUzrast(IEnumerable<UzrasnaKategorija> uzrasne, Disciplina disciplina, int godiste)
        {
            return uzrasne
                .Where(u => u.Disciplina == disciplina
                    && (u.GodisteMin == null || godiste >= u.GodisteMin)
                    && (u.GodisteMax == null || godiste <= u.GodisteMax))
                .OrderByDescending(u => u.GodisteMin ?? int.MinValue)
                .FirstOrDefault();
        }

        private static string PolOznaka(Pol pol) => pol == Pol.muski ? "M" : "Ž";

        private static string? NazivKataPojedinacno(List<KataKategorija> kataKategorije, UzrasnaKategorija uzrast, Takmicar takmicar)
        {
            var klasa = KlasaPojasaHelper.KataKlasa(takmicar.Pojas);
            var kat = kataKategorije
                .Where(k => k.UzrasnaKategorijaId == uzrast.Id && !k.Ekipno && !k.Apsolutno
                    && k.Klase != null && k.Klase.Any(kl => kl.Klasa == klasa))
                .OrderBy(k => k.Redosled)
                .FirstOrDefault();
            return kat == null ? null : $"Kate • {uzrast.Naziv} • {kat.Oznaka}";
        }

        private static string? NazivKataEkipno(List<KataKategorija> kataKategorije, UzrasnaKategorija uzrast)
        {
            var kat = kataKategorije.FirstOrDefault(k => k.UzrasnaKategorijaId == uzrast.Id && k.Ekipno);
            return kat == null ? null : $"Ekipno kate • {uzrast.Naziv}";
        }

        private static string? NazivBorbePojedinacno(List<TezinskaKategorija> tezinske, UzrasnaKategorija uzrast, Takmicar takmicar)
        {
            var klasaPojasa = KlasaPojasaHelper.TezinskaKlasaPojasa(takmicar.Pojas);
            var kandidati = tezinske
                .Where(t => t.UzrasnaKategorijaId == uzrast.Id && t.Pol == takmicar.Pol
                    && (t.Klasa == null || t.Klasa == klasaPojasa))
                .OrderBy(t => t.Redosled)
                .ToList();
            if (kandidati.Count == 0) return null;

            var kat = kandidati.FirstOrDefault(t => t.GranicaDo != null && takmicar.Tezina <= t.GranicaDo)
                      ?? kandidati.FirstOrDefault(t => t.GranicaDo == null)
                      ?? kandidati[kandidati.Count - 1];

            var klasaDeo = kat.Klasa != null ? $"{kat.Klasa} klasa • " : string.Empty;
            return $"Borbe • {uzrast.Naziv} • {PolOznaka(takmicar.Pol)} • {klasaDeo}{kat.Oznaka}";
        }

        private static string NazivBorbeEkipno(UzrasnaKategorija uzrast, Pol pol)
        {
            return $"Ekipno borbe • {uzrast.Naziv} • {PolOznaka(pol)}";
        }
    }
}
