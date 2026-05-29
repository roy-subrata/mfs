namespace MFS.Infrastructure.Messaging;

public sealed record CollectionPostedIntegrationEvent : BaseIntegrationEvent
{
    public string SheetNo { get; init; } = default!;
    public int CenterId { get; init; }
    public string CollectionDate { get; init; } = default!;
    public IReadOnlyList<CollectionEntryPayload> Entries { get; init; } = [];
}

public sealed record CollectionEntryPayload(
    int MemberId,
    int LoanAccountId,
    decimal LoanInstallment,
    decimal SavingsDeposit);
