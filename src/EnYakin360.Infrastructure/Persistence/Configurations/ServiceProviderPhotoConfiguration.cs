using EnYakin360.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnYakin360.Infrastructure.Persistence.Configurations;

public class ServiceProviderPhotoConfiguration : IEntityTypeConfiguration<ServiceProviderPhoto>
{
    public void Configure(EntityTypeBuilder<ServiceProviderPhoto> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.FileUrl).HasMaxLength(500).IsRequired();

        builder.HasOne(p => p.Provider).WithMany(pr => pr.Photos).HasForeignKey(p => p.ProviderId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(p => !p.Provider.IsDeleted);
    }
}
