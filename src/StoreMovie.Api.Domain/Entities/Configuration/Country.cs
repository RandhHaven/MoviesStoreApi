namespace StoreMovie.Api.Domain.Entities.Configuration;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Country
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; private set; }
    public int Code { get; private set; }
    public string Description { get; set; }
    public ICollection<Province> Provinces { get; set; }
}