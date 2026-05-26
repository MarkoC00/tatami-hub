using Diplomski.Aplikacija.DTOs;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Prezentacija.Mapiranje
{
    // Mapper za Turnir
    public class TurnirMapiranje : IMapper<Turnir, TurnirDto>
    {
        public TurnirDto ToDto(Turnir t) => new TurnirDto
        {
            Id = t.Id,
            Naziv = t.Naziv,
            Opis = t.Opis,
            Grad = t.Grad,
            Drzava = t.Drzava,
            Adresa = t.Adresa,
            MestoOdrzavanja = t.MestoOdrzavanja,
            DatumPocetkaPrijave = t.DatumPocetkaPrijave,
            DatumZavrsetkaPrijave = t.DatumZavrsetkaPrijave,
            DatumOdrzavanja = t.DatumOdrzavanja,
            DuzinaTrajanja = t.DuzinaTrajanja,
            Organizator = t.Organizator,
            OrganizatorKlub = t.OrganizatorKlub,
            Email = t.Email,
            KontaktTelefon = t.KontaktTelefon,
            Kontenzacija = t.Kontenzacija,
            TipPrijave = t.TipPrijave
        };

        public Turnir ToEntity(TurnirDto d) => new Turnir
        {
            Id = d.Id,
            Naziv = d.Naziv,
            Opis = d.Opis,
            Grad = d.Grad,
            Drzava = d.Drzava,
            Adresa = d.Adresa,
            MestoOdrzavanja = d.MestoOdrzavanja,
            DatumPocetkaPrijave = d.DatumPocetkaPrijave,
            DatumZavrsetkaPrijave = d.DatumZavrsetkaPrijave,
            DatumOdrzavanja = d.DatumOdrzavanja,
            DuzinaTrajanja = d.DuzinaTrajanja,
            Organizator = d.Organizator,
            OrganizatorKlub = d.OrganizatorKlub,
            Email = d.Email,
            KontaktTelefon = d.KontaktTelefon,
            Kontenzacija = d.Kontenzacija,
            TipPrijave = d.TipPrijave
        };
    }
}
