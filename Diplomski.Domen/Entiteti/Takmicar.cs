using System;

namespace Diplomski.Domen.Entiteti
{
    // Entitet Takmicar
    public class Takmicar
    {
        public int Id { get; set; }
        public int KlubId { get; set; } // FK
        public Klub? Klub { get; set; }
        public string Ime { get; set; } = null!; // max 50
        public string Prezime { get; set; } = null!; // max 50
        public DateTime DatumRodjenja { get; set; } // <= today
        public Pol Pol { get; set; }
        public decimal Tezina { get; set; } // precision 2 decimals
        public Pojas Pojas { get; set; }
    }
}