using MassTransit;
using MFS.Accounting.Application.Commands.PostJournalEntry;
using MFS.Accounting.Domain;
using MFS.Accounting.Infrastructure;
using MFS.Infrastructure.Messaging;
using MFS.Infrastructure.Persistence;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Accounting.Application.Consumers;

/// <summary>
/// Dr. 1200 Loans Receivable / Cr. 1100 Cash (net of service charge)
/// Dr. 1100 Cash / Cr. 5200 Service Charge Income (service charge)
/// </summary>
public sealed class LoanDisbursedConsumer(AccountingDbContext db) : IConsumer<LoanDisbursedIntegrationEvent>
{
    private const string CashAccount         = "1100";
    private const string LoansReceivable     = "1200";
    private const string ServiceChargeIncome = "4200";

    public async Task Consume(ConsumeContext<LoanDisbursedIntegrationEvent> context)
    {
        var msg = context.Message;

        var exists = await db.JournalEntries.IgnoreQueryFilters()
            .AnyAsync(e => e.ReferenceNo == msg.LoanNo && e.EntryType == JournalEntryType.LoanDisbursement
                           && e.TenantId == msg.TenantId, context.CancellationToken);
        if (exists) return;

        var cash    = await GetAccount(CashAccount, msg.TenantId, context.CancellationToken);
        var loans   = await GetAccount(LoansReceivable, msg.TenantId, context.CancellationToken);

        if (cash is null || loans is null)
            throw new InvalidOperationException(
                $"Required Chart of Accounts entries '{CashAccount}' or '{LoansReceivable}' not seeded for tenant {msg.TenantId}. " +
                "Seed these accounts before disbursing loans.");

        if (msg.ServiceCharge > 0)
        {
            var svcIncome = await GetAccount(ServiceChargeIncome, msg.TenantId, context.CancellationToken);
            if (svcIncome is null)
                throw new InvalidOperationException(
                    $"Required Chart of Accounts entry '{ServiceChargeIncome}' (Service Charge Income) not seeded for tenant {msg.TenantId}.");

            var seq = await SequenceHelper.NextValueAsync(db, "accounting", "seq_voucher_no", context.CancellationToken);
            var voucherNo = $"LDB-{DateTime.UtcNow:yyMM}-{seq:D5}";
            var netCash = msg.PrincipalAmount - msg.ServiceCharge;

            var entry = JournalEntry.Create(voucherNo,
                DateOnly.Parse(msg.DisbursementDate),
                $"Loan disbursement — {msg.LoanNo}",
                JournalEntryType.LoanDisbursement, msg.LoanNo, "system");

            entry.AddLine(loans.Id, loans.AccountCode, loans.AccountName, msg.PrincipalAmount, DebitCredit.Debit);
            loans.AdjustBalance(+msg.PrincipalAmount);

            entry.AddLine(cash.Id, cash.AccountCode, cash.AccountName, netCash, DebitCredit.Credit);
            cash.AdjustBalance(-netCash);

            entry.AddLine(svcIncome.Id, svcIncome.AccountCode, svcIncome.AccountName, msg.ServiceCharge, DebitCredit.Credit);
            svcIncome.AdjustBalance(+msg.ServiceCharge);

            entry.Post();
            db.JournalEntries.Add(entry);
        }
        else
        {
            var seq = await SequenceHelper.NextValueAsync(db, "accounting", "seq_voucher_no", context.CancellationToken);
            var voucherNo = $"LDB-{DateTime.UtcNow:yyMM}-{seq:D5}";

            var entry = JournalEntry.Create(voucherNo,
                DateOnly.Parse(msg.DisbursementDate),
                $"Loan disbursement — {msg.LoanNo}",
                JournalEntryType.LoanDisbursement, msg.LoanNo, "system");

            entry.AddLine(loans.Id, loans.AccountCode, loans.AccountName, msg.PrincipalAmount, DebitCredit.Debit);
            loans.AdjustBalance(+msg.PrincipalAmount);

            entry.AddLine(cash.Id, cash.AccountCode, cash.AccountName, msg.PrincipalAmount, DebitCredit.Credit);
            cash.AdjustBalance(-msg.PrincipalAmount);

            entry.Post();
            db.JournalEntries.Add(entry);
        }

        await db.SaveChangesAsync(context.CancellationToken);
    }

    private Task<ChartOfAccount?> GetAccount(string code, Guid tenantId, CancellationToken ct) =>
        db.ChartOfAccounts.IgnoreQueryFilters()
          .FirstOrDefaultAsync(a => a.AccountCode == code && a.TenantId == tenantId && a.IsActive, ct);
}
