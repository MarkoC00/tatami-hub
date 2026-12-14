using Diplomski.Aplikacija.DTOs;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Prezentacija.Endpoints
{
    // Admin CRUD za SKS kategorijski sistem: sezone, uzrasne/tezinske/kata kategorije.
    public static class SksEndpoints
    {
        public static void MapSksEndpoints(this IEndpointRouteBuilder app)
        {
            var grupa = app.MapGroup("/sezone").RequireAuthorization(p => p.RequireRole("Admin"));

            // Uzrasne kategorije sezone turnira (ili aktivne sezone ako turnir nema sezonu).
            // Dostupno svakom prijavljenom korisniku — klubu treba za registraciju ekipa,
            // dok je /sezone/{id} samo za admina.
            app.MapGet("/turniri/{turnirId:int}/uzrasne-kategorije", async (int turnirId,
                ITurnirRepozitorijum turnirRepo, ISezonaRepozitorijum sezonaRepo) =>
            {
                var turnir = await turnirRepo.DajPoIdAsync(turnirId);
                if (turnir == null) return Results.NotFound();
                var sezonaId = turnir.SezonaId ?? (await sezonaRepo.DajAktivnuAsync())?.Id;
                var sezona = sezonaId == null ? null : await sezonaRepo.DajSaKonfiguracijomAsync(sezonaId.Value);
                var uzrasne = (sezona?.UzrasneKategorije ?? Enumerable.Empty<UzrasnaKategorija>())
                    .OrderBy(u => u.Disciplina).ThenBy(u => u.Redosled).Select(MapUzrasna).ToList();
                return Results.Ok(uzrasne);
            }).RequireAuthorization();

            // ===== Sezone =====
            grupa.MapGet("/", async (ISezonaRepozitorijum repo) =>
            {
                var sve = await repo.DajSveAsync();
                return Results.Ok(sve.Select(MapSezona));
            });

            grupa.MapGet("/{id:int}", async (int id, ISezonaRepozitorijum repo) =>
            {
                var sezona = await repo.DajSaKonfiguracijomAsync(id);
                if (sezona == null) return Results.NotFound();
                return Results.Ok(MapKonfiguracija(sezona));
            });

            grupa.MapPost("/", async (SezonaDto dto, ISezonaRepozitorijum repo) =>
            {
                var sezona = new Sezona { Naziv = dto.Naziv, Aktivna = dto.Aktivna };
                if (sezona.Aktivna) await DeaktivirajOstale(repo, sezona);
                await repo.DodajAsync(sezona);
                await repo.SnimiPromeneAsync();
                return Results.Created($"/sezone/{sezona.Id}", MapSezona(sezona));
            });

            grupa.MapPut("/{id:int}", async (int id, SezonaDto dto, ISezonaRepozitorijum repo) =>
            {
                var sezona = await repo.DajPoIdAsync(id);
                if (sezona == null) return Results.NotFound();
                sezona.Naziv = dto.Naziv;
                sezona.Aktivna = dto.Aktivna;
                if (sezona.Aktivna) await DeaktivirajOstale(repo, sezona);
                await repo.AzurirajAsync(sezona);
                await repo.SnimiPromeneAsync();
                return Results.Ok(MapSezona(sezona));
            });

            grupa.MapDelete("/{id:int}", async (int id, ISezonaRepozitorijum repo) =>
            {
                var sezona = await repo.DajPoIdAsync(id);
                if (sezona == null) return Results.NotFound();
                await repo.ObrisiAsync(id);
                await repo.SnimiPromeneAsync();
                return Results.NoContent();
            });

            // ===== Trajni sabloni uzrasnih kategorija =====
            app.MapGet("/uzrasne-templates", async (ApplicationDbContext db) =>
            {
                var sve = await db.UzrasneKategorijeTemplate
                    .OrderBy(t => t.Redosled)
                    .Select(t => new UzrasnaKategorijaTemplateDto
                    {
                        Id = t.Id,
                        Naziv = t.Naziv,
                        Disciplina = t.Disciplina,
                        Redosled = t.Redosled,
                        DozvoljeneKlase = t.DozvoljeneKlase
                    })
                    .ToListAsync();
                return Results.Ok(sve);
            }).RequireAuthorization();

            // Auto-popuni novu sezonu praznim UzrasneKategorije za svaki sablon (admin posle unosi godiste).
            grupa.MapPost("/{sezonaId:int}/uzrasne-iz-sablona", async (int sezonaId, ApplicationDbContext db) =>
            {
                if (!await db.Sezone.AnyAsync(s => s.Id == sezonaId)) return Results.NotFound("Sezona ne postoji.");
                var sabloni = await db.UzrasneKategorijeTemplate.ToListAsync();
                var postojeci = await db.UzrasneKategorije
                    .Where(u => u.SezonaId == sezonaId)
                    .Select(u => new { u.Naziv, u.Disciplina })
                    .ToListAsync();
                var postojeciSet = postojeci.Select(p => (p.Naziv, p.Disciplina)).ToHashSet();

                int dodato = 0;
                foreach (var t in sabloni)
                {
                    if (postojeciSet.Contains((t.Naziv, t.Disciplina))) continue;
                    db.UzrasneKategorije.Add(new UzrasnaKategorija
                    {
                        SezonaId = sezonaId,
                        Naziv = t.Naziv,
                        Disciplina = t.Disciplina,
                        Redosled = t.Redosled,
                        TemplateId = t.Id
                    });
                    dodato++;
                }
                await db.SaveChangesAsync();
                return Results.Ok(new { dodato });
            });

            // ===== Uzrasne kategorije =====
            grupa.MapPost("/{sezonaId:int}/uzrasne", async (int sezonaId, UzrasnaKategorijaDto dto, IUzrasnaKategorijaRepozitorijum repo) =>
            {
                var k = new UzrasnaKategorija
                {
                    SezonaId = sezonaId,
                    Naziv = dto.Naziv,
                    Disciplina = dto.Disciplina,
                    GodisteMin = dto.GodisteMin,
                    GodisteMax = dto.GodisteMax,
                    Redosled = dto.Redosled,
                    TemplateId = dto.TemplateId
                };
                await repo.DodajAsync(k);
                await repo.SnimiPromeneAsync();
                return Results.Created($"/uzrasne/{k.Id}", MapUzrasna(k));
            });

            app.MapPut("/uzrasne/{id:int}", async (int id, UzrasnaKategorijaDto dto, IUzrasnaKategorijaRepozitorijum repo) =>
            {
                var k = await repo.DajPoIdAsync(id);
                if (k == null) return Results.NotFound();
                k.Naziv = dto.Naziv;
                k.Disciplina = dto.Disciplina;
                k.GodisteMin = dto.GodisteMin;
                k.GodisteMax = dto.GodisteMax;
                k.Redosled = dto.Redosled;
                if (dto.TemplateId.HasValue) k.TemplateId = dto.TemplateId;
                await repo.AzurirajAsync(k);
                await repo.SnimiPromeneAsync();
                return Results.Ok(MapUzrasna(k));
            }).RequireAuthorization(p => p.RequireRole("Admin"));

            app.MapDelete("/uzrasne/{id:int}", async (int id,
                IUzrasnaKategorijaRepozitorijum repo,
                ITezinskaKategorijaRepozitorijum tezRepo,
                IKataKategorijaRepozitorijum kataRepo) =>
            {
                var k = await repo.DajPoIdAsync(id);
                if (k == null) return Results.NotFound();

                var tezinske = await tezRepo.DajPoSezoniAsync(k.SezonaId);
                var kata = await kataRepo.DajPoSezoniAsync(k.SezonaId);
                if (tezinske.Any(t => t.UzrasnaKategorijaId == id) || kata.Any(c => c.UzrasnaKategorijaId == id))
                    return Results.BadRequest("Uzrasna kategorija ima vezane tezinske/kata kategorije. Obrišite ih prvo.");

                await repo.ObrisiAsync(id);
                await repo.SnimiPromeneAsync();
                return Results.NoContent();
            }).RequireAuthorization(p => p.RequireRole("Admin"));

            // ===== Tezinske kategorije =====
            grupa.MapPost("/{sezonaId:int}/tezinske", async (int sezonaId, TezinskaKategorijaDto dto, ITezinskaKategorijaRepozitorijum repo) =>
            {
                var k = new TezinskaKategorija
                {
                    SezonaId = sezonaId,
                    UzrasnaKategorijaId = dto.UzrasnaKategorijaId,
                    Pol = dto.Pol,
                    TipTakmicenja = dto.TipTakmicenja,
                    Klasa = dto.Klasa,
                    Oznaka = dto.Oznaka,
                    GranicaDo = dto.GranicaDo,
                    Redosled = dto.Redosled
                };
                await repo.DodajAsync(k);
                await repo.SnimiPromeneAsync();
                return Results.Created($"/tezinske/{k.Id}", MapTezinska(k));
            });

            app.MapPut("/tezinske/{id:int}", async (int id, TezinskaKategorijaDto dto, ITezinskaKategorijaRepozitorijum repo) =>
            {
                var k = await repo.DajPoIdAsync(id);
                if (k == null) return Results.NotFound();
                k.UzrasnaKategorijaId = dto.UzrasnaKategorijaId;
                k.Pol = dto.Pol;
                k.TipTakmicenja = dto.TipTakmicenja;
                k.Klasa = dto.Klasa;
                k.Oznaka = dto.Oznaka;
                k.GranicaDo = dto.GranicaDo;
                k.Redosled = dto.Redosled;
                await repo.AzurirajAsync(k);
                await repo.SnimiPromeneAsync();
                return Results.Ok(MapTezinska(k));
            }).RequireAuthorization(p => p.RequireRole("Admin"));

            app.MapDelete("/tezinske/{id:int}", async (int id, ITezinskaKategorijaRepozitorijum repo) =>
            {
                var k = await repo.DajPoIdAsync(id);
                if (k == null) return Results.NotFound();
                await repo.ObrisiAsync(id);
                await repo.SnimiPromeneAsync();
                return Results.NoContent();
            }).RequireAuthorization(p => p.RequireRole("Admin"));

            // ===== Kata kategorije =====
            grupa.MapPost("/{sezonaId:int}/kata", async (int sezonaId, KataKategorijaDto dto, IKataKategorijaRepozitorijum repo) =>
            {
                var klaseUnik = dto.Klase.Distinct().ToList();
                var k = new KataKategorija
                {
                    SezonaId = sezonaId,
                    UzrasnaKategorijaId = dto.UzrasnaKategorijaId,
                    TipTakmicenja = dto.TipTakmicenja,
                    Apsolutno = dto.Apsolutno,
                    Ekipno = dto.Ekipno,
                    Oznaka = IzracunajOznakuKate(dto.Apsolutno, klaseUnik),
                    Redosled = dto.Redosled,
                    Klase = klaseUnik.Select(kl => new KataKategorijaKlasa { Klasa = kl }).ToList()
                };
                await repo.DodajAsync(k);
                await repo.SnimiPromeneAsync();
                return Results.Created($"/kata/{k.Id}", MapKata(k));
            });

            app.MapPut("/kata/{id:int}", async (int id, KataKategorijaDto dto, IKataKategorijaRepozitorijum repo) =>
            {
                var k = await repo.DajPoIdAsync(id);
                if (k == null) return Results.NotFound();
                var klaseUnik = dto.Klase.Distinct().ToList();
                k.UzrasnaKategorijaId = dto.UzrasnaKategorijaId;
                k.TipTakmicenja = dto.TipTakmicenja;
                k.Apsolutno = dto.Apsolutno;
                k.Ekipno = dto.Ekipno;
                k.Oznaka = IzracunajOznakuKate(dto.Apsolutno, klaseUnik);
                k.Redosled = dto.Redosled;
                // Ukloni stare veze sa klasama pre nego sto dodelimo nove (inace ostaju siroce).
                await repo.ObrisiKlaseAsync(id);
                k.Klase = klaseUnik.Select(kl => new KataKategorijaKlasa { Klasa = kl }).ToList();
                await repo.AzurirajAsync(k);
                await repo.SnimiPromeneAsync();
                return Results.Ok(MapKata(k));
            }).RequireAuthorization(p => p.RequireRole("Admin"));

            app.MapDelete("/kata/{id:int}", async (int id, IKataKategorijaRepozitorijum repo) =>
            {
                var k = await repo.DajPoIdAsync(id);
                if (k == null) return Results.NotFound();
                await repo.ObrisiAsync(id);
                await repo.SnimiPromeneAsync();
                return Results.NoContent();
            }).RequireAuthorization(p => p.RequireRole("Admin"));
        }

        // Server-derivisana oznaka kata kategorije: APS ako apsolutno, inace lista klasa npr. "B/C klasa".
        private static string IzracunajOznakuKate(bool apsolutno, IReadOnlyList<Klasa> klase)
        {
            if (apsolutno) return "APS";
            if (klase.Count == 0) return "—";
            var sortirane = klase.OrderBy(k => (int)k).Select(k => k.ToString());
            return string.Join("/", sortirane) + " klasa";
        }

        private static async Task DeaktivirajOstale(ISezonaRepozitorijum repo, Sezona aktivna)
        {
            var sve = await repo.DajSveAsync();
            foreach (var s in sve.Where(s => s.Aktivna && s.Id != aktivna.Id))
            {
                s.Aktivna = false;
                await repo.AzurirajAsync(s);
            }
        }

        private static SezonaDto MapSezona(Sezona s) => new()
        {
            Id = s.Id,
            Naziv = s.Naziv,
            Aktivna = s.Aktivna
        };

        private static UzrasnaKategorijaDto MapUzrasna(UzrasnaKategorija u) => new()
        {
            Id = u.Id,
            SezonaId = u.SezonaId,
            Naziv = u.Naziv,
            Disciplina = u.Disciplina,
            GodisteMin = u.GodisteMin,
            GodisteMax = u.GodisteMax,
            Redosled = u.Redosled,
            TemplateId = u.TemplateId,
            DozvoljeneKlase = u.Template?.DozvoljeneKlase ?? DozvoljeneKlase.Sve
        };

        private static TezinskaKategorijaDto MapTezinska(TezinskaKategorija t) => new()
        {
            Id = t.Id,
            SezonaId = t.SezonaId,
            UzrasnaKategorijaId = t.UzrasnaKategorijaId,
            Pol = t.Pol,
            TipTakmicenja = t.TipTakmicenja,
            Klasa = t.Klasa,
            Oznaka = t.Oznaka,
            GranicaDo = t.GranicaDo,
            Redosled = t.Redosled
        };

        private static KataKategorijaDto MapKata(KataKategorija k) => new()
        {
            Id = k.Id,
            SezonaId = k.SezonaId,
            UzrasnaKategorijaId = k.UzrasnaKategorijaId,
            TipTakmicenja = k.TipTakmicenja,
            Apsolutno = k.Apsolutno,
            Ekipno = k.Ekipno,
            Oznaka = k.Oznaka,
            Redosled = k.Redosled,
            Klase = k.Klase?.Select(x => x.Klasa).ToList() ?? new List<Klasa>()
        };

        private static SezonaKonfiguracijaDto MapKonfiguracija(Sezona s) => new()
        {
            Sezona = MapSezona(s),
            UzrasneKategorije = (s.UzrasneKategorije ?? Enumerable.Empty<UzrasnaKategorija>())
                .OrderBy(u => u.Disciplina).ThenBy(u => u.Redosled).Select(MapUzrasna).ToList(),
            TezinskeKategorije = (s.TezinskeKategorije ?? Enumerable.Empty<TezinskaKategorija>())
                .OrderBy(t => t.Redosled).Select(MapTezinska).ToList(),
            KataKategorije = (s.KataKategorije ?? Enumerable.Empty<KataKategorija>())
                .OrderBy(k => k.Redosled).Select(MapKata).ToList()
        };
    }
}
