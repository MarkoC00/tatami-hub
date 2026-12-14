using Diplomski.Aplikacija.DTOs;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Microsoft.Extensions.Logging;

namespace Diplomski.Aplikacija.Servisi
{
    public class TurnirServisZrebanja : ITurnirServisZrebanja
    {
        private readonly ITurnirTakmicarRepozitorijum _prijaveRepozitorijum;
        private readonly ITakmicarRepozitorijum _takmicarRepozitorijum;
        private readonly ITurnirRepozitorijum _turnirRepozitorijum;
        private readonly IZrebRepozitorijum _zrebRepozitorijum;
        private readonly ISezonaRepozitorijum _sezonaRepozitorijum;
        private readonly IMecZrebanjaRepozitorijum _mecRepozitorijum;
        private readonly IEkipaRepozitorijum _ekipaRepozitorijum;
        private readonly IUniteDeRada _uniteDeRada;
        private readonly ILogger<TurnirServisZrebanja> _log;

        public TurnirServisZrebanja(
            ITurnirTakmicarRepozitorijum prijaveRepozitorijum,
            ITakmicarRepozitorijum takmicarRepozitorijum,
            ITurnirRepozitorijum turnirRepozitorijum,
            IZrebRepozitorijum zrebRepozitorijum,
            ISezonaRepozitorijum sezonaRepozitorijum,
            IMecZrebanjaRepozitorijum mecRepozitorijum,
            IEkipaRepozitorijum ekipaRepozitorijum,
            IUniteDeRada uniteDeRada,
            ILogger<TurnirServisZrebanja> log)
        {
            _prijaveRepozitorijum = prijaveRepozitorijum;
            _takmicarRepozitorijum = takmicarRepozitorijum;
            _turnirRepozitorijum = turnirRepozitorijum;
            _zrebRepozitorijum = zrebRepozitorijum;
            _sezonaRepozitorijum = sezonaRepozitorijum;
            _mecRepozitorijum = mecRepozitorijum;
            _ekipaRepozitorijum = ekipaRepozitorijum;
            _uniteDeRada = uniteDeRada;
            _log = log;
        }

