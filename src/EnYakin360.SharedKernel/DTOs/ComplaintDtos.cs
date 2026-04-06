namespace EnYakin360.SharedKernel.DTOs;

public record ComplaintDto(Guid Id, string TicketNumber, string Subject, string Description,
    string Status, string? Resolution, DateTime CreatedAt, DateTime? ResolvedAt);

public record CreateComplaintRequest(Guid ServiceHistoryId, string Subject, string Description);
public record ResolveComplaintRequest(string Resolution);
