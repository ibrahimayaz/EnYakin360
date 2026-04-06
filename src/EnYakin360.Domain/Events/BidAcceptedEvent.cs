namespace EnYakin360.Domain.Events;

public record BidAcceptedEvent(Guid BidId, Guid ListingId, Guid ProviderId) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}
