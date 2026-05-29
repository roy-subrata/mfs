using MFS.Collections.Domain.Events;
using MFS.SharedKernel.Domain;

namespace MFS.Collections.Domain;

/// <summary>A field officer's daily collection record for a center meeting.</summary>
public class CollectionSheet : AggregateRoot
{
    public string SheetNo { get; private set; } = default!;
    public int CenterId { get; private set; }
    public string FieldOfficerId { get; private set; } = default!;  // Keycloak subject claim (UUID string)
    public DateOnly CollectionDate { get; private set; }
    public CollectionStatus Status { get; private set; } = CollectionStatus.Draft;

    private readonly List<CollectionEntry> _entries = [];
    public IReadOnlyCollection<CollectionEntry> Entries => _entries.AsReadOnly();

    public decimal TotalCollected => _entries.Sum(e => e.LoanInstallment + e.SavingsDeposit);

    private CollectionSheet() { }

    public static CollectionSheet Open(string sheetNo, int centerId, string fieldOfficerId, DateOnly date)
    {
        return new CollectionSheet
        {
            SheetNo = sheetNo,
            CenterId = centerId,
            FieldOfficerId = fieldOfficerId,
            CollectionDate = date,
        };
    }

    public void AddEntry(int memberId, int loanAccountId, decimal loanInstallment, decimal savingsDeposit)
    {
        if (Status != CollectionStatus.Draft)
            throw new InvalidOperationException("Entries can only be added to Draft sheets.");
        _entries.Add(new CollectionEntry
        {
            MemberId = memberId,
            LoanAccountId = loanAccountId,
            LoanInstallment = loanInstallment,
            SavingsDeposit = savingsDeposit,
        });
        IncrementVersion();
    }

    public void Submit()
    {
        if (Status != CollectionStatus.Draft)
            throw new InvalidOperationException("Only Draft sheets can be submitted.");
        if (!_entries.Any())
            throw new InvalidOperationException("Cannot submit an empty collection sheet.");
        Status = CollectionStatus.Submitted;
        IncrementVersion();
    }

    public void Post()
    {
        if (Status != CollectionStatus.Submitted)
            throw new InvalidOperationException("Only submitted sheets can be posted.");
        Status = CollectionStatus.Posted;
        AddDomainEvent(new CollectionSheetPostedEvent
        {
            SheetNo = SheetNo,
            CenterId = CenterId,
            CollectionDate = CollectionDate,
            Entries = _entries
                .Where(e => e.LoanInstallment > 0 || e.SavingsDeposit > 0)
                .Select(e => new CollectionSheetPostedEvent.PostedEntry(
                    e.MemberId, e.LoanAccountId, e.LoanInstallment, e.SavingsDeposit))
                .ToList(),
        });
        IncrementVersion();
    }
}

public enum CollectionStatus { Draft, Submitted, Posted }

public class CollectionEntry
{
    public int MemberId { get; init; }
    public int LoanAccountId { get; init; }
    public decimal LoanInstallment { get; init; }
    public decimal SavingsDeposit { get; init; }
    public bool IsPresent { get; init; } = true;
}
