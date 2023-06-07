namespace StoreMovie.Api.Domain.Entities.Configuration;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Province
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; private set; }
    public int Code { get; set; } 
    public string Description { get; set; }
    public int CountryCode { get; set; }
    public Country Country { get; set; }
}