        public async Task<RezultatiZrebaDto> NapraviZrebAsync(int turnirId)
        {
            _log.LogInformation("Kreiranje žreba za turnir {TurnirId}", turnirId);

            var turnir = await _turnirRepozitorijum.DajPoIdAsync(turnirId);
            if (turnir == null) return new RezultatiZrebaDto();

            if (await _zrebRepozitorijum.PostojiZaTurnirAsync(turnirId))
            {
                _log.LogWarning("Žreb za turnir {TurnirId} već postoji", turnirId);
                throw new InvalidOperationException("Zrebovanje je vec odradjeno za ovaj turnir");
            }

            Sezona? sezona;
            if (turnir.SezonaId != null)
                sezona = await _sezonaRepozitorijum.DajSaKonfiguracijomAsync(turnir.SezonaId.Value);
            else
            {
                var aktivna = await _sezonaRepozitorijum.DajAktivnuAsync();
                sezona = aktivna == null ? null : await _sezonaRepozitorijum.DajSaKonfiguracijomAsync(aktivna.Id);
            }
            if (sezona == null)
            {
                _log.LogWarning("Nije pronađena sezona za turnir {TurnirId}", turnirId);
                throw new InvalidOperationException("Nije pronadjena sezona za turnir. Dodelite sezonu ili aktivirajte jednu sezonu.");
            }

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

            // Pravila grupisanja kategorija (SKS):
            //   Kata  → uzrasna kategorija + klasa pojasa (preko KataKategorija.Klase, APS spaja klase)
            //   Borbe → uzrasna kategorija + tezinska kategorija (po polu, cadeti dodatno po klasi A/B)
            // Klubska separacija: nakon grupisanja, raspored unutar kategorije se vrsi round-robin
            // po klubu (RasporediSaSeparacijomKlubova) tako da takmicari istog kluba budu maksimalno
            // razmaknuti — sprecava susrete iz istog kluba u prvom kolu dok god ima drugih protivnika.
            foreach (var u in ucesnici)
            {
                var takmicar = u.Takmicar;
                var tipPrijave = u.Prijava.TipPrijave;

                // Kategorija koju je klub izabrao pri prijavi ima prednost (kata: C klasa / APS …,
                // borbe: izabrana tezinska). Ako je obrisana iz konfiguracije sezone — automatski izbor.
                var izabrani = NazivIzabraneKategorije(u.Prijava, takmicar, uzrasne, kataKategorije, tezinske);
                if (izabrani != null) { Dodaj(izabrani, takmicar); continue; }
                var disciplina = (tipPrijave == TipPrijave.PojedinacneKate || tipPrijave == TipPrijave.EkipnoKate)
                    ? Disciplina.Kate : Disciplina.Borbe;

                var godiste = takmicar.DatumRodjenja.Year;
                var uzrast = NadjiUzrast(uzrasne, disciplina, godiste);
                if (uzrast == null) { Dodaj(neraspodeljeni, takmicar); continue; }

                string? naziv = tipPrijave switch
                {
                    TipPrijave.PojedinacneKate => NazivKataPojedinacno(kataKategorije, uzrast, takmicar),
                    TipPrijave.EkipnoKate      => NazivKataEkipno(kataKategorije, uzrast),
                    TipPrijave.PojedinacneBorbe => NazivBorbePojedinacno(tezinske, uzrast, takmicar),
                    TipPrijave.EkipnoBorbe     => NazivBorbeEkipno(uzrast, takmicar.Pol),
                    _ => null
                };

                Dodaj(naziv ?? neraspodeljeni, takmicar);
            }

            var rng = new Random();
            var zreb = new Zreb { TurnirId = turnirId, NapravljenoU = DateTime.UtcNow };
            var kategorije = new List<ZrebKategorija>();
            var dtoKategorije = new List<ZrebKategorijaDto>();

            foreach (var par in rezultat)
            {
                var izmesano = RasporediSaSeparacijomKlubova(par.Value, rng);
                var kategorija = new ZrebKategorija { Naziv = par.Key, Prijave = new List<PrijavaZrebanja>() };
                var dtoPrijave = new List<ZrebDto>();
                int pozicija = 1;
                foreach (var takmicar in izmesano)
                {
                    kategorija.Prijave.Add(new PrijavaZrebanja { TakmicarId = takmicar.Id, Pozicija = pozicija });
                    dtoPrijave.Add(new ZrebDto { Pozicija = pozicija, TakmicarId = takmicar.Id, Ime = takmicar.Ime, Prezime = takmicar.Prezime, Klub = takmicar.Klub?.Naziv, Grad = takmicar.Klub?.Grad });
                    pozicija++;
                }
                kategorije.Add(kategorija);
                dtoKategorije.Add(new ZrebKategorijaDto { Naziv = par.Key, Prijave = dtoPrijave });
            }
            zreb.Kategorije = kategorije;

            await _uniteDeRada.IzvrsiUTransakcijiAsync(async () =>
            {
                await _zrebRepozitorijum.DodajAsync(zreb);
                await _zrebRepozitorijum.SnimiPromeneAsync();

                foreach (var kategorija in zreb.Kategorije!)
                {
                    var prijaveKat = kategorija.Prijave!.OrderBy(p => p.Pozicija).ToList();
                    var mecevi = GenerisiBracketZaKategoriju(kategorija.Id, prijaveKat, rng);
                    if (mecevi.Count > 0)
                        await _mecRepozitorijum.DodajViseAsync(mecevi);
                }
                await _mecRepozitorijum.SnimiPromeneAsync();
            });

            // Populate mecevi into DTO
            foreach (var dtoKat in dtoKategorije)
            {
                var katEntitet = zreb.Kategorije.FirstOrDefault(k => k.Naziv == dtoKat.Naziv);
                if (katEntitet == null) continue;
                var mecevi = await _mecRepozitorijum.DajZaKategorijuAsync(katEntitet.Id);
                dtoKat.Id = katEntitet.Id;
                dtoKat.Mecevi = mecevi.Select(UMecDto).ToList();
            }
            foreach (var dtoKat in dtoKategorije)
            {
                if (dtoKat.Id == 0)
                {
                    var katEntitet = zreb.Kategorije.FirstOrDefault(k => k.Naziv == dtoKat.Naziv);
                    if (katEntitet != null) dtoKat.Id = katEntitet.Id;
                }
            }

            _log.LogInformation("Žreb za turnir {TurnirId} uspešno kreiran ({BrojKategorija} kategorija)", turnirId, dtoKategorije.Count);

            return new RezultatiZrebaDto
            {
                TurnirId = turnirId,
                Napravljeno = zreb.NapravljenoU,
                Kategorije = dtoKategorije
            };
        }

        public async Task<RezultatiZrebaDto?> DajZrebAsync(int turnirId)
        {
            var zreb = await _zrebRepozitorijum.DajPoTurniruAsync(turnirId);
            if (zreb == null) return null;

            var dtoKategorije = new List<ZrebKategorijaDto>();
            foreach (var k in zreb.Kategorije ?? Enumerable.Empty<ZrebKategorija>())
            {
                var dto = new ZrebKategorijaDto
                {
                    Id = k.Id,
                    Naziv = k.Naziv,
                    Prijave = k.Prijave?.OrderBy(p => p.Pozicija).Select(p => new ZrebDto
                    {
                        Pozicija = p.Pozicija,
                        TakmicarId = p.TakmicarId,
                        Ime = p.Takmicar?.Ime,
                        Prezime = p.Takmicar?.Prezime,
                        Klub = p.Takmicar?.Klub?.Naziv,
                        Grad = p.Takmicar?.Klub?.Grad
                    }).ToList() ?? new List<ZrebDto>()
                };

                var mecevi = await _mecRepozitorijum.DajZaKategorijuAsync(k.Id);
                dto.Mecevi = mecevi.Select(UMecDto).ToList();

                dtoKategorije.Add(dto);
            }

            return new RezultatiZrebaDto
            {
                TurnirId = zreb.TurnirId,
                Napravljeno = zreb.NapravljenoU,
                Kategorije = dtoKategorije
            };
        }

