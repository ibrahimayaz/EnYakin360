namespace EnYakin360.Domain.Entities;

public class ComplaintAttachment : BaseEntity<Guid>
{
    public Guid ComplaintId { get; set; }
    public string FileUrl { get; set; } = null!;
    public string FileName { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public long FileSizeBytes { get; set; }

    public Complaint Complaint { get; set; } = null!;
}
