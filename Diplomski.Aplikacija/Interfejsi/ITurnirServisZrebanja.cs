using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.Interfejsi
{
    public interface ITurnirServisZrebanja
    {
        // Returns DTO results and persists draw to database. If draw already exists for the turnir, throws InvalidOperationException.
        Task<DTOs.RezultatiZrebaDto> NapraviZrebAsync(int turnirId);
    }
}
