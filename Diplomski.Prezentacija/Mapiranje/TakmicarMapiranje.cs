using Diplomski.Aplikacija.DTOs;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Prezentacija.Mapiranje
{
    public class TakmicarMapiranje : IMapiranje<Takmicar, TakmicarDto>
    {
        public TakmicarDto UDto(Takmicar takmicar) => new TakmicarDto
        {
            Id = takmicar.Id,
            KlubId = takmicar.KlubId,
            Ime = takmicar.Ime,
            Prezime = takmicar.Prezime,
            DatumRodjenja = takmicar.DatumRodjenja,
            Pol = takmicar.Pol,
            Tezina = takmicar.Tezina,
            Pojas = takmicar.Pojas,
            KlubNaziv = takmicar.Klub?.Naziv
        };

        public Takmicar UEntitet(TakmicarDto dto) => new Takmicar
        {
            Id = dto.Id,
            KlubId = dto.KlubId,
            Ime = dto.Ime,
            Prezime = dto.Prezime,
            DatumRodjenja = dto.DatumRodjenja,
            Pol = dto.Pol,
            Tezina = dto.Tezina,
            Pojas = dto.Pojas
        };
    }
}
