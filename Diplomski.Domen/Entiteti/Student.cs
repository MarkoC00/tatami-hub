namespace Diplomski.Domen.Entiteti
{
    // Entitet Student - ovo ide u domen: osnovne poslovne entitete bez zavisnosti na infrastrukturu
    public class Student
    {
        public int Id { get; set; }
        public string Ime { get; set; } = null!; // ime studenta
        public string Prezime { get; set; } = null!; // prezime studenta
        public string BrojIndeksa { get; set; } = null!; // jedinstveni broj indeksa
    }
}