namespace EnYakin360.Domain.Entities;

public class ServiceProviderCategory
{
    public Guid ProviderId { get; set; }
    public int CategoryId { get; set; }
    public DateTime CreatedAt { get; set; }

    public ServiceProviderProfile Provider { get; set; } = null!;
    public ServiceCategory Category { get; set; } = null!;
}
