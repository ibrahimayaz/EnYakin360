using EnYakin360.Domain.Enums;
using EnYakin360.Domain.Interfaces;

namespace EnYakin360.Domain.Entities;

public class ServiceProviderProfile : BaseEntity<Guid>, ISoftDeletable
{
    public Guid UserId { get; set; }
    public string? CompanyName { get; set; }
    public string? Description { get; set; }
    public ProviderType ProviderType { get; set; }
    public ProviderStatus Status { get; set; } = ProviderStatus.PendingApproval;
    public TimeOnly? WorkingHoursStart { get; set; }
    public TimeOnly? WorkingHoursEnd { get; set; }
    public bool IsAvailable { get; set; }
    public double? CurrentLatitude { get; set; }
    public double? CurrentLongitude { get; set; }
    public DateTime? LocationUpdatedAt { get; set; }
    public string? SuspensionReason { get; set; }
    public DateTime? SuspendedAt { get; set; }
    public DateTime? ActivatedAt { get; set; }
    public DateTime? ArchivedAt { get; set; }
    public Guid? SubscriptionId { get; set; }
    public string? TaxNumber { get; set; }
    public string? VehiclePlate { get; set; }
    public string? VehicleInfo { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public Subscription? Subscription { get; set; }
    public ICollection<ServiceProviderDocument> Documents { get; set; } = new List<ServiceProviderDocument>();
    public ICollection<ServiceProviderPhoto> Photos { get; set; } = new List<ServiceProviderPhoto>();
    public ICollection<ServiceProviderServiceArea> ServiceAreas { get; set; } = new List<ServiceProviderServiceArea>();
    public ICollection<ServiceProviderCategory> Categories { get; set; } = new List<ServiceProviderCategory>();
    public ICollection<Listing> Listings { get; set; } = new List<Listing>();
    public ICollection<Bid> Bids { get; set; } = new List<Bid>();
    public ICollection<Review> ReceivedReviews { get; set; } = new List<Review>();
    public ICollection<ProviderViewStatistic> ViewStatistics { get; set; } = new List<ProviderViewStatistic>();
    public ICollection<ProviderCallStatistic> CallStatistics { get; set; } = new List<ProviderCallStatistic>();
}
