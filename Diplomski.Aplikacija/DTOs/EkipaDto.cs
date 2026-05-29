using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.DTOs
{
    public class EkipaDto
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = null!;
        public int KlubId { get; set; }
        public string? KlubNaziv { get; set; }
        public int TurnirId { get; set; }
        public TipPrijave TipPrijave { get; set; }
        public Pol Pol { get; set; }
        public int UzrasnaKategorijaId { get; set; }
        public string? UzrasnaKategorijaNaziv { get; set; }
        public List<EkipaClanDto> Clanovi { get; set; } = new();
    }

    public class EkipaClanDto
    {
        public int TakmicarId { get; set; }
        public string Ime { get; set; } = null!;
        public string Prezime { get; set; } = null!;
        public Pol Pol { get; set; }
    }

    public class EkipaKreiranjeDto
    {
        public string Naziv { get; set; } = null!;
        public int UzrasnaKategorijaId { get; set; }
        // Kumite: admin/klub eksplicitno bira pol. Kata: server izvodi po vecini, vrednost se ignorise.
        public Pol? Pol { get; set; }
        public List<int> TakmicarIds { get; set; } = new();
    }
}
