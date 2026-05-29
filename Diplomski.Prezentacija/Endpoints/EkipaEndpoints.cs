using System.Security.Claims;
using Diplomski.Aplikacija.DTOs;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Prezentacija.Extensions;

namespace Diplomski.Prezentacija.Endpoints
{
    public static class EkipaEndpoints
    {
        public static void MapEkipaEndpoints(this WebApplication app)
        {
            app.MapGet("/turniri/{turnirId:int}/ekipe", async (int turnirId, IEkipaServis servis) =>
            {
                var sve = await servis.DajZaTurnirAsync(turnirId);
                return Results.Ok(sve);
            }).RequireAuthorization();

            app.MapPost("/turniri/{turnirId:int}/ekipe/kata", async (int turnirId,
                EkipaKreiranjeDto dto,
                ClaimsPrincipal korisnik,
                IEkipaServis servis,
                IEkipaRepozitorijum ekipaRepo) =>
            {
                var klubId = await OdrediKlubIdAsync(korisnik, dto, ekipaRepo);
                if (klubId == null) return Results.BadRequest("Klub se nije mogao odrediti iz odabranih takmicara.");
                var (ekipa, greska) = await servis.KreirajAsync(turnirId, klubId.Value, TipPrijave.EkipnoKate, dto);
                return greska != null ? Results.BadRequest(greska) : Results.Ok(ekipa);
            }).RequireAuthorization();

            app.MapPost("/turniri/{turnirId:int}/ekipe/kumite", async (int turnirId,
                EkipaKreiranjeDto dto,
                ClaimsPrincipal korisnik,
                IEkipaServis servis,
                IEkipaRepozitorijum ekipaRepo) =>
            {
                var klubId = await OdrediKlubIdAsync(korisnik, dto, ekipaRepo);
                if (klubId == null) return Results.BadRequest("Klub se nije mogao odrediti iz odabranih takmicara.");
                var (ekipa, greska) = await servis.KreirajAsync(turnirId, klubId.Value, TipPrijave.EkipnoBorbe, dto);
                return greska != null ? Results.BadRequest(greska) : Results.Ok(ekipa);
            }).RequireAuthorization();

            app.MapPut("/ekipe/{id:int}", async (int id,
                EkipaKreiranjeDto dto,
                ClaimsPrincipal korisnik,
                IEkipaServis servis) =>
            {
                int? ogranicenjeKlub = korisnik.JeAdmin() ? null : korisnik.KlubId();
                if (!korisnik.JeAdmin() && ogranicenjeKlub == null) return Results.Forbid();
                var (ekipa, greska) = await servis.AzurirajAsync(id, ogranicenjeKlub, dto);
                return greska != null ? Results.BadRequest(greska) : Results.Ok(ekipa);
            }).RequireAuthorization();

            app.MapPost("/turniri/{turnirId:int}/zreb-ekipa", async (int turnirId,
                ITurnirServisZrebanja zrebServis) =>
            {
                var rez = await zrebServis.NapraviEkipniZrebAsync(turnirId);
                return Results.Ok(rez);
            }).RequireAuthorization();

            app.MapDelete("/ekipe/{id:int}", async (int id,
                ClaimsPrincipal korisnik,
                IEkipaServis servis) =>
            {
                int? ogranicenjeKlub = korisnik.JeAdmin() ? null : korisnik.KlubId();
                if (!korisnik.JeAdmin() && ogranicenjeKlub == null) return Results.Forbid();
                var ok = await servis.ObrisiAsync(id, ogranicenjeKlub);
                return ok ? Results.NoContent() : Results.NotFound();
            }).RequireAuthorization();
        }

        // Klub registruje pod svojim KlubId. Admin nije vezan za klub — izvedi klubId iz takmicara
        // (svi clanovi ekipe moraju biti iz istog kluba; servis to dodatno validira).
        private static async Task<int?> OdrediKlubIdAsync(ClaimsPrincipal korisnik, EkipaKreiranjeDto dto, IEkipaRepozitorijum repo)
        {
            if (korisnik.JeKlub()) return korisnik.KlubId();
            if (!korisnik.JeAdmin()) return null;
            if (dto.TakmicarIds == null || dto.TakmicarIds.Count == 0) return null;
            var takmicari = await repo.DajTakmicarePoIdsAsync(dto.TakmicarIds);
            return takmicari.FirstOrDefault()?.KlubId;
        }
    }
}
