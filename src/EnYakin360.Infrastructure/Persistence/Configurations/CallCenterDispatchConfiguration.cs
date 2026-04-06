using EnYakin360.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnYakin360.Infrastructure.Persistence.Configurations;

public class CallCenterDispatchConfiguration : IEntityTypeConfiguration<CallCenterDispatch>
{
    public void Configure(EntityTypeBuilder<CallCenterDispatch> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.CustomerPhoneNumber).HasMaxLength(20).IsRequired();
        builder.Property(d => d.CustomerName).HasMaxLength(200);
        builder.Property(d => d.Notes).HasMaxLength(2000);

        builder.HasOne(d => d.OperatorUser).WithMany().HasForeignKey(d => d.OperatorUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(d => d.CustomerUser).WithMany().HasForeignKey(d => d.CustomerUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(d => d.AssignedProvider).WithMany().HasForeignKey(d => d.AssignedProviderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(d => d.Category).WithMany().HasForeignKey(d => d.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(d => d.City).WithMany().HasForeignKey(d => d.CityId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(d => d.District).WithMany().HasForeignKey(d => d.DistrictId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(d => d.Status);
    }
}
