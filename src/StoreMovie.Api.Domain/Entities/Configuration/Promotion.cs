namespace StoreMovie.Api.Domain.Entities.Configuration;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StoreMovie.Api.Domain.Common;
using StoreMovie.Api.Domain.Events;

public sealed class Promotion : AuditableEntity, IHasDomainEvent
{
    public Promotion()
    {
        PromotionsConfigure = new HashSet<PromotionConfigure>();
    }

    [Required]
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; private set; }
    public int Code { get; private set; }
    public string PromocionName { get; private set; }
    public ICollection<PromotionConfigure> PromotionsConfigure { get; set; }
    public DateTime? EffectiveDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    public bool Active { get; set; }
    public List<DomainEvent> DomainEvents { get; set; } = new List<DomainEvent>();

    public static Promotion Create(int code, string name, DateTime? effectiveDate, DateTime? endDate, bool active)
    {
        var promotion = new Promotion
        {
            Code = code,
            PromocionName = name,
            Active = active
        };
        promotion.SetValidity(effectiveDate, endDate);
        promotion.DomainEvents.Add(new PromotionCreatedEvent(promotion));

        return promotion;
    }

    public void SetValidity(DateTime? effectiveDate, DateTime? endDate)
    {
        if (effectiveDate.HasValue && endDate.HasValue && endDate < effectiveDate)
        {
            throw new ArgumentException("The end date cannot be earlier than the effective date.", nameof(endDate));
        }

        EffectiveDate = effectiveDate;
        EndDate = endDate;
    }
}