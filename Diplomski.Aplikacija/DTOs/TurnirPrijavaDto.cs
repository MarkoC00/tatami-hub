using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.DTOs
{
    public class TurnirPrijavaDto
    {
        public int TakmicarId { get; set; }
        public List<TipPrijave> TipoviPrijave { get; set; } = new();
    }
}
