namespace StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;

public sealed class GenericObjectDto<T>
{
    public IList<T> List { get; set; } = new List<T>();
}
