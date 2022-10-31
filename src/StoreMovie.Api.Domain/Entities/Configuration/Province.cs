namespace StoreMovie.Api.Domain.Entities.Configuration;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

internal class Province
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; private set; }
    public string Descripcion { get; set; }
    public int CountryId { get; set; }
    public Country Country { get; set; }
}
