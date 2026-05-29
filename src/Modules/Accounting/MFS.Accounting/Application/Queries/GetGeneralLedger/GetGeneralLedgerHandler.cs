using MediatR;
using MFS.Accounting.Domain;
using MFS.Accounting.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MFS.Accounting.Application.Queries.GetGeneralLedger;

public sealed class GetGeneralLedgerHandler(AccountingDbContext db)
    : IRequestHandler<GetGeneralLedgerQuery, GeneralLedgerDto?>
{
    public async Task<GeneralLedgerDto?> Handle(GetGeneralLedgerQuery query, CancellationToken ct)
    {
        var account = await db.ChartOfAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == query.AccountId, ct);

        if (account is null) return null;

        // Default to the last 12 months when no date range supplied to prevent loading all history
        var from = query.From ?? DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(-12));
        var to   = query.To   ?? DateOnly.FromDateTime(DateTime.UtcNow);

        var entries = await db.JournalEntries
            .AsNoTracking()
            .Where(e => e.Status == JournalStatus.Posted
                     && e.EntryDate >= from
                     && e.EntryDate <= to
                     && e.Lines.Any(l => l.AccountId == query.AccountId))
            .OrderBy(e => e.EntryDate).ThenBy(e => e.Id)
            .Include(e => e.Lines)
            .ToListAsync(ct);

        var lines = new List<LedgerLine>();
        decimal runningBalance = 0;

        foreach (var entry in entries)
        {
            foreach (var line in entry.Lines.Where(l => l.AccountId == query.AccountId))
            {
                var debit  = line.Side == DebitCredit.Debit  ? line.Amount : 0;
                var credit = line.Side == DebitCredit.Credit ? line.Amount : 0;

                runningBalance += account.Nature == AccountNature.Debit
                    ? debit - credit
                    : credit - debit;

                lines.Add(new LedgerLine(
                    entry.EntryDate.ToString("yyyy-MM-dd"),
                    entry.VoucherNo,
                    entry.Description,
                    debit, credit, runningBalance));
            }
        }

        return new GeneralLedgerDto(
            account.Id, account.AccountCode, account.AccountName,
            account.Nature.ToString(), lines);
    }
}
