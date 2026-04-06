using EnYakin360.Domain.Enums;
using EnYakin360.Domain.Interfaces;

namespace EnYakin360.Domain.Entities;

public class Listing : BaseEntity<Guid>, ISoftDeletable
{
    public ListingType ListingType { get; set; }
    public RequestType RequestType { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int CategoryId { get; set; }
    public ListingStatus Status { get; set; } = ListingStatus.Active;

    // Customer request fields
    public Guid? CustomerId { get; set; }
    public DateTime? BidDeadline { get; set; }
    public decimal? Budget { get; set; }

    // Capacity announcement fields
    public Guid? ProviderId { get; set; }

    // Location fields
    public int? FromCityId { get; set; }
    public int? FromDistrictId { get; set; }
    public double? FromLatitude { get; set; }
    public double? FromLongitude { get; set; }
    public int? ToCityId { get; set; }
    public int? ToDistrictId { get; set; }
    public double? ToLatitude { get; set; }
    public double? ToLongitude { get; set; }

    // Date/time
    public DateTime? PreferredDate { get; set; }
    public TimeOnly? PreferredTimeStart { get; set; }
    public TimeOnly? PreferredTimeEnd { get; set; }

    // Meta
    public bool IsFeatured { get; set; }
    public int ViewCount { get; set; }
    public DateTime? ExpiredAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    // Navigation
    public ApplicationUser? Customer { get; set; }
    public ServiceProviderProfile? Provider { get; set; }
    public ServiceCategory Category { get; set; } = null!;
    public ICollection<ListingPhoto> Photos { get; set; } = new List<ListingPhoto>();
    public ICollection<Bid> Bids { get; set; } = new List<Bid>();
}
