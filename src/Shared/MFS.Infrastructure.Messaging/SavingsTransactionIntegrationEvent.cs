namespace MFS.Infrastructure.Messaging;

public sealed record SavingsTransactionIntegrationEvent : BaseIntegrationEvent
{
    public string AccountNo { get; init; } = default!;
    public int MemberId { get; init; }
    public string TransactionType { get; init; } = default!; // Deposit | Withdrawal
    public decimal Amount { get; init; }
    public decimal BalanceAfter { get; init; }
    public string Reference { get; init; } = default!;
}
