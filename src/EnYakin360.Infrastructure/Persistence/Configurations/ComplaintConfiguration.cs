using EnYakin360.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnYakin360.Infrastructure.Persistence.Configurations;

public class ComplaintConfiguration : IEntityTypeConfiguration<Complaint>
{
    public void Configure(EntityTypeBuilder<Complaint> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Subject).HasMaxLength(200).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(2000).IsRequired();
        builder.Property(c => c.Resolution).HasMaxLength(2000);

        builder.HasOne(c => c.ComplainantUser).WithMany().HasForeignKey(c => c.ComplainantUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(c => c.TargetProvider).WithMany().HasForeignKey(c => c.TargetProviderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(c => c.ResolvedByUser).WithMany().HasForeignKey(c => c.ResolvedByUserId).OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Attachments).WithOne(a => a.Complaint).HasForeignKey(a => a.ComplaintId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(c => !c.TargetProvider.IsDeleted);

        builder.HasIndex(c => c.Status);
    }
}
