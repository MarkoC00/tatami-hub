using Diplomski.Domen.Interfejsi;

namespace Diplomski.Domen.Entiteti
{
    public class Turnir : IRevizija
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
        public StatusTurnira Status { get; set; } = StatusTurnira.Aktivan;
        public int? PodnosilacKlubId { get; set; }

        public int? SezonaId { get; set; }
        public Sezona? Sezona { get; set; }
        public TipTakmicenja TipTakmicenja { get; set; } = TipTakmicenja.Prvenstvo;

        public bool Obrisan { get; set; } = false;
        public DateTime KreiranoU { get; set; }
        public DateTime? AzuriranjeU { get; set; }

        public ICollection<TurnirTakmicar>? PrijavljeniTakmicari { get; set; }
    }
}
