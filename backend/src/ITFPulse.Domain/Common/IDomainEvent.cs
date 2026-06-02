namespace ITFPulse.Domain.Common;

public interface IDomainEvent
{
    DateTime OccurredAt { get; }
}
