using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreMovie.Api.Domain.Entities.Configuration;

internal class Locality
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; private set; }
    public string Description { get; set; }
    public int CountryId { get; set; }
    public Country Country { get; set; }
    public int ProvinceId { get; set; }
}
