using EnYakin360.Domain.Enums;

namespace EnYakin360.Domain.Entities;

public class ProviderViewStatistic : BaseEntity<Guid>
{
    public Guid ProviderId { get; set; }
    public DateTime ViewedAt { get; set; }
    public Guid? ViewerUserId { get; set; }
    public ViewSource Source { get; set; }
    public PlatformType Platform { get; set; }

    public ServiceProviderProfile Provider { get; set; } = null!;
}
