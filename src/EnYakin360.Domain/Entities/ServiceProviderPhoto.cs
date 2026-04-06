namespace EnYakin360.Domain.Entities;

public class ServiceProviderPhoto : BaseEntity<Guid>
{
    public Guid ProviderId { get; set; }
    public string FileUrl { get; set; } = null!;
    public string FileName { get; set; } = null!;
    public int SortOrder { get; set; }
    public bool IsPrimary { get; set; }

    public ServiceProviderProfile Provider { get; set; } = null!;
}
