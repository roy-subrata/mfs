using MediatR;
using MFS.Savings.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Savings.Application.Commands.CloseSavingsAccount;

public sealed class CloseSavingsAccountHandler(SavingsDbContext db)
    : IRequestHandler<CloseSavingsAccountCommand, Result>
{
    public async Task<Result> Handle(CloseSavingsAccountCommand cmd, CancellationToken ct)
    {
        var account = await db.SavingsAccounts
            .Include(a => a.Transactions)
            .FirstOrDefaultAsync(a => a.Id == cmd.AccountId, ct);

        if (account is null) return Result.Failure("Savings account not found.");

        try { account.Close(); }
        catch (InvalidOperationException ex) { return Result.Failure(ex.Message); }

        await db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
