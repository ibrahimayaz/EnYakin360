using EnYakin360.Domain.Enums;

namespace EnYakin360.Domain.Entities;

public class DiscountCode : BaseEntity<Guid>
{
    public string Code { get; set; } = null!;
    public DiscountType DiscountType { get; set; }
    public decimal DiscountValue { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidUntil { get; set; }
    public int MaxUsageCount { get; set; }
    public int CurrentUsageCount { get; set; }
    public string? ApplicablePlanIds { get; set; }
    public bool IsActive { get; set; } = true;
}
