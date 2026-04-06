using EnYakin360.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnYakin360.Infrastructure.Persistence.Configurations;

public class ProviderViewStatisticConfiguration : IEntityTypeConfiguration<ProviderViewStatistic>
{
    public void Configure(EntityTypeBuilder<ProviderViewStatistic> builder)
    {
        builder.HasKey(v => v.Id);
        builder.HasOne(v => v.Provider).WithMany(p => p.ViewStatistics).HasForeignKey(v => v.ProviderId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(v => !v.Provider.IsDeleted);

        builder.HasIndex(v => v.ViewedAt);
    }
}

public class ProviderCallStatisticConfiguration : IEntityTypeConfiguration<ProviderCallStatistic>
{
    public void Configure(EntityTypeBuilder<ProviderCallStatistic> builder)
    {
        builder.HasKey(c => c.Id);
        builder.HasOne(c => c.Provider).WithMany(p => p.CallStatistics).HasForeignKey(c => c.ProviderId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(c => !c.Provider.IsDeleted);

        builder.HasIndex(c => c.CalledAt);
    }
}