        public async Task<List<MecZrebanjaDto>> PostaviPobednikaAsync(int mecId, int pobednikId)
        {
            var mec = await _mecRepozitorijum.DajPoIdAsync(mecId);
            if (mec == null)
            {
                _log.LogWarning("Postavljanje pobednika: meč {MecId} nije pronađen", mecId);
                throw new InvalidOperationException("Meč nije pronađen.");
            }

            if (mec.Takmicar1Id != pobednikId && mec.Takmicar2Id != pobednikId)
            {
                _log.LogWarning("Postavljanje pobednika: nevažeći pobednik {PobednikId} za meč {MecId}", pobednikId, mecId);
                throw new InvalidOperationException("Pobednik mora biti jedan od učesnika meča.");
            }

            _log.LogInformation("Pobednik meča {MecId} postavljen: takmicar {PobednikId}", mecId, pobednikId);

            mec.PobednikId = pobednikId;
            int? loserId = mec.Takmicar1Id == pobednikId ? mec.Takmicar2Id : mec.Takmicar1Id;

            var sviMecevi = await _mecRepozitorijum.DajZaKategorijuAsync(mec.ZrebKategorijaId);

            bool dveNoge = sviMecevi.Any(m => m.Noga == 2);
            int maxRundaUNogi = sviMecevi
                .Where(m => m.Noga == mec.Noga && !m.JeFinale && !m.JeTreceMesto)
                .Select(m => m.Runda)
                .DefaultIfEmpty(0)
                .Max();

            bool jeFinaleNoge = mec.Noga != null && mec.Runda == maxRundaUNogi && !mec.JeFinale && !mec.JeTreceMesto;

            if (mec.JeFinale || mec.JeTreceMesto)
            {
                // Grand final or 3rd place: no further advancement
            }
            else if (dveNoge && jeFinaleNoge)
            {
                // Leg final: winner → grand final, loser → grand 3rd place
                var grandFinale = sviMecevi.FirstOrDefault(m => m.JeFinale);
                var grandTrece = sviMecevi.FirstOrDefault(m => m.JeTreceMesto);

                if (grandFinale != null)
                {
                    if (mec.Noga == 1) grandFinale.Takmicar1Id = pobednikId;
                    else grandFinale.Takmicar2Id = pobednikId;
                }
                if (grandTrece != null && loserId != null)
                {
                    if (mec.Noga == 1) grandTrece.Takmicar1Id = loserId;
                    else grandTrece.Takmicar2Id = loserId;
                }
            }
            else
            {
                // Regular match: winner advances to next round
                int sledecaRunda = mec.Runda + 1;
                int sledeciBrojMeca = (mec.BrojMecaURundi + 1) / 2;
                var sledeci = sviMecevi.FirstOrDefault(m =>
                    m.Noga == mec.Noga &&
                    m.Runda == sledecaRunda &&
                    m.BrojMecaURundi == sledeciBrojMeca &&
                    !m.JeFinale && !m.JeTreceMesto);

                if (sledeci != null)
                {
                    if (mec.BrojMecaURundi % 2 == 1) sledeci.Takmicar1Id = pobednikId;
                    else sledeci.Takmicar2Id = pobednikId;
                }

                // If this is the semifinal round (round before the leg final), loser → 3rd place
                bool jePolufinale = !dveNoge && mec.Runda == maxRundaUNogi - 1;
                if (jePolufinale && loserId != null)
                {
                    var treceMesto = sviMecevi.FirstOrDefault(m => m.JeTreceMesto && m.Noga == mec.Noga);
                    if (treceMesto != null)
                    {
                        if (mec.BrojMecaURundi % 2 == 1) treceMesto.Takmicar1Id = loserId;
                        else treceMesto.Takmicar2Id = loserId;
                    }
                }
            }

            await _mecRepozitorijum.SnimiPromeneAsync();

            // Reload to get fresh navigation properties after save
            var azurirani = await _mecRepozitorijum.DajZaKategorijuAsync(mec.ZrebKategorijaId);
            return azurirani.Select(UMecDto).ToList();
        }

        // ── Bracket generation ───────────────────────────────────────────────────

        private static List<MecZrebanja> GenerisiBracketZaKategoriju(
            int kategorijaId, List<PrijavaZrebanja> prijave, Random rng)
        {
            int n = prijave.Count;
            if (n <= 1) return new List<MecZrebanja>();

            int bracketVelicina = SljedecaStepenaDvojke(n);
            bool dveNoge = bracketVelicina > 16;
            var sviMecevi = new List<MecZrebanja>();

            if (dveNoge)
            {
                int legSize = bracketVelicina / 2;
                var noga1 = prijave.Take(legSize).ToList();
                var noga2 = prijave.Skip(legSize).ToList();

                sviMecevi.AddRange(GenerisiBracketNoge(kategorijaId, 1, noga1, legSize, rng));
                sviMecevi.AddRange(GenerisiBracketNoge(kategorijaId, 2, noga2, legSize, rng));

                sviMecevi.Add(new MecZrebanja
                {
                    ZrebKategorijaId = kategorijaId,
                    Noga = null, Runda = 1, BrojMecaURundi = 1,
                    JeFinale = true
                });
                sviMecevi.Add(new MecZrebanja
                {
                    ZrebKategorijaId = kategorijaId,
                    Noga = null, Runda = 1, BrojMecaURundi = 2,
                    JeTreceMesto = true
                });
            }
            else
            {
                sviMecevi.AddRange(GenerisiBracketNoge(kategorijaId, 1, prijave, bracketVelicina, rng));

                if (n >= 4)
                {
                    int totalRundi = (int)Math.Log2(bracketVelicina);
                    sviMecevi.Add(new MecZrebanja
                    {
                        ZrebKategorijaId = kategorijaId,
                        Noga = 1, Runda = totalRundi, BrojMecaURundi = 2,
                        JeTreceMesto = true
                    });
                }
            }

            return sviMecevi;
        }

