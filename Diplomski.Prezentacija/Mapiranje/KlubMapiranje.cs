using Diplomski.Aplikacija.DTOs;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Prezentacija.Mapiranje
{
    public class KlubMapiranje : IMapiranje<Klub, KlubDto>
    {
        public KlubDto UDto(Klub klub) => new KlubDto
        {
            Id = klub.Id,
            Naziv = klub.Naziv,
            Grad = klub.Grad,
            Drzava = klub.Drzava,
            Adresa = klub.Adresa,
            PostanskiBroj = klub.PostanskiBroj,
            Email = klub.Email,
            BrojTelefona = klub.BrojTelefona,
            Trener = klub.Trener
        };

        public Klub UEntitet(KlubDto dto) => new Klub
        {
            Id = dto.Id,
            Naziv = dto.Naziv,
            Grad = dto.Grad,
            Drzava = dto.Drzava,
            Adresa = dto.Adresa,
            PostanskiBroj = dto.PostanskiBroj,
            Email = dto.Email,
            BrojTelefona = dto.BrojTelefona,
            Trener = dto.Trener
        };
    }
}
