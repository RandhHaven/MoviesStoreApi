using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.UserApplication.Dto;

/// <summary>
/// Estado de una cuenta, tal como se valida en cada petición autenticada.
/// </summary>
public sealed record AccountStatusInfo(AccountStatus Status, AccountStatusReason? Reason)
{
    public bool IsActive => Status == AccountStatus.Active;
}
