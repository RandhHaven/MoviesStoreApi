using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreMovie.Api.Domain.Entities.Configuration;

public class Locality
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; private set; }
    public int Code { get; private set; }
    public string Description { get; set; }
    public int CountryCode { get; set; }
    public Country Country { get; set; }
    public int ProvinceCode { get; set; }
}
