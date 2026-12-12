using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Common.Exceptions;

/// <summary>
/// La cuenta existe y las credenciales son correctas, pero no está activa (bloqueada o inhabilitada).
/// </summary>
public class AccountInactiveException : Exception
{
    public AccountInactiveException(AccountStatus status, AccountStatusReason? reason)
        : base($"The account is {status.ToString().ToLowerInvariant()}.")
    {
        Status = status;
        Reason = reason;
    }

    public AccountStatus Status { get; }

    public AccountStatusReason? Reason { get; }
}
