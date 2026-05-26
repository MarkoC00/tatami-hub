using System.Collections.Generic;

namespace Diplomski.Domen.Entiteti
{
    // Entitet Klub - domen
    public class Klub
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = null!; // maksimalno 100
        public string Grad { get; set; } = null!; // maksimalno 50
        public string Drzava { get; set; } = null!; // maksimalno 50
        public string Adresa { get; set; } = null!; // maksimalno 100
        public int PostanskiBroj { get; set; } // maksimalno 20
        public string? Email { get; set; } // maksimalno 150, valid email format
        public string BrojTelefona { get; set; } = null!; // maksimalno 30
        public string? Trener { get; set; } // opcionalno, maksimalno 50

        // Navigaciona svojstva
        public ICollection<Takmicar> Takmicari { get; set; } = new List<Takmicar>();
        public ICollection<Turnir>? OrganizovaniTurniri { get; set; }
    }
}