using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Catalog;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Dto;

public sealed class ContentCreditDto : IMapFrom<ContentCredit>
{
    public Guid Id { get; set; }
    public Guid PersonId { get; set; }
    public string PersonFullName { get; set; } = string.Empty;
    public string? PersonPhotoUrl { get; set; }
    public CreditRole Role { get; set; }
    public string? CharacterName { get; set; }
    public int Order { get; set; }
}
