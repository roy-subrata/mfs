using MFS.SharedKernel.Domain;

namespace MFS.Accounting.Domain;

/// <summary>Double-entry Chart of Accounts for MFI accounting.</summary>
public class ChartOfAccount : AggregateRoot
{
    public string AccountCode { get; private set; } = default!;
    public string AccountName { get; private set; } = default!;
    public AccountType Type { get; private set; }
    public AccountNature Nature { get; private set; }
    public int? ParentId { get; private set; }
    public bool IsControl { get; private set; }     // control accounts cannot be posted to directly
    public bool IsActive { get; private set; } = true;
    public decimal Balance { get; private set; }

    private ChartOfAccount() { }

    public static ChartOfAccount Create(
        string code,
        string name,
        AccountType type,
        AccountNature nature,
        int? parentId = null,
        bool isControl = false)
    {
        return new ChartOfAccount
        {
            AccountCode = code,
            AccountName = name,
            Type = type,
            Nature = nature,
            ParentId = parentId,
            IsControl = isControl,
        };
    }

    public void AdjustBalance(decimal amount)
    {
        Balance += amount;
        IncrementVersion(); // required for IsConcurrencyToken check on Version
    }
}

public enum AccountType { Asset, Liability, Equity, Income, Expense }
public enum AccountNature { Debit, Credit }
