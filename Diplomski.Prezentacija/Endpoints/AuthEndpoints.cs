using Diplomski.Aplikacija.DTOs;
using Diplomski.Aplikacija.Interfejsi;

namespace Diplomski.Prezentacija.Endpoints
{
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
        {
            var grupa = app.MapGroup("/auth").RequireRateLimiting("auth");

            grupa.MapPost("/registracija", async (RegistracijaDto dto, IAuthServis authServis) =>
            {
                var rezultat = await authServis.RegistrujAsync(dto);
                if (!rezultat.Uspesno)
                    return Results.Conflict(new { greska = rezultat.Greska });

                return Results.Ok(rezultat.Vrednost);
            }).WithValidation<RegistracijaDto>();

            grupa.MapPost("/prijava", async (PrijavaDto dto, IAuthServis authServis) =>
            {
                var rezultat = await authServis.PrijaviAsync(dto);
                if (!rezultat.Uspesno)
                    return Results.Unauthorized();

                return Results.Ok(rezultat.Vrednost);
            });
        }
    }
}
