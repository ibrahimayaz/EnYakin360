using EnYakin360.Application.Common.Interfaces;
using EnYakin360.SharedKernel.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.Application.Subscriptions.Queries;

public record GetPlansQuery : IRequest<IReadOnlyList<SubscriptionPlanDto>>;

public class GetPlansQueryHandler : IRequestHandler<GetPlansQuery, IReadOnlyList<SubscriptionPlanDto>>
{
    private readonly IApplicationDbContext _db;

    public GetPlansQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<SubscriptionPlanDto>> Handle(GetPlansQuery request, CancellationToken ct)
    {
        return await _db.SubscriptionPlans
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.SortOrder)
            .Select(p => new SubscriptionPlanDto(
                p.Id, p.Name, p.Description, p.MonthlyPrice, p.YearlyPrice,
                p.MonthlyListingQuota, p.IsPhoneNumberVisible, p.FeaturedListingQuota,
                p.PhotoUploadLimit, p.HasStatisticsAccess, p.HasCallCenterAccess, p.SortOrder))
            .ToListAsync(ct);
    }
}
