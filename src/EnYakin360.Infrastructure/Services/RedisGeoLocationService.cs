using EnYakin360.Application.Common.Interfaces;
using StackExchange.Redis;

namespace EnYakin360.Infrastructure.Services;

public class RedisGeoLocationService : IGeoLocationService
{
    private readonly IDatabase _database;

    public RedisGeoLocationService(IConnectionMultiplexer redis)
    {
        _database = redis.GetDatabase();
    }

    public async Task AddLocationAsync(string key, string memberId, double latitude, double longitude, CancellationToken ct)
    {
        await _database.GeoAddAsync(key, new GeoEntry(longitude, latitude, memberId));
    }

    public async Task RemoveLocationAsync(string key, string memberId, CancellationToken ct)
    {
        await _database.GeoRemoveAsync(key, memberId);
    }

    public async Task<IReadOnlyList<GeoLocationResult>> GetNearbyAsync(
        string key, double latitude, double longitude, double radiusKm, int count, CancellationToken ct)
    {
        var results = await _database.GeoRadiusAsync(
            key,
            longitude,
            latitude,
            radiusKm,
            GeoUnit.Kilometers,
            count,
            Order.Ascending,
            GeoRadiusOptions.WithDistance | GeoRadiusOptions.WithCoordinates);

        var list = new List<GeoLocationResult>();
        foreach (var result in results)
        {
            if (result.Member.HasValue && result.Distance.HasValue && result.Position.HasValue)
            {
                list.Add(new GeoLocationResult(
                    result.Member.ToString(),
                    result.Position.Value.Latitude,
                    result.Position.Value.Longitude,
                    result.Distance.Value));
            }
        }
        return list;
    }
}
