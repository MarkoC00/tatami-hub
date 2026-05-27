using Diplomski.Aplikacija.DTOs;

namespace Diplomski.Aplikacija.Interfejsi
{
    public interface IAuthServis
    {
        Task<TokenOdgovorDto?> RegistrujAsync(RegistracijaDto dto);
        Task<TokenOdgovorDto?> PrijaviAsync(PrijavaDto dto);
    }
}
