using MediatR;
using MFS.Accounting.Domain;
using MFS.Accounting.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Accounting.Application.Commands.CreateAccount;

public sealed class CreateAccountHandler(AccountingDbContext db)
    : IRequestHandler<CreateAccountCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateAccountCommand cmd, CancellationToken ct)
    {
        if (!Enum.TryParse<AccountType>(cmd.Type, true, out var type))
            return Result.Failure<int>($"Invalid account type: {cmd.Type}");

        if (!Enum.TryParse<AccountNature>(cmd.Nature, true, out var nature))
            return Result.Failure<int>($"Invalid account nature: {cmd.Nature}");

        var exists = await db.ChartOfAccounts.AnyAsync(a => a.AccountCode == cmd.AccountCode, ct);
        if (exists)
            return Result.Failure<int>($"Account code '{cmd.AccountCode}' already exists.");

        if (cmd.ParentId.HasValue)
        {
            var parentExists = await db.ChartOfAccounts.AnyAsync(a => a.Id == cmd.ParentId.Value, ct);
            if (!parentExists)
                return Result.Failure<int>("Parent account not found.");
        }

        var account = ChartOfAccount.Create(
            cmd.AccountCode, cmd.AccountName, type, nature, cmd.ParentId, cmd.IsControl);

        db.ChartOfAccounts.Add(account);
        await db.SaveChangesAsync(ct);
        return Result.Success(account.Id);
    }
}
