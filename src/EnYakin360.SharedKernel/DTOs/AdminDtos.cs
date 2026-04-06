namespace EnYakin360.SharedKernel.DTOs;

public record DashboardDto(int TotalProviders, int PendingApprovals, int ActiveListings,
    int PendingComplaints, int ExpiringDocuments, int ExpiringSubscriptions);

public record CreateSubscriptionPlanRequest(string Name, string? Description, decimal MonthlyPrice, decimal YearlyPrice,
    int MonthlyListingQuota, bool IsPhoneNumberVisible, int FeaturedListingQuota,
    int PhotoUploadLimit, bool HasStatisticsAccess, bool HasCallCenterAccess, int SortOrder);

public record CreateDiscountCodeRequest(string Code, string DiscountType, decimal DiscountValue,
    DateTime ValidFrom, DateTime ValidUntil, int MaxUsageCount, string? ApplicablePlanIds);

public record CreateDocumentTypeRequest(string Name, string? Description, bool IsRequired, int SortOrder);
public record CreateCategoryRequest(string Name, string Slug, string? IconUrl, string? Description, bool IsEmergency, int SortOrder);

public record ApproveProviderRequest(Guid ProviderId);
public record RejectProviderRequest(Guid ProviderId, string Reason);
public record SuspendProviderRequest(Guid ProviderId, string Reason);
public record ApproveDocumentRequest(Guid DocumentId);
public record RejectDocumentRequest(Guid DocumentId, string Reason);

public record CreateDispatchRequest(string CustomerPhoneNumber, string? CustomerName, Guid? CustomerUserId,
    int CategoryId, int CityId, int? DistrictId, double? Latitude, double? Longitude, string? Notes);
public record AssignProviderToDispatchRequest(Guid ProviderId, int? EstimatedArrivalMinutes);
