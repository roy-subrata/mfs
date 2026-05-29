using MFS.SharedKernel.Domain;

namespace MFS.Loans.Domain.Events;

public sealed record LoanRepaidEvent(
    string LoanNo,
    int MemberId,
    decimal AmountPaid,
    decimal PrincipalPortion,
    decimal InterestPortion,
    decimal OutstandingBalance,
    int InstallmentNo,
    DateOnly CollectionDate) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public sealed record LoanRejectedEvent(string LoanNo, int MemberId, string Reason) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
