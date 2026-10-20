using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreMovie.Api.Domain.Entities.Configuration;

public class Sales
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; private set; }
    [Required]
    public string Code { get; set; }
    public string Description { get; set; }
    public DateTime DateInit { get; set; }
    public DateTime DateEnd { get; set; }
}