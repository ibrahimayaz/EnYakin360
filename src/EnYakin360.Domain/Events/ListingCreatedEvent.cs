namespace EnYakin360.Domain.Events;

public record ListingCreatedEvent(Guid ListingId, Enums.ListingType ListingType, int CategoryId, int? CityId) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}
