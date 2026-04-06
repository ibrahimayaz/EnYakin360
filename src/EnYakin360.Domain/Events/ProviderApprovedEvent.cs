namespace EnYakin360.Domain.Events;

public record ProviderApprovedEvent(Guid ProviderId) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}
