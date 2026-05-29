namespace MFS.Infrastructure.Messaging;

public sealed record LoanDisbursedIntegrationEvent : BaseIntegrationEvent
{
    public string LoanNo { get; init; } = default!;
    public int MemberId { get; init; }
    public decimal PrincipalAmount { get; init; }
    public decimal ServiceCharge { get; init; }
    public string DisbursementDate { get; init; } = default!;
}
