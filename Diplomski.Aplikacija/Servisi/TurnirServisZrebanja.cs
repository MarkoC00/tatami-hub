using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.Servisi
{
    public class TurnirServisZrebanja : ITurnirServisZrebanja
    {
        private readonly ITurnirTakmicarRepozitorijum _prijaveRepo;
        private readonly ITakmicarRepozitorijum _takmicarRepo;
        private readonly ITurnirRepozitorijum _turnirRepo;
        private readonly IZrebRepozitorijum _drawRepo;

        public TurnirServisZrebanja(ITurnirTakmicarRepozitorijum prijaveRepo, ITakmicarRepozitorijum takmicarRepo, ITurnirRepozitorijum turnirRepo, IZrebRepozitorijum drawRepo)
        {
            _prijaveRepo = prijaveRepo;
            _takmicarRepo = takmicarRepo;
            _turnirRepo = turnirRepo;
            _drawRepo = drawRepo;
        }

        public async Task<Diplomski.Aplikacija.DTOs.RezultatiZrebaDto> NapraviZrebAsync(int turnirId)
        {
            var turnir = await _turnirRepo.DajPoIdAsync(turnirId);
            if (turnir == null) return new Diplomski.Aplikacija.DTOs.RezultatiZrebaDto();

            var prijave = await _prijaveRepo.DajSveAsync();
            var takmicari = await _takmicarRepo.DajSveAsync();

            // Filter prijave for this turnir
            var prijavljeni = prijave.Where(p => p.TurnirId == turnirId).ToList();

            // Join with takmicari
            var ucesnici = (from p in prijavljeni
                            join t in takmicari on p.TakmicarId equals t.Id
                            select new { Prijava = p, Takmicar = t }).ToList();

            var rnd = new Random();
            var result = new Dictionary<string, List<Takmicar>>();

            // Grouping rules depending on TipPrijave
            foreach (var tip in Enum.GetValues(typeof(TipPrijave)).Cast<TipPrijave>())
            {
                var zaTip = ucesnici.Where(u => u.Prijava.TipPrijave == tip).Select(u => u.Takmicar).ToList();
                if (!zaTip.Any()) continue;

                // Improved grouping rules:
                // - For Kata (EkipneKate, PojedinacneKate): group by Pol, Pojas, AgeBracket
                // - For Borbe (EkipneBorbe, PojedinacneBorbe): group by Pol, AgeBracket, Pojas, dynamic weight bucket
                if (tip == TipPrijave.PojedinacneKate || tip == TipPrijave.EkipnoKate)
                {
                    var ageBrackets = GetAgeBracketsFromTurnir(turnir);
                    var grouped = zaTip.GroupBy(t => new { t.Pol, t.Pojas, Age = GetAgeBracket(t.DatumRodjenja, ageBrackets) });
                    foreach (var g in grouped)
                    {
                        var key = $"{tip}_{g.Key.Pol}_{g.Key.Pojas}_{g.Key.Age}";
                        var list = g.ToList().OrderBy(_ => rnd.Next()).ToList();
                        result[key] = list;
                    }
                }
                else // borbe
                {
                    // compute dynamic weight buckets across zaTip participants
                    var weights = zaTip.Select(t => t.Tezina).ToList();
                    var minW = weights.Min();
                    var maxW = weights.Max();
                    int bucketsCount = turnir.WeightBucketCount > 0 ? turnir.WeightBucketCount : 5;

                    var ageBrackets = GetAgeBracketsFromTurnir(turnir);

                    var grouped = zaTip.GroupBy(t => new { t.Pol, Age = GetAgeBracket(t.DatumRodjenja, ageBrackets), t.Pojas, WeightBucket = GetDynamicWeightBucket(t.Tezina, minW, maxW, bucketsCount) });
                    foreach (var g in grouped)
                    {
                        var key = $"{tip}_{g.Key.Pol}_{g.Key.Age}_{g.Key.Pojas}_{g.Key.WeightBucket}";
                        var list = g.ToList().OrderBy(_ => rnd.Next()).ToList();
                        result[key] = list;
                    }
                }
            }

            // Persist draw to DB (create Draw, Categories and Entries)
            // Use DrawRepozitorijum to check existing draw and persist
            var drawDto = new Diplomski.Aplikacija.DTOs.RezultatiZrebaDto
            {
                TurnirId = turnirId,
                Napravljeno = DateTime.UtcNow,
                Kategorije = result.Select(kvp => new Diplomski.Aplikacija.DTOs.ZrebKategorijaDto
                {
                    Naziv = kvp.Key,
                    Prijave = kvp.Value.Select((t, idx) => new Diplomski.Aplikacija.DTOs.ZrebDto { Pozicija = idx + 1, TakmicarId = t.Id, Ime = t.Ime, Prezime = t.Prezime }).ToList()
                }).ToList()
            };

            // persist
            var draw = new Diplomski.Domen.Entiteti.Zreb { TurnirId = turnirId, CreatedAt = DateTime.UtcNow };
            var categories = new List<Diplomski.Domen.Entiteti.ZrebKategorija>();
            foreach (var kvp in result)
            {
                var cat = new Diplomski.Domen.Entiteti.ZrebKategorija { Naziv = kvp.Key };
                var entries = new List<Diplomski.Domen.Entiteti.PrijavaZrebanja>();
                int pos = 1;
                foreach (var tak in kvp.Value)
                {
                    entries.Add(new Diplomski.Domen.Entiteti.PrijavaZrebanja { TakmicarId = tak.Id, Pozicija = pos++ });
                }
                cat.Prijave = entries;
                categories.Add(cat);
            }
            draw.Kategorije = categories;

            // Do not allow new draw if one already exists
            var exists = await _drawRepo.PostojiZaTurnirAsync(turnirId);
            if (exists)
            {
                throw new System.InvalidOperationException("Zrebovanje je vec odradjeno za ovaj turnir");
            }

            await _drawRepo.DodajAsync(draw);
            await _drawRepo.SnimiPromeneAsync();

            return drawDto;
        }

        private string GetWeightBucket(decimal tezina)
        {
            // Simple bucketing: 0-50, 50-60, 60-70, 70-80, 80+
            if (tezina < 50) return "-50";
            if (tezina < 60) return "50-60";
            if (tezina < 70) return "60-70";
            if (tezina < 80) return "70-80";
            return "80+";
        }

        private string GetAgeBracket(DateTime datumRodjenja)
        {
            return GetAgeBracket(datumRodjenja, GetAgeBracketsFromTurnir(null));
        }

        private string GetDynamicWeightBucket(decimal weight, decimal min, decimal max, int buckets)
        {
            if (buckets <= 0) return "All";
            if (min == max) return "All";
            var span = max - min;
            var bucketSize = span / buckets;
            for (int i = 0; i < buckets; i++)
            {
                var lower = min + i * bucketSize;
                var upper = (i == buckets - 1) ? max : lower + bucketSize;
                if (i == buckets - 1)
                {
                    if (weight >= lower && weight <= upper) return $"><={Math.Round(lower)}".Replace("><=", ">=");
                }
                else
                {
                    if (weight >= lower && weight < upper) return $"{Math.Round(lower)}-{Math.Round(upper)}";
                }
            }

            return "All";
        }

        private List<int> GetAgeBracketsFromTurnir(Diplomski.Domen.Entiteti.Turnir? turnir)
        {
            var defaultBrackets = new List<int> { 12, 16, 18, 21 };
            if (turnir == null || string.IsNullOrWhiteSpace(turnir.AgeBracketsSpec)) return defaultBrackets;
            try
            {
                return turnir.AgeBracketsSpec.Split(',').Select(s => int.Parse(s.Trim())).OrderBy(x => x).ToList();
            }
            catch
            {
                return defaultBrackets;
            }
        }

        private string GetAgeBracket(DateTime datumRodjenja, List<int> brackets)
        {
            var age = DateTime.UtcNow.Year - datumRodjenja.Year;
            if (datumRodjenja > DateTime.UtcNow.AddYears(-age)) age--;
            foreach (var b in brackets)
            {
                if (age < b) return $"U{b}";
            }
            return "Senior";
        }
    }
}
