namespace StoreMovie.Api.Application.Areas.PromotionApplication.Queries.GetByFilters;

using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto;

/// <summary>
/// Condiciones de promoción aplicables a una venta. Cada filtro es opcional; si se indica, una línea aplica
/// cuando tiene ese valor o no restringe esa dimensión (vacía = aplica a todos).
/// </summary>
public sealed class GetPromotionValidityBySaleQuery : IRequest<GetQueryPromotionSaleDto>
{
    /// <summary>Códigos de medio de pago separados por coma (ej. "VISA,MASTER").</summary>
    public string? PaymentMethods { get; set; }

    /// <summary>Códigos de banco separados por coma.</summary>
    public string? Banks { get; set; }

    /// <summary>Códigos de categoría de producto.</summary>
    public IList<string> CategoriesProducts { get; set; } = new List<string>();

    /// <summary>Fecha de la venta; hoy si no se indica.</summary>
    public DateTime? Date { get; set; }
}
