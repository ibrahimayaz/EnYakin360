using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Enums;
using EnYakin360.SharedKernel.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.Application.Admin.Queries;

public record GetDashboardQuery : IRequest<DashboardDto>;

public class GetDashboardQueryHandler : IRequestHandler<GetDashboardQuery, DashboardDto>
{
    private readonly IApplicationDbContext _db;

    public GetDashboardQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<DashboardDto> Handle(GetDashboardQuery request, CancellationToken ct)
    {
        var totalProviders = await _db.ServiceProviderProfiles.CountAsync(ct);
        var pendingApprovals = await _db.ServiceProviderProfiles.CountAsync(p => p.Status == ProviderStatus.PendingApproval, ct);
        var activeListings = await _db.Listings.CountAsync(l => l.Status == ListingStatus.Active, ct);
        var pendingComplaints = await _db.Complaints.CountAsync(c => c.Status == ComplaintStatus.Pending, ct);
        var expiringDocuments = await _db.ServiceProviderDocuments.CountAsync(d =>
            d.Status == DocumentStatus.Approved && d.ExpiryDate.HasValue && d.ExpiryDate < DateTime.UtcNow.AddDays(30), ct);
        var expiringSubscriptions = await _db.Subscriptions.CountAsync(s =>
            s.Status == SubscriptionStatus.Active && s.EndDate < DateTime.UtcNow.AddDays(7), ct);

        return new DashboardDto(totalProviders, pendingApprovals, activeListings,
            pendingComplaints, expiringDocuments, expiringSubscriptions);
    }
}
