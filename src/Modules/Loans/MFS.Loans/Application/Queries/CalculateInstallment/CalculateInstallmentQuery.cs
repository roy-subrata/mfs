using MediatR;

namespace MFS.Loans.Application.Queries.CalculateInstallment;

/// <summary>Pure calculation — no DB access. Used by the frontend before applying.</summary>
public sealed record CalculateInstallmentQuery(
    int ProductId,
    decimal Principal,
    int TenureInstallments
) : IRequest<InstallmentCalculationDto?>;

public sealed record InstallmentCalculationDto(
    decimal Principal,
    decimal FlatInterestRate,
    int TenureInstallments,
    string Frequency,
    decimal TotalInterest,
    decimal TotalRepayable,
    decimal InstallmentAmount,
    decimal ServiceCharge
);
