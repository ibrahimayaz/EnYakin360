using EnYakin360.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnYakin360.Infrastructure.Persistence.Configurations;

public class ServiceProviderDocumentConfiguration : IEntityTypeConfiguration<ServiceProviderDocument>
{
    public void Configure(EntityTypeBuilder<ServiceProviderDocument> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.FileUrl).HasMaxLength(500).IsRequired();
        builder.Property(d => d.RejectionReason).HasMaxLength(500);

        builder.HasOne(d => d.Provider).WithMany(p => p.Documents).HasForeignKey(d => d.ProviderId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(d => d.DocumentType).WithMany(dt => dt.Documents).HasForeignKey(d => d.DocumentTypeId).OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(d => !d.Provider.IsDeleted);

        builder.HasIndex(d => d.Status);
        builder.HasIndex(d => d.ExpiryDate);
    }
}
