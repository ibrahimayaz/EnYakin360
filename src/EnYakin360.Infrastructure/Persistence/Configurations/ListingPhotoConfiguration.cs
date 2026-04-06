using EnYakin360.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnYakin360.Infrastructure.Persistence.Configurations;

public class ListingPhotoConfiguration : IEntityTypeConfiguration<ListingPhoto>
{
    public void Configure(EntityTypeBuilder<ListingPhoto> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.FileUrl).HasMaxLength(500).IsRequired();
        builder.Property(p => p.FileName).HasMaxLength(200).IsRequired();

        builder.HasQueryFilter(p => !p.Listing.IsDeleted);
    }
}
