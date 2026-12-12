using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.UserApplication.Dto;

/// <summary>
/// Cuenta de Identity (AspNetUsers) con sus roles y su estado.
/// </summary>
public sealed class AccountDto
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public IList<string> Roles { get; set; } = new List<string>();
    public AccountStatus Status { get; set; }
    public AccountStatusReason? StatusReason { get; set; }
    public string? StatusNote { get; set; }
    public DateTime? StatusChangedAt { get; set; }
    public string? StatusChangedBy { get; set; }
}
