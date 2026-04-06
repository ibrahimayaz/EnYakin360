namespace EnYakin360.Application.Common.Interfaces;

public record GeoLocationResult(string MemberId, double Latitude, double Longitude, double? DistanceKm);

public interface IGeoLocationService
{
    Task AddLocationAsync(string key, string memberId, double latitude, double longitude, CancellationToken ct = default);
    Task RemoveLocationAsync(string key, string memberId, CancellationToken ct = default);
    Task<IReadOnlyList<GeoLocationResult>> GetNearbyAsync(string key, double latitude, double longitude, double radiusKm, int count = 20, CancellationToken ct = default);
}
