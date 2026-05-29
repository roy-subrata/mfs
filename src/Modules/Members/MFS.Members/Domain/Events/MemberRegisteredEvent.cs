using MFS.SharedKernel.Domain;

namespace MFS.Members.Domain.Events;

public sealed record MemberRegisteredEvent(
    string MemberCode,
    string FullName,
    string Phone) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
