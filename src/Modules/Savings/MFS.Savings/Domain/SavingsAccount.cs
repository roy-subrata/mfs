using MFS.Savings.Domain.Events;
using MFS.SharedKernel.Domain;

namespace MFS.Savings.Domain;

/// <summary>Mandatory savings (Nirjhari/DPS) and voluntary savings accounts.</summary>
public class SavingsAccount : AggregateRoot
{
    public string AccountNo { get; private set; } = default!;
    public int MemberId { get; private set; }
    public SavingsType Type { get; private set; }
    public decimal Balance { get; private set; }
    public decimal InterestRate { get; private set; }
    public SavingsStatus Status { get; private set; } = SavingsStatus.Active;
    public DateOnly OpenDate { get; private set; }
    public DateOnly? CloseDate { get; private set; }

    private readonly List<SavingsTransaction> _transactions = [];
    public IReadOnlyCollection<SavingsTransaction> Transactions => _transactions.AsReadOnly();

    private SavingsAccount() { }

    public static SavingsAccount Open(string accountNo, int memberId, SavingsType type, decimal interestRate)
    {
        var account = new SavingsAccount
        {
            AccountNo = accountNo,
            MemberId = memberId,
            Type = type,
            InterestRate = interestRate,
            OpenDate = DateOnly.FromDateTime(DateTime.UtcNow),
        };
        account.AddDomainEvent(new SavingsAccountOpenedEvent(accountNo, memberId, type.ToString()));
        account.IncrementVersion();
        return account;
    }

    public void Deposit(decimal amount, string reference)
    {
        if (Status != SavingsStatus.Active) throw new InvalidOperationException("Account is not active.");
        Balance += amount;
        _transactions.Add(new SavingsTransaction(SavingsTransactionType.Deposit, amount, Balance, reference, DateTime.UtcNow));
        AddDomainEvent(new SavingsDepositedEvent(AccountNo, MemberId, amount, Balance, reference));
        IncrementVersion();
    }

    public void Withdraw(decimal amount, string reference)
    {
        if (Status != SavingsStatus.Active) throw new InvalidOperationException("Account is not active.");
        if (amount > Balance) throw new InvalidOperationException("Insufficient balance.");
        Balance -= amount;
        _transactions.Add(new SavingsTransaction(SavingsTransactionType.Withdrawal, amount, Balance, reference, DateTime.UtcNow));
        AddDomainEvent(new SavingsWithdrawnEvent(AccountNo, MemberId, amount, Balance, reference));
        IncrementVersion();
    }

    public void Close()
    {
        if (Status != SavingsStatus.Active)
            throw new InvalidOperationException("Only active accounts can be closed.");
        if (Balance > 0)
        {
            var closingBalance = Balance;
            _transactions.Add(new SavingsTransaction(
                SavingsTransactionType.Withdrawal, closingBalance, 0, "Account closure", DateTime.UtcNow));
            // Fire withdrawal event so Accounting debits Cash and credits Member Savings for the closure payout
            AddDomainEvent(new SavingsWithdrawnEvent(AccountNo, MemberId, closingBalance, 0, "Account closure"));
            Balance = 0;
        }
        Status = SavingsStatus.Closed;
        CloseDate = DateOnly.FromDateTime(DateTime.UtcNow);
        AddDomainEvent(new SavingsAccountClosedEvent(AccountNo, MemberId));
        IncrementVersion();
    }
}

public enum SavingsType { Mandatory, Voluntary, DPS, FDR }
public enum SavingsStatus { Active, Dormant, Closed }

public record SavingsTransaction(
    SavingsTransactionType Type,
    decimal Amount,
    decimal BalanceAfter,
    string Reference,
    DateTime CreatedAt);
public enum SavingsTransactionType { Deposit, Withdrawal, Interest }
