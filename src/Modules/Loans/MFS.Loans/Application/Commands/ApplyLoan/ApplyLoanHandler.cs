using MediatR;
using MFS.Loans.Domain;
using MFS.Loans.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Loans.Application.Commands.ApplyLoan;

public sealed class ApplyLoanHandler(LoansDbContext db)
    : IRequestHandler<ApplyLoanCommand, Result<int>>
{
    public async Task<Result<int>> Handle(ApplyLoanCommand cmd, CancellationToken ct)
    {
        var product = await db.LoanProducts.FirstOrDefaultAsync(
            p => p.Id == cmd.ProductId && p.IsActive, ct);

        if (product is null)
            return Result.Failure<int>("Loan product not found or inactive.");

        if (cmd.PrincipalAmount < product.MinAmount || cmd.PrincipalAmount > product.MaxAmount)
            return Result.Failure<int>(
                $"Principal must be between {product.MinAmount:N0} and {product.MaxAmount:N0} BDT.");

        if (cmd.TenureInstallments < product.MinTenureWeeks || cmd.TenureInstallments > product.MaxTenureWeeks)
            return Result.Failure<int>(
                $"Tenure must be between {product.MinTenureWeeks} and {product.MaxTenureWeeks} installments.");

        // Check no active/pending loan for same member on same product
        var hasActiveLoan = await db.LoanAccounts.AnyAsync(
            l => l.MemberId == cmd.MemberId
                 && l.ProductId == cmd.ProductId
                 && (l.Status == LoanStatus.Active || l.Status == LoanStatus.Pending || l.Status == LoanStatus.Approved),
            ct);

        if (hasActiveLoan)
            return Result.Failure<int>("Member already has an active or pending loan on this product.");

        var loanNo = await GenerateLoanNoAsync(ct);
        var installment = product.CalculateInstallment(cmd.PrincipalAmount, cmd.TenureInstallments);
        var serviceCharge = product.CalculateServiceCharge(cmd.PrincipalAmount);

        var loan = LoanAccount.Apply(
            loanNo,
            cmd.MemberId,
            cmd.ProductId,
            cmd.GroupId,
            cmd.CenterId,
            cmd.PrincipalAmount,
            product.FlatInterestRate,
            serviceCharge,
            installment,
            cmd.TenureInstallments,
            product.Frequency,
            cmd.Notes);

        db.LoanAccounts.Add(loan);
        await db.SaveChangesAsync(ct);

        return Result.Success(loan.Id);
    }

    private async Task<string> GenerateLoanNoAsync(CancellationToken ct)
    {
        var seq = await MFS.Infrastructure.Persistence.SequenceHelper
            .NextValueAsync(db, "loans", "seq_loan_no", ct);
        return $"LN-{DateTime.UtcNow:yyMM}-{seq:D5}";
    }
}
