using EnYakin360.Application.Common.Interfaces;
using EnYakin360.SharedKernel.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.Application.ServiceProviders.Queries;

public record GetNearbyProvidersQuery(
    int? CategoryId, double Latitude, double Longitude, double RadiusKm = 50,
    string SortBy = "distance", int Page = 1, int PageSize = 20) : IRequest<PagedResult<ServiceProviderListDto>>;

public class GetNearbyProvidersQueryHandler : IRequestHandler<GetNearbyProvidersQuery, PagedResult<ServiceProviderListDto>>
{
    private readonly IGeoLocationService _geoService;
    private readonly IApplicationDbContext _db;

    public GetNearbyProvidersQueryHandler(IGeoLocationService geoService, IApplicationDbContext db)
    {
        _geoService = geoService;
        _db = db;
    }

    public async Task<PagedResult<ServiceProviderListDto>> Handle(GetNearbyProvidersQuery request, CancellationToken ct)
    {
        var geoKey = request.CategoryId.HasValue
            ? $"geo:providers:{request.CategoryId}"
            : "geo:providers:all";

        var nearbyResults = await _geoService.GetNearbyAsync(
            geoKey, request.Latitude, request.Longitude, request.RadiusKm, 100, ct);

        var providerIds = nearbyResults.Select(r => Guid.Parse(r.MemberId)).ToList();
        var distanceMap = nearbyResults.ToDictionary(r => Guid.Parse(r.MemberId), r => r.DistanceKm);

        var query = _db.ServiceProviderProfiles
            .AsNoTracking()
            .Include(p => p.Categories).ThenInclude(c => c.Category)
            .Include(p => p.Photos.Where(ph => ph.IsPrimary))
            .Include(p => p.Subscription).ThenInclude(s => s!.Plan)
            .Where(p => providerIds.Contains(p.Id) && p.Status == Domain.Enums.ProviderStatus.Active && p.IsAvailable);

        var providers = await query.ToListAsync(ct);

        var reviews = await _db.Reviews
            .AsNoTracking()
            .Where(r => providerIds.Contains(r.TargetUserId))
            .GroupBy(r => r.TargetUserId)
            .Select(g => new { ProviderId = g.Key, Avg = g.Average(r => r.Rating), Count = g.Count() })
            .ToListAsync(ct);

        var reviewMap = reviews.ToDictionary(r => r.ProviderId, r => (r.Avg, r.Count));

        var items = providers.Select(p =>
        {
            reviewMap.TryGetValue(p.UserId, out var review);
            distanceMap.TryGetValue(p.Id, out var dist);
            var isPhoneVisible = p.Subscription?.Plan?.IsPhoneNumberVisible ?? false;

            return new ServiceProviderListDto(
                p.Id, p.CompanyName, p.Status.ToString(), p.IsAvailable,
                p.CurrentLatitude, p.CurrentLongitude, dist,
                review.Avg, review.Count,
                p.Categories.Select(c => c.Category.Name),
                p.Photos.FirstOrDefault()?.FileUrl,
                isPhoneVisible, false);
        }).ToList();

        var sorted = request.SortBy switch
        {
            "rating" => items.OrderByDescending(i => i.AverageRating).ToList(),
            "featured" => items.OrderByDescending(i => i.IsFeatured).ThenBy(i => i.DistanceKm).ToList(),
            _ => items.OrderBy(i => i.DistanceKm).ToList()
        };

        var paged = sorted.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToList();
        return new PagedResult<ServiceProviderListDto>(paged, sorted.Count, request.Page, request.PageSize);
    }
}
