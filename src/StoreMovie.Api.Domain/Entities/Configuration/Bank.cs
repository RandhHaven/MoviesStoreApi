namespace StoreMovie.Api.Domain.Entities.Configuration;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Bank
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; private set; }
    [Required]
    public string Code { get; private set; }
    public string Description { get; set; }
    public Boolean Active { get; set; }
}