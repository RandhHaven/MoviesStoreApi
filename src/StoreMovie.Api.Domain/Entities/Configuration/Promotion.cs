namespace StoreMovie.Api.Domain.Entities.Configuration;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StoreMovie.Api.Domain.Common;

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
}