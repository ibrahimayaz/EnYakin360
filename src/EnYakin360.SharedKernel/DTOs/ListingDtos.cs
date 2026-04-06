namespace EnYakin360.SharedKernel.DTOs;

public record ListingDto(
    Guid Id, string ListingType, string RequestType, string Title, string Description,
    int CategoryId, string CategoryName, string Status,
    Guid? CustomerId, string? CustomerName, Guid? ProviderId, string? ProviderName,
    DateTime? BidDeadline, decimal? Budget,
    int? FromCityId, string? FromCityName, int? FromDistrictId, string? FromDistrictName,
    int? ToCityId, string? ToCityName, int? ToDistrictId, string? ToDistrictName,
    DateTime? PreferredDate, TimeOnly? PreferredTimeStart, TimeOnly? PreferredTimeEnd,
    bool IsFeatured, int ViewCount, int BidCount,
    IEnumerable<ListingPhotoDto> Photos, DateTime CreatedAt);

public record ListingPhotoDto(Guid Id, string FileUrl, int SortOrder);

public record CreateCustomerRequestCommand(
    string Title, string Description, int CategoryId, string RequestType,
    int? FromCityId, int? FromDistrictId, double? FromLatitude, double? FromLongitude,
    int? ToCityId, int? ToDistrictId, double? ToLatitude, double? ToLongitude,
    DateTime? PreferredDate, TimeOnly? PreferredTimeStart, TimeOnly? PreferredTimeEnd,
    decimal? Budget, DateTime? BidDeadline);

public record CreateCapacityCommand(
    string Title, string Description, int CategoryId,
    int? FromCityId, int? FromDistrictId, int? ToCityId, int? ToDistrictId,
    DateTime? PreferredDate, TimeOnly? PreferredTimeStart, TimeOnly? PreferredTimeEnd);
