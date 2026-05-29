using MFS.Loans.Domain.Events;
using MFS.SharedKernel.Domain;

namespace MFS.Loans.Domain;

public class LoanAccount : AggregateRoot
{
    public string LoanNo { get; private set; } = default!;
    public int MemberId { get; private set; }
    public int ProductId { get; private set; }
    public int GroupId { get; private set; }
    public int CenterId { get; private set; }
    public string? Notes { get; private set; }

    public decimal PrincipalAmount { get; private set; }
    public decimal FlatInterestRate { get; private set; }
    public decimal ServiceCharge { get; private set; }
    public decimal InstallmentAmount { get; private set; }
    public int TenureInstallments { get; private set; }     // weeks or months depending on Frequency
    public RepaymentFrequency Frequency { get; private set; }

    public DateOnly ApplicationDate { get; private set; }
    public DateOnly? ApprovalDate { get; private set; }
    public DateOnly? DisbursementDate { get; private set; }
    public DateOnly? MaturityDate { get; private set; }

    public LoanStatus Status { get; private set; } = LoanStatus.Pending;
    public string? RejectionReason { get; private set; }

    public decimal TotalRepaid { get; private set; }
    public decimal OutstandingBalance { get; private set; }
    public int InstallmentsPaid { get; private set; }

    private readonly List<RepaymentScheduleLine> _schedule = [];
    public IReadOnlyCollection<RepaymentScheduleLine> Schedule => _schedule.AsReadOnly();

    private LoanAccount() { }

    public static LoanAccount Apply(
        string loanNo,
        int memberId,
        int productId,
        int groupId,
        int centerId,
        decimal principalAmount,
        decimal flatInterestRate,
        decimal serviceCharge,
        decimal installmentAmount,
        int tenureInstallments,
        RepaymentFrequency frequency,
        string? notes = null)
    {
        var loan = new LoanAccount
        {
            LoanNo = loanNo,
            MemberId = memberId,
            ProductId = productId,
            GroupId = groupId,
            CenterId = centerId,
            PrincipalAmount = principalAmount,
            FlatInterestRate = flatInterestRate,
            ServiceCharge = serviceCharge,
            InstallmentAmount = installmentAmount,
            TenureInstallments = tenureInstallments,
            Frequency = frequency,
            Notes = notes,
            ApplicationDate = DateOnly.FromDateTime(DateTime.UtcNow),
            OutstandingBalance = principalAmount,
        };
        loan.AddDomainEvent(new LoanAppliedEvent(loan.LoanNo, memberId, principalAmount));
        loan.IncrementVersion();
        return loan;
    }

    public void Approve()
    {
        if (Status != LoanStatus.Pending)
            throw new InvalidOperationException("Only pending loans can be approved.");
        Status = LoanStatus.Approved;
        ApprovalDate = DateOnly.FromDateTime(DateTime.UtcNow);
        AddDomainEvent(new LoanApprovedEvent(LoanNo, MemberId, PrincipalAmount));
        IncrementVersion();
    }

    public void Disburse()
    {
        if (Status != LoanStatus.Approved)
            throw new InvalidOperationException("Only approved loans can be disbursed.");

        Status = LoanStatus.Active;
        DisbursementDate = DateOnly.FromDateTime(DateTime.UtcNow);

        var intervalDays = Frequency switch
        {
            RepaymentFrequency.Weekly   => 7,
            RepaymentFrequency.Biweekly => 14,
            RepaymentFrequency.Monthly  => 30,
            _                           => 7,
        };
        MaturityDate = DisbursementDate.Value.AddDays(intervalDays * TenureInstallments);

        GenerateSchedule(DisbursementDate.Value, intervalDays);

        AddDomainEvent(new LoanDisbursedEvent(LoanNo, MemberId, PrincipalAmount, ServiceCharge, DisbursementDate.Value));
        IncrementVersion();
    }

    public void Reject(string reason)
    {
        if (Status != LoanStatus.Pending)
            throw new InvalidOperationException("Only pending loans can be rejected.");
        Status = LoanStatus.Rejected;
        RejectionReason = reason;
        AddDomainEvent(new LoanRejectedEvent(LoanNo, MemberId, reason));
        IncrementVersion();
    }

    public void RecordRepayment(decimal amount, DateOnly collectionDate)
    {
        if (Status != LoanStatus.Active)
            throw new InvalidOperationException("Cannot record repayment on a non-active loan.");

        var line = _schedule.FirstOrDefault(s => !s.IsPaid);
        line?.MarkPaid(amount, collectionDate);

        var principal = line?.PrincipalPortion ?? amount;
        var interest  = line?.InterestPortion  ?? 0;

        TotalRepaid += amount;
        OutstandingBalance = Math.Max(0, OutstandingBalance - amount);
        InstallmentsPaid++;

        if (OutstandingBalance == 0) Status = LoanStatus.Closed;

        AddDomainEvent(new LoanRepaidEvent(LoanNo, MemberId, amount, principal, interest, OutstandingBalance, InstallmentsPaid, collectionDate));
        IncrementVersion();
    }

    // Flat-rate schedule: equal installments, principal/interest portions pre-split
    private void GenerateSchedule(DateOnly firstDueDate, int intervalDays)
    {
        var periodsPerYear = Frequency switch
        {
            RepaymentFrequency.Monthly  => 12m,
            RepaymentFrequency.Biweekly => 26m,
            _                           => 52m,   // Weekly
        };
        var tenureYears = TenureInstallments / periodsPerYear;
        var totalInterest = PrincipalAmount * (FlatInterestRate / 100m) * tenureYears;

        var principalPerInstallment = Math.Round(PrincipalAmount / TenureInstallments, 2);
        var interestPerInstallment  = Math.Round(totalInterest / TenureInstallments, 2);

        for (var i = 1; i <= TenureInstallments; i++)
        {
            var dueDate = firstDueDate.AddDays(intervalDays * i);

            // Absorb rounding difference in last installment
            var principal = i == TenureInstallments
                ? PrincipalAmount - principalPerInstallment * (TenureInstallments - 1)
                : principalPerInstallment;

            _schedule.Add(RepaymentScheduleLine.Create(
                installmentNo:     i,
                dueDate:           dueDate,
                installmentAmount: InstallmentAmount,
                principalPortion:  Math.Round(principal, 2),
                interestPortion:   interestPerInstallment));
        }
    }
}

public enum LoanStatus { Pending, Approved, Active, Closed, Rejected, WriteOff }
