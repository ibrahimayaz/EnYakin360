namespace EnYakin360.SharedKernel.DTOs;

public record ReviewDto(Guid Id, Guid ReviewerUserId, string ReviewerName, string ReviewerRole,
    Guid TargetUserId, int Rating, string? Comment, DateTime CreatedAt);

public record CreateReviewRequest(Guid ServiceHistoryId, int Rating, string? Comment);
