namespace StoreMovie.Api.Domain.Entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StoreMovie.Api.Domain.Common;
using StoreMovie.Api.Domain.Entities.Configuration;

public class PromotionConfigure : AuditableEntity
{
    [Required]
    [Key]
    public Guid Id { get; private set; }

    public String Code { get; private set; }

    public Guid PromotionCode { get; private set; }

    [ForeignKey(nameof(PromotionCode))]
    public virtual Promotion Promotion { get; set; }

    // Medio de pago, banco y categoría son opcionales: una línea sin valor aplica a todos.
    public Guid? MeansPaymentId { get; set; }

    public MethodPayment? MeansPayment { get; set; }

    public Guid? BankId { get; set; }

    public Bank? Bank { get; set; }

    public Guid? ProductCategoryId { get; set; }

    public ProductCategory? ProductCategory { get; set; }

    public Int32? DuesQuanty { get; private set; }

    public Decimal? ValorInteresCuotas { get; private set; }

    public Decimal? PorcentajeDeDescuento { get; private set; }

    public DateTime? InitDate { get; private set; }

    public DateTime? EndDate { get; private set; }

    public Boolean Active { get; set; }

    public DateTime CreatedDate { get; private set; }

    public DateTime? ModifyDate { get; private set; }

}