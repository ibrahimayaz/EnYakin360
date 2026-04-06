namespace EnYakin360.Domain.Events;

public interface IDomainEvent
{
    DateTime OccurredAt { get; }
}
