using Diplomski.Aplikacija.DTOs;
using Diplomski.Aplikacija.Interfejsi;

namespace Diplomski.Prezentacija.Endpoints
{
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this WebApplication app)
        {
            var grupa = app.MapGroup("/auth").RequireRateLimiting("auth");

            grupa.MapPost("/registracija", async (RegistracijaDto dto, IAuthServis authServis) =>
            {
                if (string.IsNullOrWhiteSpace(dto.KorisnikIme) || string.IsNullOrWhiteSpace(dto.Lozinka))
                    return Results.BadRequest("Korisničko ime i lozinka su obavezni.");

                var rezultat = await authServis.RegistrujAsync(dto);
                if (rezultat == null)
                    return Results.Conflict("Korisničko ime je već zauzeto.");

                return Results.Ok(rezultat);
            });

            grupa.MapPost("/prijava", async (PrijavaDto dto, IAuthServis authServis) =>
            {
                var rezultat = await authServis.PrijaviAsync(dto);
                if (rezultat == null)
                    return Results.Unauthorized();

                return Results.Ok(rezultat);
            });
        }
    }
}
