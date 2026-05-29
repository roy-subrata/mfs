using MediatR;
using MFS.Loans.Domain;
using MFS.Loans.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Loans.Application.Commands.CreateLoanProduct;

public sealed class CreateLoanProductHandler(LoansDbContext db)
    : IRequestHandler<CreateLoanProductCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateLoanProductCommand cmd, CancellationToken ct)
    {
        var exists = await db.LoanProducts.AnyAsync(p => p.ProductCode == cmd.ProductCode, ct);
        if (exists) return Result.Failure<int>($"Product code '{cmd.ProductCode}' already exists.");

        if (!Enum.TryParse<RepaymentFrequency>(cmd.Frequency, out var frequency))
            return Result.Failure<int>($"Invalid frequency: {cmd.Frequency}");

        var product = LoanProduct.Create(
            cmd.ProductCode, cmd.ProductName,
            cmd.MinAmount, cmd.MaxAmount,
            cmd.FlatInterestRate, cmd.ServiceChargeRate,
            cmd.MinTenureWeeks, cmd.MaxTenureWeeks,
            frequency);

        db.LoanProducts.Add(product);
        await db.SaveChangesAsync(ct);

        return Result.Success(product.Id);
    }
}
