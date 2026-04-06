using EnYakin360.Domain.Enums;

namespace EnYakin360.Domain.Entities;

public class CallCenterDispatch : BaseEntity<Guid>
{
    public Guid OperatorUserId { get; set; }
    public string CustomerPhoneNumber { get; set; } = null!;
    public string? CustomerName { get; set; }
    public Guid? CustomerUserId { get; set; }
    public int CategoryId { get; set; }
    public int CityId { get; set; }
    public int? DistrictId { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public Guid? AssignedProviderId { get; set; }
    public DispatchStatus Status { get; set; } = DispatchStatus.Pending;
    public int? EstimatedArrivalMinutes { get; set; }
    public string? Notes { get; set; }
    public DateTime? AssignedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public ApplicationUser OperatorUser { get; set; } = null!;
    public ApplicationUser? CustomerUser { get; set; }
    public ServiceCategory Category { get; set; } = null!;
    public City City { get; set; } = null!;
    public District? District { get; set; }
    public ServiceProviderProfile? AssignedProvider { get; set; }
}
