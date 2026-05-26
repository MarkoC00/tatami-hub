using Diplomski.Aplikacija.DTOs;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Prezentacija.Mapiranje
{
    // Mapper za Klub
    public class KlubMapiranje : IMapper<Klub, KlubDto>
    {
        public KlubDto ToDto(Klub k) => new KlubDto
        {
            Id = k.Id,
            Naziv = k.Naziv,
            Grad = k.Grad,
            Drzava = k.Drzava,
            Adresa = k.Adresa,
            PostanskiBroj = k.PostanskiBroj,
            Email = k.Email,
            BrojTelefona = k.BrojTelefona,
            Trener = k.Trener
        };

        public Klub ToEntity(KlubDto d) => new Klub
        {
            Id = d.Id,
            Naziv = d.Naziv,
            Grad = d.Grad,
            Drzava = d.Drzava,
            Adresa = d.Adresa,
            PostanskiBroj = d.PostanskiBroj,
            Email = d.Email,
            BrojTelefona = d.BrojTelefona,
            Trener = d.Trener
        };
    }
}
