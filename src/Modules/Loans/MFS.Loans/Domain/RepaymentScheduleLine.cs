namespace MFS.Loans.Domain;

/// <summary>One row in the pre-computed repayment schedule, generated at disbursement.</summary>
public class RepaymentScheduleLine
{
    public int InstallmentNo { get; private set; }
    public DateOnly DueDate { get; private set; }
    public decimal InstallmentAmount { get; private set; }
    public decimal PrincipalPortion { get; private set; }
    public decimal InterestPortion { get; private set; }

    public bool IsPaid { get; private set; }
    public DateOnly? PaidDate { get; private set; }
    public decimal? AmountPaid { get; private set; }

    private RepaymentScheduleLine() { }

    internal static RepaymentScheduleLine Create(
        int installmentNo,
        DateOnly dueDate,
        decimal installmentAmount,
        decimal principalPortion,
        decimal interestPortion)
    {
        return new RepaymentScheduleLine
        {
            InstallmentNo = installmentNo,
            DueDate = dueDate,
            InstallmentAmount = installmentAmount,
            PrincipalPortion = principalPortion,
            InterestPortion = interestPortion,
        };
    }

    internal void MarkPaid(decimal amountPaid, DateOnly paidDate)
    {
        IsPaid = true;
        AmountPaid = amountPaid;
        PaidDate = paidDate;
    }
}
