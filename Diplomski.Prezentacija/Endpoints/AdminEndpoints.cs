using Diplomski.Aplikacija.DTOs;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Prezentacija.Endpoints
{
    public static class AdminEndpoints
    {
        public static void MapAdminEndpoints(this WebApplication app)
        {
            var grupa = app.MapGroup("/admin").RequireAuthorization(p => p.RequireRole("Admin"));

            grupa.MapGet("/turniri/zahtevi", async (
                ITurnirRepozitorijum repozitorijum,
                Mapiranje.IMapiranje<Turnir, TurnirDto> mapiranje) =>
            {
                var svi = await repozitorijum.DajSveAsync();
                var zahtevi = svi
                    .Where(t => t.Status == StatusTurnira.NaCekanju || t.Status == StatusTurnira.Odbijen)
                    .Select(t => mapiranje.UDto(t));
                return Results.Ok(zahtevi);
            });

            grupa.MapPost("/turniri/{id:int}/odobri", async (int id, ITurnirRepozitorijum repozitorijum) =>
            {
                var turnir = await repozitorijum.DajPoIdAsync(id);
                if (turnir == null) return Results.NotFound();
                if (turnir.Status == StatusTurnira.Aktivan)
                    return Results.BadRequest("Turnir je već odobren.");

                turnir.Status = StatusTurnira.Aktivan;
                await repozitorijum.AzurirajAsync(turnir);
                await repozitorijum.SnimiPromeneAsync();
                return Results.NoContent();
            });

            grupa.MapPost("/turniri/{id:int}/odbij", async (int id, ITurnirRepozitorijum repozitorijum) =>
            {
                var turnir = await repozitorijum.DajPoIdAsync(id);
                if (turnir == null) return Results.NotFound();
                if (turnir.Status == StatusTurnira.Aktivan)
                    return Results.BadRequest("Odobren turnir ne može biti odbijen.");

                turnir.Status = StatusTurnira.Odbijen;
                await repozitorijum.AzurirajAsync(turnir);
                await repozitorijum.SnimiPromeneAsync();
                return Results.NoContent();
            });

            // ===== Organizatori (admin upravljanje) =====

            grupa.MapGet("/organizatori", async (ApplicationDbContext db) =>
            {
                var lista = await db.Korisnici
                    .Where(k => k.Uloga == Uloga.Organizator)
                    .Select(k => new { id = k.Id, korisnikIme = k.KorisnikIme })
                    .ToListAsync();
                return Results.Ok(lista);
            });

            grupa.MapPost("/organizatori", async (OrganizatorKreiranjeDto dto, ApplicationDbContext db) =>
            {
                if (string.IsNullOrWhiteSpace(dto.KorisnikIme) || string.IsNullOrWhiteSpace(dto.Lozinka))
                    return Results.BadRequest("Korisnicko ime i lozinka su obavezni.");
                if (await db.Korisnici.AnyAsync(k => k.KorisnikIme == dto.KorisnikIme))
                    return Results.Conflict("Korisnicko ime je vec zauzeto.");

                var k = new Korisnik
                {
                    KorisnikIme = dto.KorisnikIme,
                    LozinkaHash = BCrypt.Net.BCrypt.HashPassword(dto.Lozinka),
                    Uloga = Uloga.Organizator
                };
                db.Korisnici.Add(k);
                await db.SaveChangesAsync();
                return Results.Created($"/admin/organizatori/{k.Id}", new { id = k.Id, korisnikIme = k.KorisnikIme });
            });

            grupa.MapGet("/turniri/{turnirId:int}/organizatori", async (int turnirId, ApplicationDbContext db) =>
            {
                var lista = await db.TurnirOrganizatori
                    .Where(t => t.TurnirId == turnirId)
                    .Select(t => new { korisnikId = t.KorisnikId, korisnikIme = t.Korisnik!.KorisnikIme })
                    .ToListAsync();
                return Results.Ok(lista);
            });

            grupa.MapPost("/turniri/{turnirId:int}/organizatori/{korisnikId:int}", async (int turnirId, int korisnikId, ApplicationDbContext db) =>
            {
                if (!await db.Turniri.AnyAsync(t => t.Id == turnirId)) return Results.NotFound("Turnir ne postoji.");
                var k = await db.Korisnici.FindAsync(korisnikId);
                if (k == null || k.Uloga != Uloga.Organizator) return Results.BadRequest("Korisnik nije organizator.");
                if (await db.TurnirOrganizatori.AnyAsync(t => t.TurnirId == turnirId && t.KorisnikId == korisnikId))
                    return Results.Conflict("Vec je dodeljen.");

                db.TurnirOrganizatori.Add(new TurnirOrganizator { TurnirId = turnirId, KorisnikId = korisnikId });
                await db.SaveChangesAsync();
                return Results.NoContent();
            });

            grupa.MapDelete("/turniri/{turnirId:int}/organizatori/{korisnikId:int}", async (int turnirId, int korisnikId, ApplicationDbContext db) =>
            {
                var veza = await db.TurnirOrganizatori.FirstOrDefaultAsync(t => t.TurnirId == turnirId && t.KorisnikId == korisnikId);
                if (veza == null) return Results.NotFound();
                db.TurnirOrganizatori.Remove(veza);
                await db.SaveChangesAsync();
                return Results.NoContent();
            });
        }
    }
}
