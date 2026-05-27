namespace Diplomski.Domen.Entiteti
{
    // TipPrijave moved to separate file

    // Entitet Turnir
    public class Turnir
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = null!; // max 100
        public string? Opis { get; set; } // max 200
        public string Grad { get; set; } = null!; // max 50
        public string Drzava { get; set; } = null!; // max 50
        public string? Adresa { get; set; } // max 100
        public string MestoOdrzavanja { get; set; } = null!; // max 100
        public DateTime DatumPocetkaPrijave { get; set; }
        public DateTime DatumZavrsetkaPrijave { get; set; }
        public DateTime DatumOdrzavanja { get; set; }
        public int DuzinaTrajanja { get; set; } // min 1
        public string Organizator { get; set; } = null!; // max 50
        public string? OrganizatorKlub { get; set; } // max 100
        public string Email { get; set; } = null!; // max 50
        public string KontaktTelefon { get; set; } = null!; // max 30
        public int? Kontenzacija { get; set; }
        public TipPrijave TipPrijave { get; set; }
        // Configuration for draw grouping
        public int WeightBucketCount { get; set; } = 5; // number of dynamic weight buckets for borbe
        public string? AgeBracketsSpec { get; set; } // optional comma-separated upper age bounds, e.g. "12,16,18,21"

        // Prijavljeni takmicari uskladišteni kroz entitet TurnirTakmicar
        public ICollection<TurnirTakmicar>? PrijavljeniTakmicari { get; set; }
    }
}