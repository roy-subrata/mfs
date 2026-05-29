using MFS.SharedKernel.Domain;

namespace MFS.Loans.Domain.Events;

public sealed record LoanAppliedEvent(string LoanNo, int MemberId, decimal Amount) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public sealed record LoanApprovedEvent(string LoanNo, int MemberId, decimal Amount) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public sealed record LoanDisbursedEvent(
    string LoanNo, int MemberId, decimal Amount, decimal ServiceCharge, DateOnly DisbursedOn) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
