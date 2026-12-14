namespace Diplomski.Aplikacija.DTOs
{
    // Kategorije u koje takmicar sme da se prijavi na konkretnom turniru
    // (GET /turniri/{id}/dostupne-kategorije?takmicarId=...).
    public class DostupneKategorijeDto
    {
        // Pojedinacne kate: sve kata kategorije za uzrast takmicara cija klasa obuhvata
        // njegov pojas (ukljucujuci APS). Moze se izabrati vise.
        public List<KataOpcijaDto> Kate { get; set; } = new();

        // Pojedinacne borbe: "-" kategorije cija je granica >= tezine takmicara; "+" samo ako
        // nijedna "-" ne odgovara (ili ako tezina nije uneta — tada sve). Bira se tacno jedna.
        public List<BorbeOpcijaDto> Borbe { get; set; } = new();

        // Ekipne kate: ekipne kata kategorije uzrasta takmicara (u SKS konfiguraciji obicno jedna).
        public List<KataOpcijaDto> EkipnoKate { get; set; } = new();

        // Ekipne borbe: nemaju posebne kategorije — grupa je uzrast + pol (samo za prikaz, ne cuva se).
        public List<EkipneBorbeOpcijaDto> EkipnoBorbe { get; set; } = new();
    }

    public class EkipneBorbeOpcijaDto
    {
        public string Oznaka { get; set; } = null!;
        public string Naziv { get; set; } = null!;
    }

    public class KataOpcijaDto
    {
        public int Id { get; set; }
        public string Oznaka { get; set; } = null!;
        public string Naziv { get; set; } = null!;
        public bool Apsolutno { get; set; }
    }

    public class BorbeOpcijaDto
    {
        public int Id { get; set; }
        public string Oznaka { get; set; } = null!;
        public string Naziv { get; set; } = null!;
        // Kategorija koja odgovara tezini takmicara (unapred izabrana u formi).
        public bool Podrazumevana { get; set; }
    }
}
