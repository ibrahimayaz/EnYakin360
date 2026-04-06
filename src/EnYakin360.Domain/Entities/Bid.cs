using EnYakin360.Domain.Enums;

namespace EnYakin360.Domain.Entities;

public class Bid : BaseEntity<Guid>
{
    public Guid ListingId { get; set; }
    public Guid ProviderId { get; set; }
    public decimal Price { get; set; }
    public string? Note { get; set; }
    public BidStatus Status { get; set; } = BidStatus.Pending;
    public DateTime? RespondedAt { get; set; }

    public Listing Listing { get; set; } = null!;
    public ServiceProviderProfile Provider { get; set; } = null!;
}
