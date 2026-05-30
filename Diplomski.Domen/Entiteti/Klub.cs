using Diplomski.Domen.Interfejsi;

namespace Diplomski.Domen.Entiteti
{
    public class Klub : IRevizija
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = null!;
        public string Grad { get; set; } = null!;
        public string Drzava { get; set; } = null!;
        public string Adresa { get; set; } = null!;
        public int PostanskiBroj { get; set; }
        public string Email { get; set; } = null!;
        public string BrojTelefona { get; set; } = null!;
        public string? Trener { get; set; }

        public DateTime KreiranoU { get; set; }
        public DateTime? AzuriranjeU { get; set; }

        public ICollection<Takmicar> Takmicari { get; set; } = new List<Takmicar>();
        public ICollection<Turnir>? OrganizovaniTurniri { get; set; }
    }
}
