namespace EnYakin360.SharedKernel.DTOs;

public record ServiceProviderDto(
    Guid Id, string? CompanyName, string? Description, string ProviderType, string Status,
    bool IsAvailable, double? CurrentLatitude, double? CurrentLongitude,
    string? WorkingHours, double? AverageRating, int ReviewCount,
    IEnumerable<string> Categories, IEnumerable<ServiceAreaDto> ServiceAreas,
    IEnumerable<ProviderPhotoDto> Photos, string? PhoneNumber, bool IsPhoneVisible);

public record ServiceProviderListDto(
    Guid Id, string? CompanyName, string Status, bool IsAvailable,
    double? CurrentLatitude, double? CurrentLongitude, double? DistanceKm,
    double? AverageRating, int ReviewCount, IEnumerable<string> Categories,
    string? PrimaryPhotoUrl, bool IsPhoneVisible, bool IsFeatured);

public record ServiceAreaDto(int CityId, string CityName, int? DistrictId, string? DistrictName);
public record ProviderPhotoDto(Guid Id, string FileUrl, int SortOrder, bool IsPrimary);

public record CreateProviderRequest(
    string? CompanyName, string? Description, string ProviderType,
    TimeOnly? WorkingHoursStart, TimeOnly? WorkingHoursEnd,
    IEnumerable<int> CategoryIds, IEnumerable<CreateServiceAreaRequest> ServiceAreas);

public record CreateServiceAreaRequest(int CityId, int? DistrictId);
public record UpdateProviderRequest(string? CompanyName, string? Description, TimeOnly? WorkingHoursStart, TimeOnly? WorkingHoursEnd);
public record UpdateLocationRequest(double Latitude, double Longitude);
public record UpdateAvailabilityRequest(bool IsAvailable);
