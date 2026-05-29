using MediatR;
using MFS.Accounting.Domain;
using MFS.Accounting.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MFS.Accounting.Application.Queries.GetTrialBalance;

public sealed class GetTrialBalanceHandler(AccountingDbContext db)
    : IRequestHandler<GetTrialBalanceQuery, TrialBalanceDto>
{
    public async Task<TrialBalanceDto> Handle(GetTrialBalanceQuery query, CancellationToken ct)
    {
        var accounts = await db.ChartOfAccounts
            .AsNoTracking()
            .Where(a => a.IsActive && !a.IsControl)
            .OrderBy(a => a.AccountCode)
            .ToListAsync(ct);

        var lines = accounts.Select(a =>
        {
            var debit  = a.Nature == AccountNature.Debit  && a.Balance >= 0 ? a.Balance : 0;
            var credit = a.Nature == AccountNature.Credit && a.Balance >= 0 ? a.Balance : 0;
            // Negative balance means opposite-side overage
            if (a.Nature == AccountNature.Debit  && a.Balance < 0) credit = Math.Abs(a.Balance);
            if (a.Nature == AccountNature.Credit && a.Balance < 0) debit  = Math.Abs(a.Balance);
            return new TrialBalanceLine(a.AccountCode, a.AccountName, a.Type.ToString(), debit, credit);
        }).ToList();

        return new TrialBalanceDto(
            DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
            lines.Sum(l => l.DebitBalance),
            lines.Sum(l => l.CreditBalance),
            lines);
    }
}
