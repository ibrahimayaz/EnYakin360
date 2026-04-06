using EnYakin360.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnYakin360.Infrastructure.Persistence.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Comment).HasMaxLength(1000);

        builder.HasOne(r => r.ReviewerUser).WithMany().HasForeignKey(r => r.ReviewerUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(r => r.TargetUser).WithMany().HasForeignKey(r => r.TargetUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(r => r.ServiceHistory).WithMany().HasForeignKey(r => r.ServiceHistoryId).OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(r => !r.ServiceHistory.Provider.IsDeleted);

        builder.HasIndex(r => r.TargetUserId);
        builder.HasIndex(r => r.Rating);
    }
}
