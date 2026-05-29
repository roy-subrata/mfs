using MediatR;
using MFS.Savings.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MFS.Savings.Application.Queries.GetSavingsAccount;

public sealed class GetSavingsAccountHandler(SavingsDbContext db)
    : IRequestHandler<GetSavingsAccountQuery, SavingsAccountDto?>
{
    public async Task<SavingsAccountDto?> Handle(GetSavingsAccountQuery query, CancellationToken ct)
    {
        var account = await db.SavingsAccounts
            .AsNoTracking()
            .Include(a => a.Transactions)
            .FirstOrDefaultAsync(a => a.Id == query.Id, ct);

        if (account is null) return null;

        return new SavingsAccountDto(
            account.Id,
            account.AccountNo,
            account.MemberId,
            account.Type.ToString(),
            account.Status.ToString(),
            account.Balance,
            account.InterestRate,
            account.OpenDate.ToString("yyyy-MM-dd"),
            account.CloseDate?.ToString("yyyy-MM-dd"),
            account.Transactions
                .OrderBy(t => t.CreatedAt)
                .Select(t => new SavingsTransactionDto(
                    t.Type.ToString(),
                    t.Amount,
                    t.BalanceAfter,
                    t.Reference,
                    t.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss")))
                .ToList());
    }
}
