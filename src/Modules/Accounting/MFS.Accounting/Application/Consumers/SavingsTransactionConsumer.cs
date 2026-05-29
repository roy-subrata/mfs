using MassTransit;
using MFS.Accounting.Domain;
using MFS.Accounting.Infrastructure;
using MFS.Infrastructure.Messaging;
using MFS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MFS.Accounting.Application.Consumers;

/// <summary>
/// Deposit:    Dr. 1100 Cash / Cr. 2100 Member Savings
/// Withdrawal: Dr. 2100 Member Savings / Cr. 1100 Cash
/// </summary>
public sealed class SavingsTransactionConsumer(AccountingDbContext db) : IConsumer<SavingsTransactionIntegrationEvent>
{
    private const string CashAccount   = "1100";
    private const string MemberSavings = "2100";

    public async Task Consume(ConsumeContext<SavingsTransactionIntegrationEvent> context)
    {
        var msg = context.Message;
        var reference = $"SAV:{msg.AccountNo}:{msg.EventId}";

        var exists = await db.JournalEntries.IgnoreQueryFilters()
            .AnyAsync(e => e.ReferenceNo == reference && e.TenantId == msg.TenantId,
                context.CancellationToken);
        if (exists) return;

        var cash    = await GetAccount(CashAccount,   msg.TenantId, context.CancellationToken);
        var savings = await GetAccount(MemberSavings, msg.TenantId, context.CancellationToken);

        if (cash is null || savings is null)
            throw new InvalidOperationException(
                $"Required Chart of Accounts entries '{CashAccount}' or '{MemberSavings}' not seeded for tenant {msg.TenantId}. " +
                "Seed these accounts before processing savings transactions.");

        var isDeposit = msg.TransactionType == "Deposit";
        var seq = await SequenceHelper.NextValueAsync(db, "accounting", "seq_voucher_no", context.CancellationToken);
        var voucherNo = $"SAV-{DateTime.UtcNow:yyMM}-{seq:D5}";
        var entryType = isDeposit ? JournalEntryType.SavingsDeposit : JournalEntryType.SavingsWithdrawal;

        var entry = JournalEntry.Create(voucherNo,
            DateOnly.FromDateTime(msg.OccurredOn),
            $"Savings {msg.TransactionType.ToLower()} — {msg.AccountNo}: {msg.Reference}",
            entryType, reference, "system");

        if (isDeposit)
        {
            entry.AddLine(cash.Id,    cash.AccountCode,    cash.AccountName,    msg.Amount, DebitCredit.Debit);
            entry.AddLine(savings.Id, savings.AccountCode, savings.AccountName, msg.Amount, DebitCredit.Credit);
            cash.AdjustBalance(+msg.Amount);
            savings.AdjustBalance(+msg.Amount);
        }
        else
        {
            entry.AddLine(savings.Id, savings.AccountCode, savings.AccountName, msg.Amount, DebitCredit.Debit);
            entry.AddLine(cash.Id,    cash.AccountCode,    cash.AccountName,    msg.Amount, DebitCredit.Credit);
            savings.AdjustBalance(-msg.Amount);
            cash.AdjustBalance(-msg.Amount);
        }

        entry.Post();
        db.JournalEntries.Add(entry);
        await db.SaveChangesAsync(context.CancellationToken);
    }

    private Task<ChartOfAccount?> GetAccount(string code, Guid tenantId, CancellationToken ct) =>
        db.ChartOfAccounts.IgnoreQueryFilters()
          .FirstOrDefaultAsync(a => a.AccountCode == code && a.TenantId == tenantId && a.IsActive, ct);
}
