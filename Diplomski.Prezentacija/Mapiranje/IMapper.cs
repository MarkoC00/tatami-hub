namespace Diplomski.Prezentacija.Mapiranje
{
    // Generic mapper interface for entity <-> DTO
    public interface IMapper<TEntity, TDto>
    {
        TDto ToDto(TEntity entity);
        TEntity ToEntity(TDto dto);
    }
}
