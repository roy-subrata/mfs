namespace MFS.Infrastructure.Messaging;

public sealed record LoanRepaidIntegrationEvent : BaseIntegrationEvent
{
    public string LoanNo { get; init; } = default!;
    public int MemberId { get; init; }
    public decimal AmountPaid { get; init; }
    public decimal PrincipalPortion { get; init; }
    public decimal InterestPortion { get; init; }
    public decimal OutstandingBalance { get; init; }
    public string CollectionDate { get; init; } = default!;
}
