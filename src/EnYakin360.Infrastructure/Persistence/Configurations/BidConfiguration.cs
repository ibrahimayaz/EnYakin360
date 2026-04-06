using EnYakin360.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnYakin360.Infrastructure.Persistence.Configurations;

public class BidConfiguration : IEntityTypeConfiguration<Bid>
{
    public void Configure(EntityTypeBuilder<Bid> builder)
    {
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Price).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(b => b.Note).HasMaxLength(500);

        builder.HasOne(b => b.Provider).WithMany(p => p.Bids).HasForeignKey(b => b.ProviderId).OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(b => !b.Listing.IsDeleted);

        builder.HasIndex(b => b.Status);
        builder.HasIndex(b => new { b.ListingId, b.ProviderId }).IsUnique();
    }
}
