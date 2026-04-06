using EnYakin360.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<CustomerProfile> CustomerProfiles { get; }
    DbSet<ServiceProviderProfile> ServiceProviderProfiles { get; }
    DbSet<ServiceProviderDocument> ServiceProviderDocuments { get; }
    DbSet<ServiceProviderPhoto> ServiceProviderPhotos { get; }
    DbSet<ServiceProviderCategory> ServiceProviderCategories { get; }
    DbSet<ServiceProviderServiceArea> ServiceProviderServiceAreas { get; }
    DbSet<ServiceCategory> ServiceCategories { get; }
    DbSet<DocumentType> DocumentTypes { get; }
    DbSet<City> Cities { get; }
    DbSet<District> Districts { get; }
    DbSet<Listing> Listings { get; }
    DbSet<ListingPhoto> ListingPhotos { get; }
    DbSet<Bid> Bids { get; }
    DbSet<SubscriptionPlan> SubscriptionPlans { get; }
    DbSet<Subscription> Subscriptions { get; }
    DbSet<DiscountCode> DiscountCodes { get; }
    DbSet<Invoice> Invoices { get; }
    DbSet<Review> Reviews { get; }
    DbSet<Complaint> Complaints { get; }
    DbSet<ComplaintAttachment> ComplaintAttachments { get; }
    DbSet<ServiceHistory> ServiceHistories { get; }
    DbSet<Notification> Notifications { get; }
    DbSet<CallCenterDispatch> CallCenterDispatches { get; }
    DbSet<ProviderViewStatistic> ProviderViewStatistics { get; }
    DbSet<ProviderCallStatistic> ProviderCallStatistics { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