        private static List<MecZrebanja> GenerisiBracketNoge(
            int kategorijaId, int noga,
            List<PrijavaZrebanja> takmicari, int velicina, Random rng)
        {
            // Build slot array: contestants first, then BYEs; then shuffle
            var slotovi = new (PrijavaZrebanja? prijava, bool jeBye)[velicina];
            for (int i = 0; i < takmicari.Count; i++) slotovi[i] = (takmicari[i], false);
            for (int i = takmicari.Count; i < velicina; i++) slotovi[i] = (null, true);

            for (int i = velicina - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (slotovi[i], slotovi[j]) = (slotovi[j], slotovi[i]);
            }

            int totalRundi = (int)Math.Log2(velicina);
            var mecevi = new List<MecZrebanja>();

            // Round 1
            for (int i = 0; i < velicina / 2; i++)
            {
                var (p1, bye1) = slotovi[i * 2];
                var (p2, bye2) = slotovi[i * 2 + 1];

                var mec = new MecZrebanja
                {
                    ZrebKategorijaId = kategorijaId,
                    Noga = noga, Runda = 1, BrojMecaURundi = i + 1,
                    Takmicar1Id = p1?.Id, Takmicar1JeBye = bye1,
                    Takmicar2Id = p2?.Id, Takmicar2JeBye = bye2
                };

                if (bye1 && p2 != null) mec.PobednikId = p2.Id;
                else if (bye2 && p1 != null) mec.PobednikId = p1.Id;

                mecevi.Add(mec);
            }

            // Rounds 2..totalRundi (placeholders)
            for (int runda = 2; runda <= totalRundi; runda++)
            {
                int matchCount = velicina / (int)Math.Pow(2, runda);
                for (int j = 1; j <= matchCount; j++)
                    mecevi.Add(new MecZrebanja
                    {
                        ZrebKategorijaId = kategorijaId,
                        Noga = noga, Runda = runda, BrojMecaURundi = j
                    });
            }

            PropagujByePobedeUBracketu(mecevi);
            return mecevi;
        }

        private static void PropagujByePobedeUBracketu(List<MecZrebanja> mecevi)
        {
            var redni = mecevi
                .Where(m => !m.JeFinale && !m.JeTreceMesto)
                .OrderBy(m => m.Runda).ThenBy(m => m.BrojMecaURundi)
                .ToList();

            int maxRunda = redni.Max(m => m.Runda);

            for (int runda = 1; runda < maxRunda; runda++)
            {
                foreach (var mec in redni.Where(m => m.Runda == runda && m.PobednikId != null))
                {
                    int sledecaRunda = runda + 1;
                    int sledeciBrojMeca = (mec.BrojMecaURundi + 1) / 2;
                    var sledeci = redni.FirstOrDefault(m =>
                        m.Runda == sledecaRunda && m.BrojMecaURundi == sledeciBrojMeca);

                    if (sledeci == null) continue;

                    if (mec.BrojMecaURundi % 2 == 1) sledeci.Takmicar1Id = mec.PobednikId;
                    else sledeci.Takmicar2Id = mec.PobednikId;

                    // Propagate if next match also became a BYE
                    if (sledeci.Takmicar1JeBye && sledeci.Takmicar2Id != null)
                        sledeci.PobednikId = sledeci.Takmicar2Id;
                    else if (sledeci.Takmicar2JeBye && sledeci.Takmicar1Id != null)
                        sledeci.PobednikId = sledeci.Takmicar1Id;
                }
            }
        }

        private static int SljedecaStepenaDvojke(int n)
        {
            int v = 1;
            while (v < n) v <<= 1;
            return v;
        }

        // ── DTO mapping ──────────────────────────────────────────────────────────

        private static MecZrebanjaDto UMecDto(MecZrebanja m) => new()
        {
            Id = m.Id,
            Noga = m.Noga,
            Runda = m.Runda,
            BrojMecaURundi = m.BrojMecaURundi,
            Takmicar1 = UMecTakmicarDto(m.Takmicar1),
            Takmicar1JeBye = m.Takmicar1JeBye,
            Takmicar2 = UMecTakmicarDto(m.Takmicar2),
            Takmicar2JeBye = m.Takmicar2JeBye,
            Pobednik = UMecTakmicarDto(m.Pobednik),
            JeTreceMesto = m.JeTreceMesto,
            JeFinale = m.JeFinale
        };

        private static MecTakmicarDto? UMecTakmicarDto(PrijavaZrebanja? p)
        {
            if (p?.Takmicar == null) return null;
            return new MecTakmicarDto
            {
                PrijavaId = p.Id,
                TakmicarId = p.TakmicarId,
                Ime = p.Takmicar.Ime,
                Prezime = p.Takmicar.Prezime,
                Klub = p.Takmicar.Klub?.Naziv,
                Grad = p.Takmicar.Klub?.Grad,
                Pozicija = p.Pozicija
            };
        }

