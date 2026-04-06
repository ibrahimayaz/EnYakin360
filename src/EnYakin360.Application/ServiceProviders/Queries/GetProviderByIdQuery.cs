using EnYakin360.Application.Common.Interfaces;
using EnYakin360.SharedKernel.DTOs;
using EnYakin360.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.Application.ServiceProviders.Queries;

public record GetProviderByIdQuery(Guid Id) : IRequest<ServiceProviderDto>;

public class GetProviderByIdQueryHandler : IRequestHandler<GetProviderByIdQuery, ServiceProviderDto>
{
    private readonly IApplicationDbContext _db;

    public GetProviderByIdQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<ServiceProviderDto> Handle(GetProviderByIdQuery request, CancellationToken ct)
    {
        var provider = await _db.ServiceProviderProfiles
            .AsNoTracking()
            .Include(p => p.Categories).ThenInclude(c => c.Category)
            .Include(p => p.ServiceAreas).ThenInclude(a => a.City)
            .Include(p => p.ServiceAreas).ThenInclude(a => a.District)
            .Include(p => p.Photos.OrderBy(ph => ph.SortOrder))
            .Include(p => p.User)
            .Include(p => p.Subscription).ThenInclude(s => s!.Plan)
            .FirstOrDefaultAsync(p => p.Id == request.Id, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.ServiceProviderProfile), request.Id);

        var reviewStats = await _db.Reviews
            .AsNoTracking()
            .Where(r => r.TargetUserId == provider.UserId)
            .GroupBy(r => 1)
            .Select(g => new { Avg = g.Average(r => r.Rating), Count = g.Count() })
            .FirstOrDefaultAsync(ct);

        var isPhoneVisible = provider.Subscription?.Plan?.IsPhoneNumberVisible ?? false;
        var workingHours = provider.WorkingHoursStart.HasValue && provider.WorkingHoursEnd.HasValue
            ? $"{provider.WorkingHoursStart:HH:mm} - {provider.WorkingHoursEnd:HH:mm}" : null;

        return new ServiceProviderDto(
            provider.Id, provider.CompanyName, provider.Description,
            provider.ProviderType.ToString(), provider.Status.ToString(),
            provider.IsAvailable, provider.CurrentLatitude, provider.CurrentLongitude,
            workingHours, reviewStats?.Avg, reviewStats?.Count ?? 0,
            provider.Categories.Select(c => c.Category.Name),
            provider.ServiceAreas.Select(a => new ServiceAreaDto(a.CityId, a.City.Name, a.DistrictId, a.District?.Name)),
            provider.Photos.Select(p => new ProviderPhotoDto(p.Id, p.FileUrl, p.SortOrder, p.IsPrimary)),
            isPhoneVisible ? provider.User.PhoneNumber : null,
            isPhoneVisible);
    }
}
