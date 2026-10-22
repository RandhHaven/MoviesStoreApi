using MediatR;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Dto;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Queries.GetAllPagination;

/// <summary>
/// Navegación del catálogo (películas y series) con filtros opcionales.
/// </summary>
public sealed class GetContentWithPagination : IRequest<PaginatedList<ContentSummaryDto>>
{
    public string? Search { get; set; }
    public ContentType? ContentType { get; set; }
    public Guid? GenreId { get; set; }
    public bool? Published { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
