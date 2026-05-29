using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.DTOs
{
    // Ekipni zreb se generise non-persistentno (Zreb/MecZrebanja su keyovani na TakmicarId).
    // Persistencija ekipne grupne faze i bracketa je u domenu Phase C (deferred) — sada
    // vracamo random bracket DTO na zahtev radi prikaza i validacije pravila grupisanja.
    public class EkipniZrebDto
    {
        public int TurnirId { get; set; }
        public DateTime Generisano { get; set; }
        public List<EkipnaKategorijaDto> Kategorije { get; set; } = new();
    }

    public class EkipnaKategorijaDto
    {
        public string Naziv { get; set; } = null!;
        public TipPrijave TipPrijave { get; set; }
        public Pol Pol { get; set; }
        public int UzrasnaKategorijaId { get; set; }
        public List<EkipaUZrebuDto> Ekipe { get; set; } = new();
        public List<EkipniMecDto> Mecevi { get; set; } = new();
    }

    public class EkipaUZrebuDto
    {
        public int EkipaId { get; set; }
        public string Naziv { get; set; } = null!;
        public int KlubId { get; set; }
        public string? KlubNaziv { get; set; }
        public int Pozicija { get; set; }
    }

    public class EkipniMecDto
    {
        public int? Noga { get; set; }
        public int Runda { get; set; }
        public int BrojMecaURundi { get; set; }
        public int? Ekipa1Id { get; set; }
        public string? Ekipa1Naziv { get; set; }
        public bool Ekipa1JeBye { get; set; }
        public int? Ekipa2Id { get; set; }
        public string? Ekipa2Naziv { get; set; }
        public bool Ekipa2JeBye { get; set; }
        public bool JeTreceMesto { get; set; }
        public bool JeFinale { get; set; }
    }
}
