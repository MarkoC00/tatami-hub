using Diplomski.Aplikacija.DTOs;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Prezentacija.Mapiranje
{
    public class TurnirMapiranje : IMapiranje<Turnir, TurnirDto>
    {
        public TurnirDto UDto(Turnir turnir) => new TurnirDto
        {
            Id = turnir.Id,
            Naziv = turnir.Naziv,
            Opis = turnir.Opis,
            Grad = turnir.Grad,
            Drzava = turnir.Drzava,
            Adresa = turnir.Adresa,
            MestoOdrzavanja = turnir.MestoOdrzavanja,
            DatumPocetkaPrijave = turnir.DatumPocetkaPrijave,
            DatumZavrsetkaPrijave = turnir.DatumZavrsetkaPrijave,
            DatumOdrzavanja = turnir.DatumOdrzavanja,
            DuzinaTrajanja = turnir.DuzinaTrajanja,
            Organizator = turnir.Organizator,
            OrganizatorKlub = turnir.OrganizatorKlub,
            Email = turnir.Email,
            KontaktTelefon = turnir.KontaktTelefon,
            KontenzacijaPojedinacne = turnir.KontenzacijaPojedinacne,
            KontenzacijaEkipne = turnir.KontenzacijaEkipne,
            Valuta = turnir.Valuta,
            BrojPrijavljenih = turnir.PrijavljeniTakmicari?.Count ?? 0,
            Status = turnir.Status,
            PodnosilacKlubId = turnir.PodnosilacKlubId,
            SezonaId = turnir.SezonaId,
            TipTakmicenja = turnir.TipTakmicenja
        };

        public Turnir UEntitet(TurnirDto dto) => new Turnir
        {
            Id = dto.Id,
            Naziv = dto.Naziv,
            Opis = dto.Opis,
            Grad = dto.Grad,
            Drzava = dto.Drzava,
            Adresa = dto.Adresa,
            MestoOdrzavanja = dto.MestoOdrzavanja,
            DatumPocetkaPrijave = dto.DatumPocetkaPrijave,
            DatumZavrsetkaPrijave = dto.DatumZavrsetkaPrijave,
            DatumOdrzavanja = dto.DatumOdrzavanja,
            DuzinaTrajanja = dto.DuzinaTrajanja,
            Organizator = dto.Organizator,
            OrganizatorKlub = dto.OrganizatorKlub,
            Email = dto.Email,
            KontaktTelefon = dto.KontaktTelefon,
            KontenzacijaPojedinacne = dto.KontenzacijaPojedinacne,
            KontenzacijaEkipne = dto.KontenzacijaEkipne,
            Valuta = dto.Valuta,
            SezonaId = dto.SezonaId,
            TipTakmicenja = dto.TipTakmicenja
        };
    }
}
