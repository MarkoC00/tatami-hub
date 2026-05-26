using Diplomski.Aplikacija.DTOs;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Prezentacija.Mapiranje
{
    // Mapper za Takmicar
    public class TakmicarMapiranje : IMapper<Takmicar, TakmicarDto>
    {
        public TakmicarDto ToDto(Takmicar t) => new TakmicarDto
        {
            Id = t.Id,
            KlubId = t.KlubId,
            Ime = t.Ime,
            Prezime = t.Prezime,
            DatumRodjenja = t.DatumRodjenja,
            Pol = t.Pol,
            Tezina = t.Tezina,
            Pojas = t.Pojas
        };

        public Takmicar ToEntity(TakmicarDto d) => new Takmicar
        {
            Id = d.Id,
            KlubId = d.KlubId,
            Ime = d.Ime,
            Prezime = d.Prezime,
            DatumRodjenja = d.DatumRodjenja,
            Pol = d.Pol,
            Tezina = d.Tezina,
            Pojas = d.Pojas
        };
    }
}
