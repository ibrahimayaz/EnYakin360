namespace EnYakin360.Domain.Events;

public record ProviderSuspendedEvent(Guid ProviderId, string Reason) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}
