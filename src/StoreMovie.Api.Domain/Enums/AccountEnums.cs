namespace StoreMovie.Api.Domain.Enums;

/// <summary>
/// Estado de una cuenta de usuario. Solo las cuentas activas pueden iniciar sesión y usar la API.
/// </summary>
public enum AccountStatus
{
    Active = 1,

    /// <summary>Suspensión reversible (por ejemplo, falta de pago).</summary>
    Blocked = 2,

    /// <summary>Baja administrativa de la cuenta.</summary>
    Disabled = 3
}

/// <summary>
/// Motivo por el que una cuenta deja de estar activa.
/// </summary>
public enum AccountStatusReason
{
    NonPayment = 1,
    TermsViolation = 2,
    Fraud = 3,
    Other = 99
}