        // Vraca listu TipPrijave za koje takmicar zadovoljava SKS uslove (uzrast, APS pojas, pol, tezinska).
        // Koristi se iz UI da admin/klub vidi za koje kategorije moze cekirati prijavu.
        public async Task<List<TipPrijave>> EligibilneKategorijeAsync(int turnirId, int takmicarId)
        {
            var (turnir, sezona, takmicar) = await UcitajZaProveruAsync(turnirId, takmicarId);
            if (turnir == null || sezona == null || takmicar == null) return new List<TipPrijave>();

            var tip = turnir.TipTakmicenja;
            var dostupne = IzracunajDostupne(tip, sezona, takmicar);
            var uzrasne = sezona.UzrasneKategorije?.ToList() ?? new List<UzrasnaKategorija>();
            var kataKategorije = (sezona.KataKategorije?.Where(k => k.TipTakmicenja == tip) ?? Enumerable.Empty<KataKategorija>()).ToList();
            var godiste = takmicar.DatumRodjenja.Year;
            var uzrastBorbe = NadjiUzrast(uzrasne, Disciplina.Borbe, godiste);
            var uzrastKate = NadjiUzrast(uzrasne, Disciplina.Kate, godiste);

            var rezultat = new List<TipPrijave>();
            if (dostupne.Kate.Count > 0)
                rezultat.Add(TipPrijave.PojedinacneKate);
            if (dostupne.Borbe.Count > 0)
                rezultat.Add(TipPrijave.PojedinacneBorbe);
            if (uzrastKate != null && NazivKataEkipno(kataKategorije, uzrastKate) != null)
                rezultat.Add(TipPrijave.EkipnoKate);
            if (uzrastBorbe != null)
                rezultat.Add(TipPrijave.EkipnoBorbe);

            return rezultat;
        }

        // Konkretne kategorije za pojedinacne kate i borbe u koje takmicar sme na ovom turniru.
        public async Task<DostupneKategorijeDto> DostupneKategorijeAsync(int turnirId, int takmicarId)
        {
            var (turnir, sezona, takmicar) = await UcitajZaProveruAsync(turnirId, takmicarId);
            if (turnir == null || sezona == null || takmicar == null) return new DostupneKategorijeDto();
            return IzracunajDostupne(turnir.TipTakmicenja, sezona, takmicar);
        }

        private async Task<(Turnir? turnir, Sezona? sezona, Takmicar? takmicar)> UcitajZaProveruAsync(int turnirId, int takmicarId)
        {
            var turnir = await _turnirRepozitorijum.DajPoIdAsync(turnirId);
            if (turnir == null) return (null, null, null);

            Sezona? sezona;
            if (turnir.SezonaId != null)
                sezona = await _sezonaRepozitorijum.DajSaKonfiguracijomAsync(turnir.SezonaId.Value);
            else
            {
                var aktivna = await _sezonaRepozitorijum.DajAktivnuAsync();
                sezona = aktivna == null ? null : await _sezonaRepozitorijum.DajSaKonfiguracijomAsync(aktivna.Id);
            }
            if (sezona == null) return (turnir, null, null);

            var takmicar = await _takmicarRepozitorijum.DajPoIdAsync(takmicarId);
            return (turnir, sezona, takmicar);
        }

        // Pravila:
        //   Kate  — uzrast po godistu (disciplina Kate), APS pravilo pojasa za uzrast, sve pojedinacne
        //           kata kategorije (ne ekipne) cije klase obuhvataju klasu pojasa takmicara — i APS.
        //   Borbe — uzrast po godistu (disciplina Borbe), APS pravilo, isti pol i klasa (ili bez klase);
        //           "-" kategorije cija je granica >= tezine; "+" samo ako nijedna "-" ne odgovara.
        //           Bez unete tezine — sve kategorije (ne moze se proveriti).
        internal static DostupneKategorijeDto IzracunajDostupne(TipTakmicenja tip, Sezona sezona, Takmicar takmicar)
        {
            var uzrasne = sezona.UzrasneKategorije?.ToList() ?? new List<UzrasnaKategorija>();
            var tezinske = (sezona.TezinskeKategorije?.Where(t => t.TipTakmicenja == tip) ?? Enumerable.Empty<TezinskaKategorija>()).ToList();
            var kataKategorije = (sezona.KataKategorije?.Where(k => k.TipTakmicenja == tip) ?? Enumerable.Empty<KataKategorija>()).ToList();
            var godiste = takmicar.DatumRodjenja.Year;
            var rezultat = new DostupneKategorijeDto();

            var uzrastKate = NadjiUzrast(uzrasne, Disciplina.Kate, godiste);
            if (uzrastKate != null && PojasDozvoljen(uzrastKate, takmicar))
            {
                var klasa = KlasaPojasaHelper.KataKlasa(takmicar.Pojas);
                rezultat.Kate = kataKategorije
                    .Where(k => k.UzrasnaKategorijaId == uzrastKate.Id && !k.Ekipno
                        && k.Klase != null && k.Klase.Any(kl => kl.Klasa == klasa))
                    .OrderBy(k => k.Redosled)
                    .Select(k => new KataOpcijaDto
                    {
                        Id = k.Id,
                        Oznaka = k.Oznaka,
                        Naziv = NazivKate(uzrastKate, k),
                        Apsolutno = k.Apsolutno
                    })
                    .ToList();
            }

            // Ekipne kate: isto kao do sada u EligibilneKategorijeAsync — bez provere pojasa.
            if (uzrastKate != null)
            {
                rezultat.EkipnoKate = kataKategorije
                    .Where(k => k.UzrasnaKategorijaId == uzrastKate.Id && k.Ekipno)
                    .OrderBy(k => k.Redosled)
                    .Select(k => new KataOpcijaDto
                    {
                        Id = k.Id,
                        Oznaka = k.Oznaka,
                        Naziv = NazivEkipneKate(kataKategorije, uzrastKate, k),
                        Apsolutno = k.Apsolutno
                    })
                    .ToList();
            }

            var uzrastBorbe = NadjiUzrast(uzrasne, Disciplina.Borbe, godiste);
            if (uzrastBorbe != null && PojasDozvoljen(uzrastBorbe, takmicar))
            {
                var kandidati = KandidatiBorbe(tezinske, uzrastBorbe, takmicar);
                List<TezinskaKategorija> dozvoljene;
                if (takmicar.Tezina == null)
                    dozvoljene = kandidati;
                else
                {
                    dozvoljene = kandidati.Where(t => t.GranicaDo != null && t.GranicaDo >= takmicar.Tezina).ToList();
                    if (dozvoljene.Count == 0)
                        dozvoljene = kandidati.Where(t => t.GranicaDo == null).ToList();
                }
                var podrazumevana = IzaberiBorbeKategoriju(kandidati, takmicar);
                rezultat.EkipnoBorbe.Add(new EkipneBorbeOpcijaDto
                {
                    Oznaka = $"{uzrastBorbe.Naziv} • {PolOznaka(takmicar.Pol)}",
                    Naziv = NazivBorbeEkipno(uzrastBorbe, takmicar.Pol)
                });
                rezultat.Borbe = dozvoljene
                    .Select(t => new BorbeOpcijaDto
                    {
                        Id = t.Id,
                        Oznaka = t.Oznaka,
                        Naziv = NazivBorbe(uzrastBorbe, takmicar.Pol, t),
                        Podrazumevana = podrazumevana != null && t.Id == podrazumevana.Id
                    })
                    .ToList();
            }

            return rezultat;
        }

