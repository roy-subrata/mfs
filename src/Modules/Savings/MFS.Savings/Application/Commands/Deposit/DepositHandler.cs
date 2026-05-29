using MediatR;
using MFS.Savings.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Savings.Application.Commands.Deposit;

public sealed class DepositHandler(SavingsDbContext db)
    : IRequestHandler<DepositCommand, Result>
{
    public async Task<Result> Handle(DepositCommand cmd, CancellationToken ct)
    {
        var account = await db.SavingsAccounts
            .FirstOrDefaultAsync(a => a.Id == cmd.AccountId, ct);

        if (account is null) return Result.Failure("Savings account not found.");

        try { account.Deposit(cmd.Amount, cmd.Reference); }
        catch (InvalidOperationException ex) { return Result.Failure(ex.Message); }

        await db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
