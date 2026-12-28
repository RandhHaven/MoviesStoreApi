namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Dto;

/// <summary>
/// Promedio de las valoraciones de un contenido, redondeado a un decimal. Null si todavía no tiene valoraciones.
/// </summary>
public sealed class RatingSummaryDto
{
    public Guid ContentId { get; set; }
    public decimal? AverageScore { get; set; }
    public int RatingCount { get; set; }
}
