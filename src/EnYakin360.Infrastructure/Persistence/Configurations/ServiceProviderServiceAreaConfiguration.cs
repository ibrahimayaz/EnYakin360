using EnYakin360.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnYakin360.Infrastructure.Persistence.Configurations;

public class ServiceProviderServiceAreaConfiguration : IEntityTypeConfiguration<ServiceProviderServiceArea>
{
    public void Configure(EntityTypeBuilder<ServiceProviderServiceArea> builder)
    {
        builder.HasKey(a => new { a.ProviderId, a.CityId, a.DistrictId });
        builder.HasOne(a => a.Provider).WithMany(p => p.ServiceAreas).HasForeignKey(a => a.ProviderId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(a => a.City).WithMany().HasForeignKey(a => a.CityId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(a => a.District).WithMany().HasForeignKey(a => a.DistrictId).OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(a => !a.Provider.IsDeleted);
    }
}
