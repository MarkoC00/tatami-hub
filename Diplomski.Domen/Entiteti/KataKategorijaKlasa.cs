namespace Diplomski.Domen.Entiteti
{
    // Veza kata kategorije sa klasom pojasa (jedna kategorija moze obuhvatiti vise klasa).
    public class KataKategorijaKlasa
    {
        public int Id { get; set; }
        public int KataKategorijaId { get; set; }
        public KataKategorija? KataKategorija { get; set; }
        public Klasa Klasa { get; set; }
    }
}
