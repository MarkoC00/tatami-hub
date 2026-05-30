using Diplomski.Aplikacija.DTOs;
using Diplomski.Aplikacija.Modeli;

namespace Diplomski.Aplikacija.Interfejsi
{
    public interface IAuthServis
    {
        Task<Rezultat<TokenOdgovorDto>> RegistrujAsync(RegistracijaDto dto);
        Task<Rezultat<TokenOdgovorDto>> PrijaviAsync(PrijavaDto dto);
    }
}
