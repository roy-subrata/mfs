using MFS.SharedKernel.Domain;

namespace MFS.Savings.Domain.Events;

public sealed record SavingsAccountOpenedEvent(
    string AccountNo, int MemberId, string Type) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public sealed record SavingsDepositedEvent(
    string AccountNo, int MemberId, decimal Amount, decimal BalanceAfter, string Reference) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public sealed record SavingsWithdrawnEvent(
    string AccountNo, int MemberId, decimal Amount, decimal BalanceAfter, string Reference) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public sealed record SavingsAccountClosedEvent(
    string AccountNo, int MemberId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
