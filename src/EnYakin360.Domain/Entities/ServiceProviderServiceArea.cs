namespace EnYakin360.Domain.Entities;

public class ServiceProviderServiceArea
{
    public Guid ProviderId { get; set; }
    public int CityId { get; set; }
    public int? DistrictId { get; set; }
    public DateTime CreatedAt { get; set; }

    public ServiceProviderProfile Provider { get; set; } = null!;
    public City City { get; set; } = null!;
    public District? District { get; set; }
}