        // Naziv kategorije za zreb iz izbora pri prijavi; null ako izbora nema ili kategorija
        // vise ne postoji u konfiguraciji sezone (tada se koristi automatski izbor).
        private static string? NazivIzabraneKategorije(TurnirTakmicar prijava, Takmicar takmicar,
            List<UzrasnaKategorija> uzrasne, List<KataKategorija> kataKategorije, List<TezinskaKategorija> tezinske)
        {
            if (prijava.TipPrijave == TipPrijave.PojedinacneKate && prijava.KataKategorijaId != null)
            {
                var kat = kataKategorije.FirstOrDefault(k => k.Id == prijava.KataKategorijaId);
                var uzrast = kat == null ? null : uzrasne.FirstOrDefault(u => u.Id == kat.UzrasnaKategorijaId);
                return kat == null || uzrast == null ? null : NazivKate(uzrast, kat);
            }
            if (prijava.TipPrijave == TipPrijave.EkipnoKate && prijava.KataKategorijaId != null)
            {
                var kat = kataKategorije.FirstOrDefault(k => k.Id == prijava.KataKategorijaId && k.Ekipno);
                var uzrast = kat == null ? null : uzrasne.FirstOrDefault(u => u.Id == kat.UzrasnaKategorijaId);
                return kat == null || uzrast == null ? null : NazivEkipneKate(kataKategorije, uzrast, kat);
            }
            if (prijava.TipPrijave == TipPrijave.PojedinacneBorbe && prijava.TezinskaKategorijaId != null)
            {
                var kat = tezinske.FirstOrDefault(t => t.Id == prijava.TezinskaKategorijaId);
                var uzrast = kat == null ? null : uzrasne.FirstOrDefault(u => u.Id == kat.UzrasnaKategorijaId);
                return kat == null || uzrast == null ? null : NazivBorbe(uzrast, takmicar.Pol, kat);
            }
            return null;
        }

        // "Ekipno kate • Kadeti" — oznaka se dodaje samo ako uzrast ima vise ekipnih kata kategorija.
        private static string NazivEkipneKate(List<KataKategorija> kataKategorije, UzrasnaKategorija uzrast, KataKategorija kat)
        {
            var vise = kataKategorije.Count(k => k.UzrasnaKategorijaId == uzrast.Id && k.Ekipno) > 1;
            return vise ? $"Ekipno kate • {uzrast.Naziv} • {kat.Oznaka}" : $"Ekipno kate • {uzrast.Naziv}";
        }

        private static bool PojasDozvoljen(UzrasnaKategorija uzrast, Takmicar takmicar) =>
            KlasaPojasaHelper.PojasDozvoljenZaUzrast(takmicar.Pojas, uzrast.Template?.DozvoljeneKlase ?? DozvoljeneKlase.Sve);

        private static string NazivKate(UzrasnaKategorija uzrast, KataKategorija kat) =>
            $"Kate • {uzrast.Naziv} • {kat.Oznaka}";

        private static string NazivBorbe(UzrasnaKategorija uzrast, Pol pol, TezinskaKategorija kat)
        {
            var klasaDeo = kat.Klasa != null ? $"{kat.Klasa} klasa • " : string.Empty;
            return $"Borbe • {uzrast.Naziv} • {PolOznaka(pol)} • {klasaDeo}{kat.Oznaka}";
        }

