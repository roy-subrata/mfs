using MediatR;
using MFS.Accounting.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MFS.Accounting.Application.Queries.GetChartOfAccounts;

public sealed class GetChartOfAccountsHandler(AccountingDbContext db)
    : IRequestHandler<GetChartOfAccountsQuery, IReadOnlyList<AccountDto>>
{
    public async Task<IReadOnlyList<AccountDto>> Handle(GetChartOfAccountsQuery query, CancellationToken ct)
    {
        var q = db.ChartOfAccounts.AsNoTracking();
        if (query.ActiveOnly) q = q.Where(a => a.IsActive);

        return await q
            .OrderBy(a => a.AccountCode)
            .Select(a => new AccountDto(
                a.Id, a.AccountCode, a.AccountName,
                a.Type.ToString(), a.Nature.ToString(),
                a.ParentId, a.IsControl, a.IsActive, a.Balance))
            .ToListAsync(ct);
    }
}
