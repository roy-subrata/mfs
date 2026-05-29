using MediatR;
using MFS.Loans.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MFS.Loans.Application.Queries.GetLoan;

public sealed class GetLoanHandler(LoansDbContext db)
    : IRequestHandler<GetLoanQuery, LoanAccountDto?>
{
    public async Task<LoanAccountDto?> Handle(GetLoanQuery query, CancellationToken ct)
    {
        return await db.LoanAccounts
            .AsNoTracking()
            .Join(db.LoanProducts,
                  l => l.ProductId,
                  p => p.Id,
                  (l, p) => new { l, p })
            .Where(x => x.l.Id == query.Id)
            .Select(x => new LoanAccountDto(
                x.l.Id,
                x.l.LoanNo,
                x.l.MemberId,
                x.l.ProductId,
                x.p.ProductName,
                x.l.GroupId,
                x.l.CenterId,
                x.l.PrincipalAmount,
                x.l.FlatInterestRate,
                x.l.ServiceCharge,
                x.l.InstallmentAmount,
                x.l.TenureInstallments,
                x.l.Frequency.ToString(),
                x.l.Status.ToString(),
                x.l.ApplicationDate.ToString("yyyy-MM-dd"),
                x.l.ApprovalDate.HasValue ? x.l.ApprovalDate.Value.ToString("yyyy-MM-dd") : null,
                x.l.DisbursementDate.HasValue ? x.l.DisbursementDate.Value.ToString("yyyy-MM-dd") : null,
                x.l.MaturityDate.HasValue ? x.l.MaturityDate.Value.ToString("yyyy-MM-dd") : null,
                x.l.TotalRepaid,
                x.l.OutstandingBalance,
                x.l.InstallmentsPaid,
                x.l.RejectionReason,
                x.l.Notes))
            .FirstOrDefaultAsync(ct);
    }
}
