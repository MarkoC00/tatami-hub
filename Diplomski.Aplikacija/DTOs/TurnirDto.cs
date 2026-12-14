using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.DTOs
{
    public class TurnirDto
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = null!;
        public string? Opis { get; set; }
        public string Grad { get; set; } = null!;
        public string Drzava { get; set; } = null!;
        public string? Adresa { get; set; }
        public string MestoOdrzavanja { get; set; } = null!;
        public DateTime DatumPocetkaPrijave { get; set; }
        public DateTime DatumZavrsetkaPrijave { get; set; }
        public DateTime DatumOdrzavanja { get; set; }
        public int DuzinaTrajanja { get; set; }
        public string Organizator { get; set; } = null!;
        public string? OrganizatorKlub { get; set; }
        public string Email { get; set; } = null!;
        public string KontaktTelefon { get; set; } = null!;
        public int KotizacijaPojedinacneRsd { get; set; }
        public int KotizacijaEkipneRsd { get; set; }
        public int KotizacijaPojedinacneEur { get; set; }
        public int KotizacijaEkipneEur { get; set; }
        public int BrojPrijavljenih { get; set; }
        public StatusTurnira Status { get; set; }
        public int? PodnosilacKlubId { get; set; }
        public int? SezonaId { get; set; }
        public TipTakmicenja TipTakmicenja { get; set; }

        /// <summary>
        /// Da li za turnir postoji izvlačenje. Samo za čitanje: popunjava ga GET /turniri/{id};
        /// ostali odgovori vraćaju false, a pri čuvanju se ignoriše.
        /// </summary>
        public bool ImaZreb { get; set; }
    }
}