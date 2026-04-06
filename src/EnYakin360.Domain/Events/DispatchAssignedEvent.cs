namespace EnYakin360.Domain.Events;

public record DispatchAssignedEvent(Guid DispatchId, Guid ProviderId, string CustomerPhoneNumber) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}
