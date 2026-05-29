using MediatR;
using MFS.Accounting.Domain;
using MFS.Accounting.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Accounting.Application.Commands.PostJournalEntry;

public sealed class PostJournalEntryHandler(AccountingDbContext db, ITenantContext tenant)
    : IRequestHandler<PostJournalEntryCommand, Result<int>>
{
    public async Task<Result<int>> Handle(PostJournalEntryCommand cmd, CancellationToken ct)
    {
        if (!Enum.TryParse<JournalEntryType>(cmd.EntryType, true, out var entryType))
            return Result.Failure<int>($"Invalid entry type: {cmd.EntryType}");

        var accountIds = cmd.Lines.Select(l => l.AccountId).Distinct().ToList();
        var accounts = await db.ChartOfAccounts
            .Where(a => accountIds.Contains(a.Id) && a.IsActive && !a.IsControl)
            .ToListAsync(ct);

        var missingId = accountIds.FirstOrDefault(id => accounts.All(a => a.Id != id));
        if (missingId != 0)
            return Result.Failure<int>($"Account ID {missingId} not found, inactive, or is a control account.");

        var voucherNo = await GenerateVoucherNoAsync("JNL", ct);

        var entry = JournalEntry.Create(
            voucherNo, cmd.EntryDate, cmd.Description,
            entryType, cmd.ReferenceNo, tenant.UserId);

        foreach (var line in cmd.Lines)
        {
            var account = accounts.First(a => a.Id == line.AccountId);
            if (!Enum.TryParse<DebitCredit>(line.Side, true, out var side))
                return Result.Failure<int>($"Invalid side '{line.Side}' on line for account {line.AccountId}.");
            entry.AddLine(account.Id, account.AccountCode, account.AccountName, line.Amount, side);
        }

        try { entry.Post(); }
        catch (InvalidOperationException ex) { return Result.Failure<int>(ex.Message); }

        // Update running balances on each account
        foreach (var line in cmd.Lines)
        {
            var account = accounts.First(a => a.Id == line.AccountId);
            var side = Enum.Parse<DebitCredit>(line.Side, true);
            account.AdjustBalance(BalanceAdjustment(account.Nature, side, line.Amount));
        }

        db.JournalEntries.Add(entry);
        await db.SaveChangesAsync(ct);
        return Result.Success(entry.Id);
    }

    internal static decimal BalanceAdjustment(AccountNature nature, DebitCredit side, decimal amount) =>
        nature == AccountNature.Debit
            ? (side == DebitCredit.Debit ? +amount : -amount)
            : (side == DebitCredit.Credit ? +amount : -amount);

    private async Task<string> GenerateVoucherNoAsync(string prefix, CancellationToken ct)
    {
        var seq = await MFS.Infrastructure.Persistence.SequenceHelper
            .NextValueAsync(db, "accounting", "seq_voucher_no", ct);
        return $"{prefix}-{DateTime.UtcNow:yyMM}-{seq:D5}";
    }
}
