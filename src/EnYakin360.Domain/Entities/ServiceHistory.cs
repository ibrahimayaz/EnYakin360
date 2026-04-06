using EnYakin360.Domain.Enums;

namespace EnYakin360.Domain.Entities;

public class ServiceHistory : BaseEntity<Guid>
{
    public Guid CustomerId { get; set; }
    public Guid ProviderId { get; set; }
    public int CategoryId { get; set; }
    public InteractionType InteractionType { get; set; }
    public Guid? ListingId { get; set; }
    public Guid? BidId { get; set; }
    public Guid? DispatchId { get; set; }
    public ServiceHistoryStatus Status { get; set; } = ServiceHistoryStatus.InProgress;
    public DateTime ServiceDate { get; set; }
    public string? Notes { get; set; }
    public DateTime? CompletedAt { get; set; }

    public ApplicationUser Customer { get; set; } = null!;
    public ServiceProviderProfile Provider { get; set; } = null!;
    public ServiceCategory Category { get; set; } = null!;
    public Listing? Listing { get; set; }
    public Bid? Bid { get; set; }
    public CallCenterDispatch? Dispatch { get; set; }
    public Review? CustomerReview { get; set; }
    public Review? ProviderReview { get; set; }
}
