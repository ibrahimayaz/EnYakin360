using EnYakin360.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnYakin360.Infrastructure.Persistence.Configurations;

public class ServiceHistoryConfiguration : IEntityTypeConfiguration<ServiceHistory>
{
    public void Configure(EntityTypeBuilder<ServiceHistory> builder)
    {
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Notes).HasMaxLength(1000);

        builder.HasOne(h => h.Customer).WithMany().HasForeignKey(h => h.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(h => h.Provider).WithMany().HasForeignKey(h => h.ProviderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(h => h.Category).WithMany().HasForeignKey(h => h.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(h => h.Listing).WithMany().HasForeignKey(h => h.ListingId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(h => h.Bid).WithMany().HasForeignKey(h => h.BidId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(h => h.Dispatch).WithMany().HasForeignKey(h => h.DispatchId).OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(h => h.CustomerReview);
        builder.Ignore(h => h.ProviderReview);

        builder.HasQueryFilter(h => !h.Provider.IsDeleted);

        builder.HasIndex(h => h.Status);
        builder.HasIndex(h => h.ServiceDate);
    }
}
