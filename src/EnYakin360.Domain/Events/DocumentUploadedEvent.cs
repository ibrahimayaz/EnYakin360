namespace EnYakin360.Domain.Events;

public record DocumentUploadedEvent(Guid DocumentId, Guid ProviderId) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}
