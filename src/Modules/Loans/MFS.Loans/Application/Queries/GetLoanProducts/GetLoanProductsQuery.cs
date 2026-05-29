using MediatR;

namespace MFS.Loans.Application.Queries.GetLoanProducts;

public sealed record GetLoanProductsQuery(bool ActiveOnly = true) : IRequest<IReadOnlyList<LoanProductDto>>;

public sealed record LoanProductDto(
    int Id,
    string ProductCode,
    string ProductName,
    decimal MinAmount,
    decimal MaxAmount,
    decimal FlatInterestRate,
    decimal ServiceChargeRate,
    int MinTenureWeeks,
    int MaxTenureWeeks,
    string Frequency,
    bool IsActive
);
