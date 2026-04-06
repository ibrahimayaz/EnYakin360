namespace EnYakin360.Domain.Entities;

public class SubscriptionPlan : BaseEntity<int>
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal MonthlyPrice { get; set; }
    public decimal YearlyPrice { get; set; }
    public int MonthlyListingQuota { get; set; }
    public bool IsPhoneNumberVisible { get; set; }
    public int FeaturedListingQuota { get; set; }
    public int PhotoUploadLimit { get; set; }
    public bool HasStatisticsAccess { get; set; }
    public bool HasCallCenterAccess { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }

    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
