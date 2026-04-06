using EnYakin360.Domain.Enums;

namespace EnYakin360.Domain.Entities;

public class ServiceProviderDocument : BaseEntity<Guid>
{
    public Guid ProviderId { get; set; }
    public int DocumentTypeId { get; set; }
    public string FileUrl { get; set; } = null!;
    public string FileName { get; set; } = null!;
    public long FileSizeBytes { get; set; }
    public string ContentType { get; set; } = null!;
    public DateTime? ExpiryDate { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Pending;
    public string? RejectionReason { get; set; }
    public Guid? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }

    public ServiceProviderProfile Provider { get; set; } = null!;
    public DocumentType DocumentType { get; set; } = null!;
    public ApplicationUser? ReviewedByUser { get; set; }
}
