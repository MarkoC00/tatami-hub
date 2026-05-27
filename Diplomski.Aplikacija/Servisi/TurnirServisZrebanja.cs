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

        public TurnirServisZrebanja(ITurnirTakmicarRepozitorijum prijaveRepozitorijum, ITakmicarRepozitorijum takmicarRepozitorijum, ITurnirRepozitorijum turnirRepozitorijum, IZrebRepozitorijum zrebRepozitorijum)
        {
            _prijaveRepozitorijum = prijaveRepozitorijum;
            _takmicarRepozitorijum = takmicarRepozitorijum;
            _turnirRepozitorijum = turnirRepozitorijum;
            _zrebRepozitorijum = zrebRepozitorijum;
        }

        public async Task<Diplomski.Aplikacija.DTOs.RezultatiZrebaDto> NapraviZrebAsync(int turnirId)
        {
            var turnir = await _turnirRepozitorijum.DajPoIdAsync(turnirId);
            if (turnir == null) return new Diplomski.Aplikacija.DTOs.RezultatiZrebaDto();

            var prijave = await _prijaveRepozitorijum.DajSveAsync();
            var takmicari = await _takmicarRepozitorijum.DajSveAsync();

            var prijavljeni = prijave.Where(p => p.TurnirId == turnirId).ToList();

            var ucesnici = (from p in prijavljeni
                            join t in takmicari on p.TakmicarId equals t.Id
                            select new { Prijava = p, Takmicar = t }).ToList();

            var slucajan = new Random();
            var rezultat = new Dictionary<string, List<Takmicar>>();

            foreach (var tip in Enum.GetValues(typeof(TipPrijave)).Cast<TipPrijave>())
            {
                var zaTip = ucesnici.Where(u => u.Prijava.TipPrijave == tip).Select(u => u.Takmicar).ToList();
                if (!zaTip.Any()) continue;

                if (tip == TipPrijave.PojedinacneKate || tip == TipPrijave.EkipnoKate)
                {
                    var godineGrupe = DajGodineGrupeIzTurnira(turnir);
                    var grupisano = zaTip.GroupBy(t => new { t.Pol, t.Pojas, Godine = DajGodineGrupu(t.DatumRodjenja, godineGrupe) });
                    foreach (var grupa in grupisano)
                    {
                        var kljuc = $"{tip}_{grupa.Key.Pol}_{grupa.Key.Pojas}_{grupa.Key.Godine}";
                        var lista = grupa.ToList().OrderBy(_ => slucajan.Next()).ToList();
                        rezultat[kljuc] = lista;
                    }
                }
                else
                {
                    var tezine = zaTip.Select(t => t.Tezina).ToList();
                    var minTezina = tezine.Min();
                    var maxTezina = tezine.Max();
                    int brojKovala = turnir.BrojTezinskihKovala > 0 ? turnir.BrojTezinskihKovala : 5;

                    var godineGrupe = DajGodineGrupeIzTurnira(turnir);

                    var grupisano = zaTip.GroupBy(t => new { t.Pol, Godine = DajGodineGrupu(t.DatumRodjenja, godineGrupe), t.Pojas, TezinskаKovala = DajDinamicnuTezinskuKovalu(t.Tezina, minTezina, maxTezina, brojKovala) });
                    foreach (var grupa in grupisano)
                    {
                        var kljuc = $"{tip}_{grupa.Key.Pol}_{grupa.Key.Godine}_{grupa.Key.Pojas}_{grupa.Key.TezinskаKovala}";
                        var lista = grupa.ToList().OrderBy(_ => slucajan.Next()).ToList();
                        rezultat[kljuc] = lista;
                    }
                }
            }

            var zrebDto = new Diplomski.Aplikacija.DTOs.RezultatiZrebaDto
            {
                TurnirId = turnirId,
                Napravljeno = DateTime.UtcNow,
                Kategorije = rezultat.Select(par => new Diplomski.Aplikacija.DTOs.ZrebKategorijaDto
                {
                    Naziv = par.Key,
                    Prijave = par.Value.Select((t, indeks) => new Diplomski.Aplikacija.DTOs.ZrebDto { Pozicija = indeks + 1, TakmicarId = t.Id, Ime = t.Ime, Prezime = t.Prezime }).ToList()
                }).ToList()
            };

            var zreb = new Diplomski.Domen.Entiteti.Zreb { TurnirId = turnirId, NapravljenoU = DateTime.UtcNow };
            var kategorije = new List<Diplomski.Domen.Entiteti.ZrebKategorija>();
            foreach (var par in rezultat)
            {
                var kategorija = new Diplomski.Domen.Entiteti.ZrebKategorija { Naziv = par.Key };
                var stavke = new List<Diplomski.Domen.Entiteti.PrijavaZrebanja>();
                int pozicija = 1;
                foreach (var takmicar in par.Value)
                {
                    stavke.Add(new Diplomski.Domen.Entiteti.PrijavaZrebanja { TakmicarId = takmicar.Id, Pozicija = pozicija++ });
                }
                kategorija.Prijave = stavke;
                kategorije.Add(kategorija);
            }
            zreb.Kategorije = kategorije;

            var postoji = await _zrebRepozitorijum.PostojiZaTurnirAsync(turnirId);
            if (postoji)
            {
                throw new System.InvalidOperationException("Zrebovanje je vec odradjeno za ovaj turnir");
            }

            await _zrebRepozitorijum.DodajAsync(zreb);
            await _zrebRepozitorijum.SnimiPromeneAsync();

            return zrebDto;
        }

        private string DajDinamicnuTezinskuKovalu(decimal tezina, decimal min, decimal max, int kovale)
        {
            if (kovale <= 0) return "Sve";
            if (min == max) return "Sve";
            var raspon = max - min;
            var velicinaKovale = raspon / kovale;
            for (int i = 0; i < kovale; i++)
            {
                var donjaGranica = min + i * velicinaKovale;
                var gornjaGranica = (i == kovale - 1) ? max : donjaGranica + velicinaKovale;
                if (i == kovale - 1)
                {
                    if (tezina >= donjaGranica && tezina <= gornjaGranica) return $">={Math.Round(donjaGranica)}";
                }
                else
                {
                    if (tezina >= donjaGranica && tezina < gornjaGranica) return $"{Math.Round(donjaGranica)}-{Math.Round(gornjaGranica)}";
                }
            }
            return "Sve";
        }

        private List<int> DajGodineGrupeIzTurnira(Diplomski.Domen.Entiteti.Turnir? turnir)
        {
            var standardneGrupe = new List<int> { 12, 16, 18, 21 };
            if (turnir == null || string.IsNullOrWhiteSpace(turnir.SpecifikacijaGodineGrupa)) return standardneGrupe;
            try
            {
                return turnir.SpecifikacijaGodineGrupa.Split(',').Select(s => int.Parse(s.Trim())).OrderBy(x => x).ToList();
            }
            catch
            {
                return standardneGrupe;
            }
        }

        private string DajGodineGrupu(DateTime datumRodjenja, List<int> granice)
        {
            var godine = DateTime.UtcNow.Year - datumRodjenja.Year;
            if (datumRodjenja > DateTime.UtcNow.AddYears(-godine)) godine--;
            foreach (var granica in granice)
            {
                if (godine < granica) return $"U{granica}";
            }
            return "Senior";
        }
    }
}
