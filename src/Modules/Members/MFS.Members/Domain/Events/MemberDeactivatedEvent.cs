using MFS.SharedKernel.Domain;

namespace MFS.Members.Domain.Events;

public sealed record MemberDeactivatedEvent(
    int MemberId, string MemberCode) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
