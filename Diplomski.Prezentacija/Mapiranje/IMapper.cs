namespace Diplomski.Prezentacija.Mapiranje
{
    public interface IMapiranje<TEntitet, TDto>
    {
        TDto UDto(TEntitet entitet);
        TEntitet UEntitet(TDto dto);
    }
}
