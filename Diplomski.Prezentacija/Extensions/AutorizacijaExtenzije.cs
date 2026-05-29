using System.Security.Claims;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Microsoft.EntityFrameworkCore;
using Diplomski.Infrastruktura.Podaci;

namespace Diplomski.Prezentacija.Extensions
{
    // Pomocne metode za odredjivanje opsega vidljivosti privatnih podataka prijava.
    // Admin → sve; Klub koji je kreirao turnir → taj turnir; ostali Klub → samo sopstvene prijave.
    public static class AutorizacijaExtenzije
    {
        public static bool JeAdmin(this ClaimsPrincipal principal) =>
            principal.IsInRole(nameof(Uloga.Admin));

        public static bool JeKlub(this ClaimsPrincipal principal) =>
            principal.IsInRole(nameof(Uloga.Klub));

        public static int? KlubId(this ClaimsPrincipal principal)
        {
            var v = principal.FindFirst("KlubId")?.Value;
            return int.TryParse(v, out var id) ? id : null;
        }

        public static int? KorisnikId(this ClaimsPrincipal principal)
        {
            var v = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(v, out var id) ? id : null;
        }

        // Da li korisnik moze videti privatne podatke prijava za zadati turnir.
        // True: admin, ili klub-korisnik koji je kreirao turnir (upisan u TurnirOrganizatori).
        public static async Task<bool> MozeVidetiPrivatnePrijaveAsync(this ClaimsPrincipal principal, int turnirId, ApplicationDbContext db)
        {
            if (principal.JeAdmin()) return true;
            if (principal.JeKlub())
            {
                var korisnikId = principal.KorisnikId();
                if (korisnikId == null) return false;
                return await db.TurnirOrganizatori.AnyAsync(t => t.TurnirId == turnirId && t.KorisnikId == korisnikId);
            }
            return false;
        }
    }
}
