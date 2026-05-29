using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Loans.Application.Commands.CreateLoanProduct;

public sealed record CreateLoanProductCommand(
    string ProductCode,
    string ProductName,
    decimal MinAmount,
    decimal MaxAmount,
    decimal FlatInterestRate,
    decimal ServiceChargeRate,
    int MinTenureWeeks,
    int MaxTenureWeeks,
    string Frequency
) : IRequest<Result<int>>;
