using MassTransit;
using MFS.Accounting.Domain;
using MFS.Accounting.Infrastructure;
using MFS.Infrastructure.Messaging;
using MFS.Infrastructure.Persistence;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Accounting.Application.Consumers;

/// <summary>
/// Dr. 1100 Cash / Cr. 1200 Loans Receivable (principal) + Cr. 4100 Interest Income (interest)
/// </summary>
public sealed class LoanRepaidConsumer(AccountingDbContext db) : IConsumer<LoanRepaidIntegrationEvent>
{
    private const string CashAccount     = "1100";
    private const string LoansReceivable = "1200";
    private const string InterestIncome  = "4100";

    public async Task Consume(ConsumeContext<LoanRepaidIntegrationEvent> context)
    {
        var msg = context.Message;
        var reference = $"RPY:{msg.LoanNo}:{msg.EventId}";

        var exists = await db.JournalEntries.IgnoreQueryFilters()
            .AnyAsync(e => e.ReferenceNo == reference && e.TenantId == msg.TenantId,
                context.CancellationToken);
        if (exists) return;

        var cash     = await GetAccount(CashAccount, msg.TenantId, context.CancellationToken);
        var loans    = await GetAccount(LoansReceivable, msg.TenantId, context.CancellationToken);
        var interest = await GetAccount(InterestIncome, msg.TenantId, context.CancellationToken);

        if (cash is null || loans is null)
            throw new InvalidOperationException(
                $"Required Chart of Accounts entries '{CashAccount}' or '{LoansReceivable}' not seeded for tenant {msg.TenantId}. " +
                "Seed these accounts before recording repayments.");

        if (msg.InterestPortion > 0 && interest is null)
            throw new InvalidOperationException(
                $"Required Chart of Accounts entry '{InterestIncome}' (Interest Income) not seeded for tenant {msg.TenantId}.");

        var seq = await SequenceHelper.NextValueAsync(db, "accounting", "seq_voucher_no", context.CancellationToken);
        var voucherNo = $"LRP-{DateTime.UtcNow:yyMM}-{seq:D5}";

        var entry = JournalEntry.Create(voucherNo,
            DateOnly.Parse(msg.CollectionDate),
            $"Loan repayment — {msg.LoanNo}",
            JournalEntryType.LoanRepayment, reference, "system");

        entry.AddLine(cash.Id, cash.AccountCode, cash.AccountName, msg.AmountPaid, DebitCredit.Debit);
        cash.AdjustBalance(+msg.AmountPaid);

        if (msg.PrincipalPortion > 0)
        {
            entry.AddLine(loans.Id, loans.AccountCode, loans.AccountName, msg.PrincipalPortion, DebitCredit.Credit);
            loans.AdjustBalance(-msg.PrincipalPortion);
        }

        if (msg.InterestPortion > 0 && interest is not null)
        {
            entry.AddLine(interest.Id, interest.AccountCode, interest.AccountName, msg.InterestPortion, DebitCredit.Credit);
            interest.AdjustBalance(+msg.InterestPortion);
        }

        entry.Post();
        db.JournalEntries.Add(entry);
        await db.SaveChangesAsync(context.CancellationToken);
    }

    private Task<ChartOfAccount?> GetAccount(string code, Guid tenantId, CancellationToken ct) =>
        db.ChartOfAccounts.IgnoreQueryFilters()
          .FirstOrDefaultAsync(a => a.AccountCode == code && a.TenantId == tenantId && a.IsActive, ct);
}
