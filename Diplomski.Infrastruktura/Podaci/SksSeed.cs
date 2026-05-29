using System.Linq;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Infrastruktura.Podaci
{
    // Runtime seed za SKS kategorijski sistem sezone 2025/2026.
    // Podaci su admin-izmenjivi, pa se seeduju samo ako tabela sezona jos ne postoji
    // (zato runtime seed, a ne HasData u migraciji).
    // Izvor: SKS sema "Uzrasne i tezinske kategorije za takmicarsku 2025./2026."
    public static class SksSeed
    {
        public static void Seed(ApplicationDbContext db)
        {
            SeedTemplates(db);

            if (db.Sezone.Any())
            {
                BackfillTemplateIds(db);
                return;
            }

            var sezona = new Sezona { Naziv = "2025/2026", Aktivna = true };
            db.Sezone.Add(sezona);

            var sve = new[] { Klasa.A, Klasa.B, Klasa.C, Klasa.D, Klasa.E };
            int uzrasniRedosled = 0;

            UzrasnaKategorija Uzrast(string naziv, Disciplina disc, int? min, int? max)
            {
                var tpl = db.UzrasneKategorijeTemplate.FirstOrDefault(t => t.Naziv == naziv && t.Disciplina == disc);
                var u = new UzrasnaKategorija
                {
                    Sezona = sezona,
                    Naziv = naziv,
                    Disciplina = disc,
                    GodisteMin = min,
                    GodisteMax = max,
                    Redosled = uzrasniRedosled++,
                    Template = tpl
                };
                db.UzrasneKategorije.Add(u);
                return u;
            }

            // ===== Uzrasne kategorije za borbe =====
            var bPio15 = Uzrast("Pioniri 2015", Disciplina.Borbe, 2015, 2015);
            var bPio14 = Uzrast("Pioniri 2014", Disciplina.Borbe, 2014, 2014);
            var bNad13 = Uzrast("Nade 2013", Disciplina.Borbe, 2013, 2013);
            var bNad12 = Uzrast("Nade 2012", Disciplina.Borbe, 2012, 2012);
            var bKad = Uzrast("Kadeti", Disciplina.Borbe, 2010, 2012);
            var bJun = Uzrast("Juniori", Disciplina.Borbe, 2008, 2010);
            var bMs = Uzrast("Mladi seniori", Disciplina.Borbe, 2005, 2008);
            var bSen = Uzrast("Seniori", Disciplina.Borbe, null, 2008);

            // ===== Uzrasne kategorije za kate =====
            var kPol17 = Uzrast("Poletarci 2017 i mladji", Disciplina.Kate, 2017, null);
            var kPol16 = Uzrast("Poletarci 2016", Disciplina.Kate, 2016, 2016);
            var kPio15 = Uzrast("Pioniri 2015", Disciplina.Kate, 2015, 2015);
            var kPio14 = Uzrast("Pioniri 2014", Disciplina.Kate, 2014, 2014);
            var kNad13 = Uzrast("Nade 2013", Disciplina.Kate, 2013, 2013);
            var kNad12 = Uzrast("Nade 2012", Disciplina.Kate, 2012, 2012);
            var kKad = Uzrast("Kadeti", Disciplina.Kate, 2010, 2012);
            var kJun = Uzrast("Juniori", Disciplina.Kate, 2008, 2010);
            var kMs = Uzrast("Mladi seniori", Disciplina.Kate, 2005, 2008);
            var kSen = Uzrast("Seniori", Disciplina.Kate, null, 2009);

            // ===== Tezinske kategorije =====
            int TezRedosled = 0;
            void Tez(UzrasnaKategorija u, Pol pol, TipTakmicenja tip, TezinskaKlasa? klasa, params decimal[] granice)
            {
                int i = 0;
                foreach (var g in granice)
                {
                    db.TezinskeKategorije.Add(new TezinskaKategorija
                    {
                        Sezona = sezona,
                        UzrasnaKategorija = u,
                        Pol = pol,
                        TipTakmicenja = tip,
                        Klasa = klasa,
                        Oznaka = $"-{g:0.##}",
                        GranicaDo = g,
                        Redosled = TezRedosled + i++
                    });
                }
                var poslednja = granice[^1];
                db.TezinskeKategorije.Add(new TezinskaKategorija
                {
                    Sezona = sezona,
                    UzrasnaKategorija = u,
                    Pol = pol,
                    TipTakmicenja = tip,
                    Klasa = klasa,
                    Oznaka = $"+{poslednja:0.##}",
                    GranicaDo = null,
                    Redosled = TezRedosled + i++
                });
                TezRedosled += i;
            }

            // Prvenstva i kupovi (ista tabela za oba tipa)
            foreach (var tip in new[] { TipTakmicenja.Prvenstvo, TipTakmicenja.Kup })
            {
                Tez(bPio15, Pol.zenski, tip, null, 30, 34, 37, 40);
                Tez(bPio15, Pol.muski, tip, null, 30, 35, 40, 45);
                Tez(bPio14, Pol.zenski, tip, null, 32, 36, 40, 44);
                Tez(bPio14, Pol.muski, tip, null, 35, 40, 45, 50);
                Tez(bNad13, Pol.zenski, tip, null, 35, 40, 45, 50);
                Tez(bNad13, Pol.muski, tip, null, 37, 42, 47, 52);
                Tez(bNad12, Pol.zenski, tip, null, 39, 44, 49, 54);
                Tez(bNad12, Pol.muski, tip, null, 40, 45, 50, 55);
                foreach (var kl in new TezinskaKlasa?[] { TezinskaKlasa.A, TezinskaKlasa.B })
                {
                    Tez(bKad, Pol.zenski, tip, kl, 47, 54, 61);
                    Tez(bKad, Pol.muski, tip, kl, 52, 57, 63, 70);
                }
                Tez(bJun, Pol.zenski, tip, null, 48, 53, 59, 66);
                Tez(bJun, Pol.muski, tip, null, 55, 61, 68, 76);
                Tez(bMs, Pol.zenski, tip, null, 50, 55, 61, 68);
                Tez(bMs, Pol.muski, tip, null, 60, 67, 75, 84);
                Tez(bSen, Pol.zenski, tip, null, 50, 55, 61, 68);
                Tez(bSen, Pol.muski, tip, null, 60, 67, 75, 84);
            }

            // Pozivni turniri (smanjen broj kategorija, bez podele kadeta na A/B)
            var poz = TipTakmicenja.Pozivni;
            foreach (var u in new[] { bPio15, bPio14 })
            {
                Tez(u, Pol.zenski, poz, null, 32, 40);
                Tez(u, Pol.muski, poz, null, 35, 45);
            }
            foreach (var u in new[] { bNad13, bNad12 })
            {
                Tez(u, Pol.zenski, poz, null, 39, 49);
                Tez(u, Pol.muski, poz, null, 37, 47);
            }
            Tez(bKad, Pol.zenski, poz, null, 47, 54);
            Tez(bKad, Pol.muski, poz, null, 57, 63);
            Tez(bJun, Pol.zenski, poz, null, 53, 59);
            Tez(bJun, Pol.muski, poz, null, 61, 68);
            Tez(bMs, Pol.zenski, poz, null, 55, 61);
            Tez(bMs, Pol.muski, poz, null, 67, 75);
            Tez(bSen, Pol.zenski, poz, null, 55, 61);
            Tez(bSen, Pol.muski, poz, null, 67, 75);

            // ===== Kata kategorije =====
            int kataRedosled = 0;
            void Kata(UzrasnaKategorija u, TipTakmicenja tip, string oznaka, bool aps, bool ekipno, params Klasa[] klase)
            {
                db.KataKategorije.Add(new KataKategorija
                {
                    Sezona = sezona,
                    UzrasnaKategorija = u,
                    TipTakmicenja = tip,
                    Oznaka = oznaka,
                    Apsolutno = aps,
                    Ekipno = ekipno,
                    Redosled = kataRedosled++,
                    Klase = klase.Select(k => new KataKategorijaKlasa { Klasa = k }).ToList()
                });
            }

            // Prvenstva i kupovi
            foreach (var tip in new[] { TipTakmicenja.Prvenstvo, TipTakmicenja.Kup })
            {
                foreach (var u in new[] { kPol17, kPol16 })
                {
                    Kata(u, tip, "E klasa", false, false, Klasa.E);
                    Kata(u, tip, "D klasa", false, false, Klasa.D);
                    Kata(u, tip, "C klasa", false, false, Klasa.C);
                    Kata(u, tip, "APS", true, false, Klasa.C, Klasa.D, Klasa.E);
                    Kata(u, tip, "Ekipno", false, true, sve);
                }
                foreach (var u in new[] { kPio15, kPio14 })
                {
                    Kata(u, tip, "E klasa", false, false, Klasa.E);
                    Kata(u, tip, "D klasa", false, false, Klasa.D);
                    Kata(u, tip, "C klasa", false, false, Klasa.C);
                    Kata(u, tip, "B klasa", false, false, Klasa.B);
                    Kata(u, tip, "APS", true, false, Klasa.B, Klasa.C, Klasa.D, Klasa.E);
                    Kata(u, tip, "Ekipno", false, true, sve);
                }
                foreach (var u in new[] { kNad13, kNad12 })
                {
                    Kata(u, tip, "E klasa", false, false, Klasa.E);
                    Kata(u, tip, "D klasa", false, false, Klasa.D);
                    Kata(u, tip, "C klasa", false, false, Klasa.C);
                    Kata(u, tip, "B klasa", false, false, Klasa.B);
                    Kata(u, tip, "A klasa", false, false, Klasa.A);
                    Kata(u, tip, "APS", true, false, sve);
                    Kata(u, tip, "Ekipno", false, true, sve);
                }
                foreach (var u in new[] { kKad, kJun, kMs, kSen })
                {
                    Kata(u, tip, "svi pojasevi", false, false, sve);
                    Kata(u, tip, "Ekipno", false, true, sve);
                }
            }

            // Pozivni turniri (kod pionira i nada klase se spajaju)
            foreach (var u in new[] { kPol17, kPol16 })
            {
                Kata(u, poz, "E klasa", false, false, Klasa.E);
                Kata(u, poz, "D klasa", false, false, Klasa.D);
                Kata(u, poz, "C klasa", false, false, Klasa.C);
                Kata(u, poz, "APS", true, false, Klasa.C, Klasa.D, Klasa.E);
                Kata(u, poz, "Ekipno", false, true, sve);
            }
            foreach (var u in new[] { kPio15, kPio14 })
            {
                Kata(u, poz, "E-D", false, false, Klasa.E, Klasa.D);
                Kata(u, poz, "C-B", false, false, Klasa.C, Klasa.B);
                Kata(u, poz, "APS", true, false, Klasa.B, Klasa.C, Klasa.D, Klasa.E);
                Kata(u, poz, "Ekipno", false, true, sve);
            }
            foreach (var u in new[] { kNad13, kNad12 })
            {
                Kata(u, poz, "E-D", false, false, Klasa.E, Klasa.D);
                Kata(u, poz, "C-B-A", false, false, Klasa.C, Klasa.B, Klasa.A);
                Kata(u, poz, "APS", true, false, sve);
                Kata(u, poz, "Ekipno", false, true, sve);
            }
            foreach (var u in new[] { kKad, kJun, kMs, kSen })
            {
                Kata(u, poz, "svi pojasevi", false, false, sve);
                Kata(u, poz, "Ekipno", false, true, sve);
            }

            // Postojeci turniri bez sezone dobijaju aktivnu sezonu da bi zreb radio.
            foreach (var t in db.Turniri.Where(t => t.SezonaId == null).ToList())
            {
                t.Sezona = sezona;
            }

            db.SaveChanges();
        }

        // Idempotent: seeduje trajne sablone uzrasnih kategorija (APS pravila kodirana kroz DozvoljeneKlase).
        private static void SeedTemplates(ApplicationDbContext db)
        {
            var postojeci = db.UzrasneKategorijeTemplate
                .Select(t => new { t.Naziv, t.Disciplina })
                .ToHashSet();

            void Tpl(string naziv, Disciplina disc, DozvoljeneKlase dozvoljene, int redosled)
            {
                if (postojeci.Contains(new { Naziv = naziv, Disciplina = disc })) return;
                db.UzrasneKategorijeTemplate.Add(new UzrasnaKategorijaTemplate
                {
                    Naziv = naziv,
                    Disciplina = disc,
                    DozvoljeneKlase = dozvoljene,
                    Redosled = redosled
                });
            }

            // APS pravila iz newFeatures.txt: Poletarci→CDE, Pioniri→BCDE, Nade→ABCDE, Kadeti+→SVE.
            var poletarci = DozvoljeneKlase.C | DozvoljeneKlase.D | DozvoljeneKlase.E;
            var pioniri = DozvoljeneKlase.B | DozvoljeneKlase.C | DozvoljeneKlase.D | DozvoljeneKlase.E;
            var nade = DozvoljeneKlase.Sve;
            var stariji = DozvoljeneKlase.Sve;

            // Borbe
            Tpl("Pioniri 2015", Disciplina.Borbe, pioniri, 0);
            Tpl("Pioniri 2014", Disciplina.Borbe, pioniri, 1);
            Tpl("Nade 2013", Disciplina.Borbe, nade, 2);
            Tpl("Nade 2012", Disciplina.Borbe, nade, 3);
            Tpl("Kadeti", Disciplina.Borbe, stariji, 4);
            Tpl("Juniori", Disciplina.Borbe, stariji, 5);
            Tpl("Mladi seniori", Disciplina.Borbe, stariji, 6);
            Tpl("Seniori", Disciplina.Borbe, stariji, 7);

            // Kate (dodatno Poletarci)
            Tpl("Poletarci 2017 i mladji", Disciplina.Kate, poletarci, 10);
            Tpl("Poletarci 2016", Disciplina.Kate, poletarci, 11);
            Tpl("Pioniri 2015", Disciplina.Kate, pioniri, 12);
            Tpl("Pioniri 2014", Disciplina.Kate, pioniri, 13);
            Tpl("Nade 2013", Disciplina.Kate, nade, 14);
            Tpl("Nade 2012", Disciplina.Kate, nade, 15);
            Tpl("Kadeti", Disciplina.Kate, stariji, 16);
            Tpl("Juniori", Disciplina.Kate, stariji, 17);
            Tpl("Mladi seniori", Disciplina.Kate, stariji, 18);
            Tpl("Seniori", Disciplina.Kate, stariji, 19);

            db.SaveChanges();
        }

        // Backfill: postojeci UzrasneKategorije bez TemplateId povezujemo sa sablonom po Naziv+Disciplina.
        private static void BackfillTemplateIds(ApplicationDbContext db)
        {
            var bezSablona = db.UzrasneKategorije
                .Where(u => u.TemplateId == null)
                .ToList();
            if (bezSablona.Count == 0) return;

            var sabloni = db.UzrasneKategorijeTemplate.ToList();
            bool ima = false;
            foreach (var u in bezSablona)
            {
                var tpl = sabloni.FirstOrDefault(t => t.Naziv == u.Naziv && t.Disciplina == u.Disciplina);
                if (tpl != null) { u.TemplateId = tpl.Id; ima = true; }
            }
            if (ima) db.SaveChanges();
        }
    }
}
