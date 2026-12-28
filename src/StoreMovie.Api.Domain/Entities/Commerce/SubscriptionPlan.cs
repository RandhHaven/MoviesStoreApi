namespace StoreMovie.Api.Domain.Entities.Commerce;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StoreMovie.Api.Domain.Common;
using StoreMovie.Api.Domain.Entities.Configuration;
using StoreMovie.Api.Domain.Enums;

/// <summary>
/// Plan de suscripción: precio por período, calidad máxima de video y cantidad de perfiles.
/// </summary>
public class SubscriptionPlan : AuditableEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; private set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }

    /// <summary>
    /// Moneda ISO 4217.
    /// </summary>
    public string Currency { get; set; } = "ARS";
    public int BillingPeriodMonths { get; set; }
    public MediaQuality MaxQuality { get; set; }
    public int MaxProfiles { get; set; }

    /// <summary>
    /// Une el plan con las líneas de promoción por categoría de producto.
    /// </summary>
    public Guid? ProductCategoryId { get; set; }
    public ProductCategory? ProductCategory { get; set; }

    /// <summary>
    /// Solo los planes activos admiten altas. Las suscripciones vigentes conservan el plan aunque se desactive.
    /// </summary>
    public bool Active { get; set; }
}
