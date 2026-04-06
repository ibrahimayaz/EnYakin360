namespace EnYakin360.Domain.Events;

public record SubscriptionExpiredEvent(Guid SubscriptionId, Guid ProviderId) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}
