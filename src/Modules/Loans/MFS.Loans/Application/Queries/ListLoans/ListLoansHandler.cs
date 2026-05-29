using MediatR;
using MFS.Loans.Application.Queries.GetLoan;
using MFS.Loans.Domain;
using MFS.Loans.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Loans.Application.Queries.ListLoans;

public sealed class ListLoansHandler(LoansDbContext db)
    : IRequestHandler<ListLoansQuery, PagedResult<LoanAccountDto>>
{
    public async Task<PagedResult<LoanAccountDto>> Handle(ListLoansQuery query, CancellationToken ct)
    {
        var q = db.LoanAccounts
            .AsNoTracking()
            .Join(db.LoanProducts,
                  l => l.ProductId,
                  p => p.Id,
                  (l, p) => new { l, p });

        if (!string.IsNullOrWhiteSpace(query.Search))
            q = q.Where(x => x.l.LoanNo.Contains(query.Search));

        if (query.MemberId.HasValue)
            q = q.Where(x => x.l.MemberId == query.MemberId.Value);

        if (query.CenterId.HasValue)
            q = q.Where(x => x.l.CenterId == query.CenterId.Value);

        if (Enum.TryParse<LoanStatus>(query.Status, true, out var status))
            q = q.Where(x => x.l.Status == status);

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(x => x.l.ApplicationDate)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(x => new LoanAccountDto(
                x.l.Id, x.l.LoanNo, x.l.MemberId, x.l.ProductId, x.p.ProductName,
                x.l.GroupId, x.l.CenterId,
                x.l.PrincipalAmount, x.l.FlatInterestRate, x.l.ServiceCharge,
                x.l.InstallmentAmount, x.l.TenureInstallments, x.l.Frequency.ToString(),
                x.l.Status.ToString(),
                x.l.ApplicationDate.ToString("yyyy-MM-dd"),
                x.l.ApprovalDate.HasValue ? x.l.ApprovalDate.Value.ToString("yyyy-MM-dd") : null,
                x.l.DisbursementDate.HasValue ? x.l.DisbursementDate.Value.ToString("yyyy-MM-dd") : null,
                x.l.MaturityDate.HasValue ? x.l.MaturityDate.Value.ToString("yyyy-MM-dd") : null,
                x.l.TotalRepaid, x.l.OutstandingBalance, x.l.InstallmentsPaid,
                x.l.RejectionReason, x.l.Notes))
            .ToListAsync(ct);

        return new PagedResult<LoanAccountDto>(items, total, query.Page, query.PageSize);
    }
}
