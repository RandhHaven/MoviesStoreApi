using MediatR;
using StoreMovie.Api.Application.Areas.UserApplication.Dto;
using StoreMovie.Api.Application.Common.Security;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.UserApplication.Commands.UpdateAccountStatus;

/// <summary>
/// Bloquea, inhabilita o reactiva una cuenta de consumidor.
/// </summary>
[Authorize(Roles = Roles.Administrator)]
public sealed class UpdateAccountStatusCommand : IRequest<AccountDto>
{
    public string Id { get; set; } = string.Empty;
    public AccountStatus Status { get; set; }

    /// <summary>Obligatorio si el estado no es Active; se ignora al reactivar.</summary>
    public AccountStatusReason? Reason { get; set; }

    public string? Note { get; set; }
}
