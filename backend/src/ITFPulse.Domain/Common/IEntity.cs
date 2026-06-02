namespace ITFPulse.Domain.Common;

public interface IEntity
{
    Guid Id { get; }
    List<IDomainEvent> Events { get; }
}
