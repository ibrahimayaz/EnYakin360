using EnYakin360.Domain.Enums;

namespace EnYakin360.Domain.Entities;

public class Review : BaseEntity<Guid>
{
    public Guid ServiceHistoryId { get; set; }
    public Guid ReviewerUserId { get; set; }
    public Guid TargetUserId { get; set; }
    public ReviewerRole ReviewerRole { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }

    public ServiceHistory ServiceHistory { get; set; } = null!;
    public ApplicationUser ReviewerUser { get; set; } = null!;
    public ApplicationUser TargetUser { get; set; } = null!;
}
