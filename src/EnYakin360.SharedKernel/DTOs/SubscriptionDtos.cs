namespace EnYakin360.SharedKernel.DTOs;

public record SubscriptionPlanDto(int Id, string Name, string? Description,
    decimal MonthlyPrice, decimal YearlyPrice, int MonthlyListingQuota,
    bool IsPhoneNumberVisible, int FeaturedListingQuota, int PhotoUploadLimit,
    bool HasStatisticsAccess, bool HasCallCenterAccess, int SortOrder);

public record SubscriptionDto(Guid Id, int PlanId, string PlanName, string BillingPeriod,
    DateTime StartDate, DateTime EndDate, string Status,
    int UsedListingQuota, int RemainingListingQuota, int UsedFeaturedQuota,
    decimal PaidAmount, string? PaymentMethod);

public record PurchaseSubscriptionRequest(int PlanId, string BillingPeriod, string? DiscountCode, string? PaymentMethod, string? PaymentTransactionId);
public record ApplyDiscountRequest(string DiscountCode);
