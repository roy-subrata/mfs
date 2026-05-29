using MediatR;
using MFS.Savings.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Savings.Application.Commands.Withdraw;

public sealed class WithdrawHandler(SavingsDbContext db)
    : IRequestHandler<WithdrawCommand, Result>
{
    public async Task<Result> Handle(WithdrawCommand cmd, CancellationToken ct)
    {
        var account = await db.SavingsAccounts
            .FirstOrDefaultAsync(a => a.Id == cmd.AccountId, ct);

        if (account is null) return Result.Failure("Savings account not found.");

        try { account.Withdraw(cmd.Amount, cmd.Reference); }
        catch (InvalidOperationException ex) { return Result.Failure(ex.Message); }

        await db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