        // Tezinske kategorije za uzrast, pol i klasu pojasa takmicara, od najlakse ka najtezoj.
        private static List<TezinskaKategorija> KandidatiBorbe(List<TezinskaKategorija> tezinske, UzrasnaKategorija uzrast, Takmicar takmicar)
        {
            var klasaPojasa = KlasaPojasaHelper.TezinskaKlasaPojasa(takmicar.Pojas);
            return tezinske
                .Where(t => t.UzrasnaKategorijaId == uzrast.Id && t.Pol == takmicar.Pol
                    && (t.Klasa == null || t.Klasa == klasaPojasa))
                .OrderBy(t => t.Redosled)
                .ToList();
        }

        // Kategorija po tezini takmicara (automatski izbor, isto kao do sada).
        private static TezinskaKategorija? IzaberiBorbeKategoriju(List<TezinskaKategorija> kandidati, Takmicar takmicar)
        {
            if (kandidati.Count == 0) return null;
            return kandidati.FirstOrDefault(t => t.GranicaDo != null && takmicar.Tezina <= t.GranicaDo)
                   ?? kandidati.FirstOrDefault(t => t.GranicaDo == null)
                   ?? kandidati[kandidati.Count - 1];
        }

        // ── SKS category name helpers (unchanged) ────────────────────────────────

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
            // APS pravilo na kategorijskom nivou.
            var dozvoljene = uzrast.Template?.DozvoljeneKlase ?? DozvoljeneKlase.Sve;
            if (!KlasaPojasaHelper.PojasDozvoljenZaUzrast(takmicar.Pojas, dozvoljene))
                return null;

            var klasa = KlasaPojasaHelper.KataKlasa(takmicar.Pojas);
            var kat = kataKategorije
                .Where(k => k.UzrasnaKategorijaId == uzrast.Id && !k.Ekipno && !k.Apsolutno
                    && k.Klase != null && k.Klase.Any(kl => kl.Klasa == klasa))
                .OrderBy(k => k.Redosled)
                .FirstOrDefault();
            return kat == null ? null : NazivKate(uzrast, kat);
        }

        private static string? NazivKataEkipno(List<KataKategorija> kataKategorije, UzrasnaKategorija uzrast)
        {
            var kat = kataKategorije.FirstOrDefault(k => k.UzrasnaKategorijaId == uzrast.Id && k.Ekipno);
            return kat == null ? null : $"Ekipno kate • {uzrast.Naziv}";
        }

        // Raspored sa separacijom klubova: round-robin po klubovima tako da takmicari
        // iz istog kluba budu maksimalno razmaknuti u zrebu (sprecava susrete u 1. kolu
        // dok god ima dovoljno protivnika iz drugih klubova). Kapacitet kategorije sa
        // svim takmicarima iz istog kluba prolazi netaknut (ne moze se izbeci).
        private static List<Takmicar> RasporediSaSeparacijomKlubova(IEnumerable<Takmicar> takmicari, Random rng)
        {
            // Random unutar svake klub-grupe pa round-robin po grupama, najvecu prvo (smanjuje
            // verovatnocu da se ostanu vise takmicara istog kluba u tail-u).
            var grupe = takmicari
                .GroupBy(t => t.KlubId)
                .Select(g => new Queue<Takmicar>(g.OrderBy(_ => rng.Next())))
                .OrderByDescending(q => q.Count)
                .ToList();

            var rezultat = new List<Takmicar>();
            while (grupe.Any(q => q.Count > 0))
            {
                foreach (var grupa in grupe)
                {
                    if (grupa.Count > 0) rezultat.Add(grupa.Dequeue());
                }
            }
            return rezultat;
        }

        private static string? NazivBorbePojedinacno(List<TezinskaKategorija> tezinske, UzrasnaKategorija uzrast, Takmicar takmicar)
        {
            // APS pravilo: belt-derivisana klasa takmicara mora biti u dozvoljenim klasama uzrasta.
            // Ako sablon nije dodeljen (legacy), default Sve — propusta sve klase.
            var dozvoljene = uzrast.Template?.DozvoljeneKlase ?? DozvoljeneKlase.Sve;
            if (!KlasaPojasaHelper.PojasDozvoljenZaUzrast(takmicar.Pojas, dozvoljene))
                return null;

            var kat = IzaberiBorbeKategoriju(KandidatiBorbe(tezinske, uzrast, takmicar), takmicar);
            return kat == null ? null : NazivBorbe(uzrast, takmicar.Pol, kat);
        }

        private static string NazivBorbeEkipno(UzrasnaKategorija uzrast, Pol pol)
        {
            return $"Ekipno borbe • {uzrast.Naziv} • {PolOznaka(pol)}";
        }

