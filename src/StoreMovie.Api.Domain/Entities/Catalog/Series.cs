namespace StoreMovie.Api.Domain.Entities.Catalog;

public class Series : Content
{
    public int? EndYear { get; set; }
    public bool Ongoing { get; set; }
    public ICollection<Season> Seasons { get; set; } = new HashSet<Season>();
}
