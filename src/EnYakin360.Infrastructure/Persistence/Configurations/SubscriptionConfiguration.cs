using EnYakin360.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnYakin360.Infrastructure.Persistence.Configurations;

public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.PaidAmount).HasColumnType("decimal(18,2)");

        builder.HasOne(s => s.Plan).WithMany().HasForeignKey(s => s.PlanId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.DiscountCode).WithMany().HasForeignKey(s => s.DiscountCodeId).OnDelete(DeleteBehavior.SetNull);

        builder.HasQueryFilter(s => !s.Provider.IsDeleted);

        builder.HasIndex(s => s.Status);
        builder.HasIndex(s => s.EndDate);
    }
}
