using MediatR;
using MFS.Accounting.Application.Commands.PostJournalEntry;
using MFS.Accounting.Domain;
using MFS.Accounting.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Accounting.Application.Commands.ReverseJournalEntry;

public sealed class ReverseJournalEntryHandler(AccountingDbContext db, ITenantContext tenant)
    : IRequestHandler<ReverseJournalEntryCommand, Result<int>>
{
    public async Task<Result<int>> Handle(ReverseJournalEntryCommand cmd, CancellationToken ct)
    {
        var original = await db.JournalEntries
            .Include(e => e.Lines)
            .FirstOrDefaultAsync(e => e.Id == cmd.EntryId, ct);

        if (original is null) return Result.Failure<int>("Journal entry not found.");

        try { original.MarkReversed(); }
        catch (InvalidOperationException ex) { return Result.Failure<int>(ex.Message); }

        var accountIds = original.Lines.Select(l => l.AccountId).Distinct().ToList();
        var accounts = await db.ChartOfAccounts
            .Where(a => accountIds.Contains(a.Id))
            .ToListAsync(ct);

        var seq = await MFS.Infrastructure.Persistence.SequenceHelper
            .NextValueAsync(db, "accounting", "seq_voucher_no", ct);
        var reversalNo = $"REV-{DateTime.UtcNow:yyMM}-{seq:D5}";

        var reversal = JournalEntry.Create(
            reversalNo,
            DateOnly.FromDateTime(DateTime.UtcNow),
            $"Reversal of {original.VoucherNo}: {cmd.Reason}",
            original.EntryType,
            $"REV:{original.VoucherNo}",
            tenant.UserId);

        foreach (var line in original.Lines)
        {
            var flipped = line.Side == DebitCredit.Debit ? DebitCredit.Credit : DebitCredit.Debit;
            reversal.AddLine(line.AccountId, line.AccountCode, line.AccountName, line.Amount, flipped);

            var account = accounts.FirstOrDefault(a => a.Id == line.AccountId);
            if (account is not null)
                account.AdjustBalance(PostJournalEntryHandler.BalanceAdjustment(account.Nature, flipped, line.Amount));
        }

        reversal.Post();
        db.JournalEntries.Add(reversal);
        await db.SaveChangesAsync(ct);
        return Result.Success(reversal.Id);
    }
}
