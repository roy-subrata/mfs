using MediatR;
using MFS.Loans.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MFS.Loans.Application.Queries.GetLoanProducts;

public sealed class GetLoanProductsHandler(LoansDbContext db)
    : IRequestHandler<GetLoanProductsQuery, IReadOnlyList<LoanProductDto>>
{
    public async Task<IReadOnlyList<LoanProductDto>> Handle(GetLoanProductsQuery query, CancellationToken ct)
    {
        var q = db.LoanProducts.AsNoTracking();
        if (query.ActiveOnly) q = q.Where(p => p.IsActive);

        return await q
            .OrderBy(p => p.ProductCode)
            .Select(p => new LoanProductDto(
                p.Id, p.ProductCode, p.ProductName,
                p.MinAmount, p.MaxAmount,
                p.FlatInterestRate, p.ServiceChargeRate,
                p.MinTenureWeeks, p.MaxTenureWeeks,
                p.Frequency.ToString(), p.IsActive))
            .ToListAsync(ct);
    }
}
