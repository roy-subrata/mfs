using MFS.SharedKernel.Domain;

namespace MFS.Accounting.Domain;

/// <summary>A double-entry journal entry. Debits must equal credits.</summary>
public class JournalEntry : AggregateRoot
{
    public string VoucherNo { get; private set; } = default!;
    public DateOnly EntryDate { get; private set; }
    public string Description { get; private set; } = default!;
    public JournalEntryType EntryType { get; private set; }
    public string ReferenceNo { get; private set; } = default!;   // linked loan/collection ref
    public string PostedBy { get; private set; } = default!;
    public JournalStatus Status { get; private set; } = JournalStatus.Draft;

    private readonly List<JournalLine> _lines = [];
    public IReadOnlyCollection<JournalLine> Lines => _lines.AsReadOnly();

    public decimal TotalDebit => _lines.Where(l => l.Side == DebitCredit.Debit).Sum(l => l.Amount);
    public decimal TotalCredit => _lines.Where(l => l.Side == DebitCredit.Credit).Sum(l => l.Amount);
    public bool IsBalanced => TotalDebit == TotalCredit;

    private JournalEntry() { }

    public static JournalEntry Create(
        string voucherNo,
        DateOnly entryDate,
        string description,
        JournalEntryType type,
        string referenceNo,
        string postedBy)
    {
        return new JournalEntry
        {
            VoucherNo = voucherNo,
            EntryDate = entryDate,
            Description = description,
            EntryType = type,
            ReferenceNo = referenceNo,
            PostedBy = postedBy,
        };
    }

    public void AddLine(int accountId, string accountCode, string accountName, decimal amount, DebitCredit side)
    {
        _lines.Add(new JournalLine(accountId, accountCode, accountName, amount, side));
    }

    public void Post()
    {
        if (!IsBalanced)
            throw new InvalidOperationException($"Journal entry is not balanced. Debit={TotalDebit}, Credit={TotalCredit}");
        Status = JournalStatus.Posted;
        IncrementVersion();
    }

    public void MarkReversed()
    {
        if (Status != JournalStatus.Posted)
            throw new InvalidOperationException("Only Posted entries can be reversed.");
        Status = JournalStatus.Reversed;
        IncrementVersion();
    }
}

public enum JournalEntryType { LoanDisbursement, LoanRepayment, SavingsDeposit, SavingsWithdrawal, Manual, Expense }
public enum JournalStatus { Draft, Posted, Reversed }
public enum DebitCredit { Debit, Credit }

public record JournalLine(
    int AccountId,
    string AccountCode,
    string AccountName,
    decimal Amount,
    DebitCredit Side);