        // Ekipni zreb (non-persistentno): grupisanje po (TipPrijave, UzrasnaKategorijaId, Pol),
        // klubska separacija unutar kategorije, slot-based bracket sa BYE pozicijama. Reuse
        // RasporediSaSeparacijomKlubova generalizovan na bilo koju listu sa KlubId.
        public async Task<EkipniZrebDto> NapraviEkipniZrebAsync(int turnirId)
        {
            _log.LogInformation("Kreiranje ekipnog zreba za turnir {TurnirId}", turnirId);

            var ekipe = (await _ekipaRepozitorijum.DajZaTurnirAsync(turnirId)).ToList();
            var rng = new Random();
            var rezultat = new EkipniZrebDto { TurnirId = turnirId, Generisano = DateTime.UtcNow };

            // Grupisanje po (TipPrijave, UzrasnaKategorijaId, Pol).
            var grupe = ekipe.GroupBy(e => (e.TipPrijave, e.UzrasnaKategorijaId, e.Pol));
            foreach (var grupa in grupe)
            {
                var prvi = grupa.First();
                var uzrastNaziv = prvi.UzrasnaKategorija?.Naziv ?? $"#{prvi.UzrasnaKategorijaId}";
                var disciplinaNaziv = prvi.TipPrijave == TipPrijave.EkipnoKate ? "Ekipno kate" : "Ekipno borbe";
                var naziv = $"{disciplinaNaziv} • {uzrastNaziv} • {PolOznaka(prvi.Pol)}";

                var izmesane = RasporediSaSeparacijomKlubovaGenericki(grupa, e => e.KlubId, rng);
                var kategorija = new EkipnaKategorijaDto
                {
                    Naziv = naziv,
                    TipPrijave = prvi.TipPrijave,
                    Pol = prvi.Pol,
                    UzrasnaKategorijaId = prvi.UzrasnaKategorijaId
                };
                int pozicija = 1;
                foreach (var e in izmesane)
                {
                    kategorija.Ekipe.Add(new EkipaUZrebuDto
                    {
                        EkipaId = e.Id, Naziv = e.Naziv, KlubId = e.KlubId, KlubNaziv = e.Klub?.Naziv, Pozicija = pozicija++
                    });
                }
                kategorija.Mecevi = GenerisiEkipniBracket(kategorija.Ekipe, rng);
                rezultat.Kategorije.Add(kategorija);
            }

            _log.LogInformation("Ekipni zreb generisan: {Br} kategorija, {Ek} ekipa", rezultat.Kategorije.Count, ekipe.Count);
            return rezultat;
        }

        // Generic verzija RasporediSaSeparacijomKlubova: round-robin po klubu, najveca grupa prva.
        private static List<T> RasporediSaSeparacijomKlubovaGenericki<T>(IEnumerable<T> items, Func<T, int> klubSelector, Random rng)
        {
            var grupe = items
                .GroupBy(klubSelector)
                .Select(g => new Queue<T>(g.OrderBy(_ => rng.Next())))
                .OrderByDescending(q => q.Count)
                .ToList();
            var rezultat = new List<T>();
            while (grupe.Any(q => q.Count > 0))
            {
                foreach (var grupa in grupe)
                    if (grupa.Count > 0) rezultat.Add(grupa.Dequeue());
            }
            return rezultat;
        }

        private static List<EkipniMecDto> GenerisiEkipniBracket(List<EkipaUZrebuDto> ekipe, Random rng)
        {
            int n = ekipe.Count;
            var mecevi = new List<EkipniMecDto>();
            if (n <= 1) return mecevi;

            int velicina = SljedecaStepenaDvojke(n);
            bool dveNoge = velicina > 16;

            if (dveNoge)
            {
                int legSize = velicina / 2;
                var n1 = ekipe.Take(legSize).ToList();
                var n2 = ekipe.Skip(legSize).ToList();
                mecevi.AddRange(GenerisiEkipniBracketNoge(1, n1, legSize, rng));
                mecevi.AddRange(GenerisiEkipniBracketNoge(2, n2, legSize, rng));
                mecevi.Add(new EkipniMecDto { Noga = null, Runda = 1, BrojMecaURundi = 1, JeFinale = true });
                mecevi.Add(new EkipniMecDto { Noga = null, Runda = 1, BrojMecaURundi = 2, JeTreceMesto = true });
            }
            else
            {
                mecevi.AddRange(GenerisiEkipniBracketNoge(1, ekipe, velicina, rng));
                if (n >= 4)
                {
                    int totalRundi = (int)Math.Log2(velicina);
                    mecevi.Add(new EkipniMecDto { Noga = 1, Runda = totalRundi, BrojMecaURundi = 2, JeTreceMesto = true });
                }
            }

            return mecevi;
        }

        private static List<EkipniMecDto> GenerisiEkipniBracketNoge(int noga, List<EkipaUZrebuDto> ekipe, int velicina, Random rng)
        {
            var slotovi = new (EkipaUZrebuDto? ekipa, bool jeBye)[velicina];
            for (int i = 0; i < ekipe.Count; i++) slotovi[i] = (ekipe[i], false);
            for (int i = ekipe.Count; i < velicina; i++) slotovi[i] = (null, true);
            for (int i = velicina - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (slotovi[i], slotovi[j]) = (slotovi[j], slotovi[i]);
            }

            int totalRundi = (int)Math.Log2(velicina);
            var mecevi = new List<EkipniMecDto>();
            for (int i = 0; i < velicina / 2; i++)
            {
                var (e1, b1) = slotovi[i * 2];
                var (e2, b2) = slotovi[i * 2 + 1];
                mecevi.Add(new EkipniMecDto
                {
                    Noga = noga, Runda = 1, BrojMecaURundi = i + 1,
                    Ekipa1Id = e1?.EkipaId, Ekipa1Naziv = e1?.Naziv, Ekipa1JeBye = b1,
                    Ekipa2Id = e2?.EkipaId, Ekipa2Naziv = e2?.Naziv, Ekipa2JeBye = b2
                });
            }
            for (int runda = 2; runda <= totalRundi; runda++)
            {
                int matchCount = velicina / (int)Math.Pow(2, runda);
                for (int j = 1; j <= matchCount; j++)
                    mecevi.Add(new EkipniMecDto { Noga = noga, Runda = runda, BrojMecaURundi = j });
            }
            return mecevi;
        }
    }
}
