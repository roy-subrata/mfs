using MediatR;
using MFS.Loans.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MFS.Loans.Application.Queries.CalculateInstallment;

public sealed class CalculateInstallmentHandler(LoansDbContext db)
    : IRequestHandler<CalculateInstallmentQuery, InstallmentCalculationDto?>
{
    public async Task<InstallmentCalculationDto?> Handle(CalculateInstallmentQuery query, CancellationToken ct)
    {
        var product = await db.LoanProducts
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == query.ProductId && p.IsActive, ct);

        if (product is null) return null;

        var installment   = product.CalculateInstallment(query.Principal, query.TenureInstallments);
        var serviceCharge = product.CalculateServiceCharge(query.Principal);

        // Derive totalInterest from the domain calculation to stay consistent with LoanAccount.GenerateSchedule
        var totalInterest = Math.Round(installment * query.TenureInstallments - query.Principal, 2);

        return new InstallmentCalculationDto(
            query.Principal,
            product.FlatInterestRate,
            query.TenureInstallments,
            product.Frequency.ToString(),
            totalInterest,
            query.Principal + totalInterest,
            installment,
            serviceCharge);
    }
}
