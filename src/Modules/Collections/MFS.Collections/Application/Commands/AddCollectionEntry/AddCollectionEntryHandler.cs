using MediatR;
using MFS.Collections.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Collections.Application.Commands.AddCollectionEntry;

public sealed class AddCollectionEntryHandler(
    CollectionsDbContext db,
    ILoanAccountValidator loanValidator,
    ITenantContext tenant)
    : IRequestHandler<AddCollectionEntryCommand, Result>
{
    public async Task<Result> Handle(AddCollectionEntryCommand cmd, CancellationToken ct)
    {
        var sheet = await db.CollectionSheets
            .Include(s => s.Entries)
            .FirstOrDefaultAsync(s => s.Id == cmd.SheetId, ct);

        if (sheet is null) return Result.Failure("Collection sheet not found.");

        if (cmd.LoanAccountId > 0 && cmd.LoanInstallment > 0)
        {
            var valid = await loanValidator.IsActiveLoanForMember(
                cmd.LoanAccountId, cmd.MemberId, tenant.TenantId, ct);
            if (!valid)
                return Result.Failure(
                    $"Loan account {cmd.LoanAccountId} does not exist, is not active, or does not belong to member {cmd.MemberId}.");
        }

        try { sheet.AddEntry(cmd.MemberId, cmd.LoanAccountId, cmd.LoanInstallment, cmd.SavingsDeposit); }
        catch (InvalidOperationException ex) { return Result.Failure(ex.Message); }

        await db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
