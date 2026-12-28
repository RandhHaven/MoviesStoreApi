namespace StoreMovie.Api.Domain.Enums;

public enum SubscriptionStatus
{
    Active = 1,

    /// <summary>
    /// No se renueva. El acceso sigue hasta el fin del período pagado: la vigencia la da la fecha.
    /// </summary>
    Canceled = 2
}

public enum PaymentStatus
{
    Approved = 1,
    Rejected = 2
}
