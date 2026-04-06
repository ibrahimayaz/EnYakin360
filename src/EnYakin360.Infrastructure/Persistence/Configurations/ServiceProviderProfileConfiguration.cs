using EnYakin360.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnYakin360.Infrastructure.Persistence.Configurations;

public class ServiceProviderProfileConfiguration : IEntityTypeConfiguration<ServiceProviderProfile>
{
    public void Configure(EntityTypeBuilder<ServiceProviderProfile> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.CompanyName).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(2000);
        builder.Property(p => p.TaxNumber).HasMaxLength(20);
        builder.Property(p => p.VehiclePlate).HasMaxLength(20);
        builder.Property(p => p.VehicleInfo).HasMaxLength(200);

        builder.HasOne(p => p.User)
            .WithOne()
            .HasForeignKey<ServiceProviderProfile>(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Subscription)
            .WithOne(s => s.Provider)
            .HasForeignKey<Subscription>(s => s.ProviderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(p => !p.IsDeleted);
        builder.HasIndex(p => p.Status);
        builder.HasIndex(p => p.IsAvailable);
        builder.HasIndex(p => new { p.CurrentLatitude, p.CurrentLongitude });
    }
}
