using EnYakin360.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnYakin360.Infrastructure.Persistence.Configurations;

public class ServiceProviderCategoryConfiguration : IEntityTypeConfiguration<ServiceProviderCategory>
{
    public void Configure(EntityTypeBuilder<ServiceProviderCategory> builder)
    {
        builder.HasKey(c => new { c.ProviderId, c.CategoryId });
        builder.HasOne(c => c.Provider).WithMany(p => p.Categories).HasForeignKey(c => c.ProviderId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(c => c.Category).WithMany(cat => cat.ProviderCategories).HasForeignKey(c => c.CategoryId).OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(c => !c.Provider.IsDeleted);
    }
}
