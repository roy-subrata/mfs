namespace MFS.SharedKernel.Domain;

public interface IIntegrationEvent
{
    Guid EventId { get; }
    Guid TenantId { get; }
    DateTime OccurredOn { get; }
    string EventType { get; }
}
