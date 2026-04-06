namespace EnYakin360.Domain.Entities;

public class ServiceCategory : BaseEntity<int>
{
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string? IconUrl { get; set; }
    public string? Description { get; set; }
    public bool IsEmergency { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }

    public ICollection<ServiceProviderCategory> ProviderCategories { get; set; } = new List<ServiceProviderCategory>();
    public ICollection<Listing> Listings { get; set; } = new List<Listing>();
}
