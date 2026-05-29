using MediatR;
using MFS.Savings.Domain;
using MFS.Savings.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Savings.Application.Queries.ListSavingsAccounts;

public sealed class ListSavingsAccountsHandler(SavingsDbContext db)
    : IRequestHandler<ListSavingsAccountsQuery, PagedResult<SavingsAccountSummaryDto>>
{
    public async Task<PagedResult<SavingsAccountSummaryDto>> Handle(ListSavingsAccountsQuery query, CancellationToken ct)
    {
        var q = db.SavingsAccounts.AsNoTracking();

        if (query.MemberId.HasValue)
            q = q.Where(a => a.MemberId == query.MemberId.Value);

        if (Enum.TryParse<SavingsType>(query.Type, true, out var type))
            q = q.Where(a => a.Type == type);

        if (Enum.TryParse<SavingsStatus>(query.Status, true, out var status))
            q = q.Where(a => a.Status == status);

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(a => a.OpenDate)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(a => new SavingsAccountSummaryDto(
                a.Id,
                a.AccountNo,
                a.MemberId,
                a.Type.ToString(),
                a.Status.ToString(),
                a.Balance,
                a.InterestRate,
                a.OpenDate.ToString("yyyy-MM-dd"),
                a.CloseDate != null ? a.CloseDate.Value.ToString("yyyy-MM-dd") : null))
            .ToListAsync(ct);

        return new PagedResult<SavingsAccountSummaryDto>(items, total, query.Page, query.PageSize);
    }
}
