using MFS.SharedKernel.Domain;

namespace MFS.Collections.Domain.Events;

public sealed record CollectionSheetPostedEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public string SheetNo { get; init; } = default!;
    public int CenterId { get; init; }
    public DateOnly CollectionDate { get; init; }
    public IReadOnlyList<PostedEntry> Entries { get; init; } = [];

    public sealed record PostedEntry(int MemberId, int LoanAccountId, decimal LoanInstallment, decimal SavingsDeposit);
}
