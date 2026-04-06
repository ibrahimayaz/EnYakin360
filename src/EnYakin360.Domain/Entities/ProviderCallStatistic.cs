using EnYakin360.Domain.Enums;

namespace EnYakin360.Domain.Entities;

public class ProviderCallStatistic : BaseEntity<Guid>
{
    public Guid ProviderId { get; set; }
    public DateTime CalledAt { get; set; }
    public Guid? CallerUserId { get; set; }
    public CallType CallType { get; set; }
    public PlatformType Platform { get; set; }

    public ServiceProviderProfile Provider { get; set; } = null!;
}
