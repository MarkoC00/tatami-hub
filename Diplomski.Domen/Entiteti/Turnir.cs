namespace Diplomski.Domen.Entiteti
{
    public class Turnir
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
        public int KontenzacijaPojedinacne { get; set; }
        public int KontenzacijaEkipne { get; set; }
        public Valuta Valuta { get; set; } = Valuta.EUR;
        public StatusTurnira Status { get; set; } = StatusTurnira.Aktivan;
        public int? PodnosilacKlubId { get; set; }

        // Sezona ciji se kategorijski sistem koristi pri zrebanju.
        public int? SezonaId { get; set; }
        public Sezona? Sezona { get; set; }
        // Odredjuje koju tabelu kategorija (prvenstvo/kup/pozivni) zreb koristi.
        public TipTakmicenja TipTakmicenja { get; set; } = TipTakmicenja.Prvenstvo;

        public ICollection<TurnirTakmicar>? PrijavljeniTakmicari { get; set; }
    }
}
