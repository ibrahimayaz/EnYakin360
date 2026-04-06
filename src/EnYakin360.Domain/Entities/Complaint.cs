using EnYakin360.Domain.Enums;

namespace EnYakin360.Domain.Entities;

public class Complaint : BaseEntity<Guid>
{
    public Guid ServiceHistoryId { get; set; }
    public Guid ComplainantUserId { get; set; }
    public Guid TargetProviderId { get; set; }
    public string Subject { get; set; } = null!;
    public string Description { get; set; } = null!;
    public ComplaintStatus Status { get; set; } = ComplaintStatus.Pending;
    public string? Resolution { get; set; }
    public Guid? ResolvedByUserId { get; set; }
    public string TicketNumber { get; set; } = null!;
    public DateTime? ResolvedAt { get; set; }

    public ServiceHistory ServiceHistory { get; set; } = null!;
    public ApplicationUser ComplainantUser { get; set; } = null!;
    public ServiceProviderProfile TargetProvider { get; set; } = null!;
    public ApplicationUser? ResolvedByUser { get; set; }
    public ICollection<ComplaintAttachment> Attachments { get; set; } = new List<ComplaintAttachment>();
}
