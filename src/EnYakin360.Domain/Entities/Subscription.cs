using EnYakin360.Domain.Enums;

namespace EnYakin360.Domain.Entities;

public class Subscription : BaseEntity<Guid>
{
    public Guid ProviderId { get; set; }
    public int PlanId { get; set; }
    public string PlanSnapshotJson { get; set; } = null!;
    public BillingPeriod BillingPeriod { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;
    public int UsedListingQuota { get; set; }
    public int UsedFeaturedQuota { get; set; }
    public Guid? DiscountCodeId { get; set; }
    public decimal PaidAmount { get; set; }
    public string? PaymentMethod { get; set; }
    public string? PaymentTransactionId { get; set; }
    public DateTime? RenewedAt { get; set; }

    public ServiceProviderProfile Provider { get; set; } = null!;
    public SubscriptionPlan Plan { get; set; } = null!;
    public DiscountCode? DiscountCode { get; set; }
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
