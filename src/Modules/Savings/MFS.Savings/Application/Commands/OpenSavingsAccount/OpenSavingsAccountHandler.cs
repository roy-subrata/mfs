using MediatR;
using MFS.Savings.Domain;
using MFS.Savings.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Savings.Application.Commands.OpenSavingsAccount;

public sealed class OpenSavingsAccountHandler(SavingsDbContext db)
    : IRequestHandler<OpenSavingsAccountCommand, Result<int>>
{
    public async Task<Result<int>> Handle(OpenSavingsAccountCommand cmd, CancellationToken ct)
    {
        if (!Enum.TryParse<SavingsType>(cmd.Type, true, out var type))
            return Result.Failure<int>($"Invalid savings type: {cmd.Type}");

        var duplicate = await db.SavingsAccounts.AnyAsync(
            a => a.MemberId == cmd.MemberId && a.Type == type && a.Status == SavingsStatus.Active, ct);

        if (duplicate)
            return Result.Failure<int>($"Member already has an active {type} savings account.");

        var accountNo = await GenerateAccountNoAsync(ct);
        var account = SavingsAccount.Open(accountNo, cmd.MemberId, type, cmd.InterestRate);

        db.SavingsAccounts.Add(account);
        await db.SaveChangesAsync(ct);

        return Result.Success(account.Id);
    }

    private async Task<string> GenerateAccountNoAsync(CancellationToken ct)
    {
        var seq = await MFS.Infrastructure.Persistence.SequenceHelper
            .NextValueAsync(db, "savings", "seq_savings_no", ct);
        return $"SAV-{DateTime.UtcNow:yyMM}-{seq:D6}";
    }
}
